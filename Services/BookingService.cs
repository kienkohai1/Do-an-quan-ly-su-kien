using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using quản_lý_sự_kiện.Data;
using quản_lý_sự_kiện.Models.Entities;

namespace quản_lý_sự_kiện.Services;

public sealed class ReserveItemRequest
{
    public Guid TicketTypeId { get; set; }
    public int Quantity { get; set; }
}

public sealed class ReserveOrderRequest
{
    public Guid EventId { get; set; }
    public List<ReserveItemRequest> Items { get; set; } = new();
    public string? VoucherCode { get; set; }
}

public sealed record BookingResult(bool Success, bool IsConflict, string? ErrorMessage, Order? Order);

public sealed record PaymentCompletionResult(bool Success, bool AlreadyPaid, string? ErrorMessage, Order? Order);

public sealed record OrderActionResult(bool Success, string? ErrorMessage);

public sealed record CheckInResult(
    bool Success,
    bool AlreadyCheckedIn,
    string Message,
    string? TicketCode = null,
    string? TicketTypeName = null,
    string? AttendeeName = null,
    string? AttendeeEmail = null,
    string? OrderCode = null,
    DateTime? CheckedInAt = null);

public interface IBookingService
{
    Task<BookingResult> ReserveAsync(Guid userId, ReserveOrderRequest request, CancellationToken ct = default);

    Task<PaymentCompletionResult> CompletePaymentAsync(
        string orderCode,
        string gateway,
        string externalTransactionId,
        decimal paidAmount,
        bool isSuccess,
        string? rawPayload,
        CancellationToken ct = default);

    Task<OrderActionResult> CancelPendingOrderAsync(Guid orderId, Guid actorUserId, bool isAdmin, CancellationToken ct = default);

    Task<OrderActionResult> RefundPaidOrderAsync(Guid orderId, Guid actorUserId, bool isAdmin, CancellationToken ct = default);

    Task<bool> ExpireSingleOrderAsync(Guid orderId, CancellationToken ct = default);

    Task<CheckInResult> CheckInTicketAsync(
        Guid eventId,
        string rawQrPayload,
        Guid actorUserId,
        bool isAdmin,
        CancellationToken ct = default);
}

public class BookingService : IBookingService
{
    public const int MaxTicketsPerOrder = 10;
    public const int MaxConcurrentPendingOrdersPerEvent = 2;
    public const int ReservationMinutes = 15;

    private readonly AppDbContext _db;
    private readonly IRedisLockService _lockService;
    private readonly IQrTicketService _qrService;
    private readonly ILogger<BookingService> _logger;

    public BookingService(
        AppDbContext db,
        IRedisLockService lockService,
        IQrTicketService qrService,
        ILogger<BookingService> logger)
    {
        _db = db;
        _lockService = lockService;
        _qrService = qrService;
        _logger = logger;
    }

    public async Task<BookingResult> ReserveAsync(Guid userId, ReserveOrderRequest request, CancellationToken ct = default)
    {
        if (request.EventId == Guid.Empty)
        {
            return new BookingResult(false, false, "Sự kiện không hợp lệ.", null);
        }

        // Chuẩn hóa danh sách hạng vé (gộp trùng ID, loại bỏ số lượng <= 0) và sắp xếp tăng dần để chống deadlock
        var normalizedItems = request.Items
            .Where(i => i.TicketTypeId != Guid.Empty && i.Quantity > 0)
            .GroupBy(i => i.TicketTypeId)
            .Select(g => new ReserveItemRequest
            {
                TicketTypeId = g.Key,
                Quantity = g.Sum(x => x.Quantity)
            })
            .OrderBy(i => i.TicketTypeId)
            .ToList();

        if (normalizedItems.Count == 0)
        {
            return new BookingResult(false, false, "Vui lòng chọn ít nhất 01 vé để đặt.", null);
        }

        var totalQuantity = normalizedItems.Sum(i => i.Quantity);
        if (totalQuantity > MaxTicketsPerOrder)
        {
            return new BookingResult(false, false, $"Mỗi đơn hàng chỉ được đặt tối đa {MaxTicketsPerOrder} vé.", null);
        }

        var now = DateTime.UtcNow;
        var activePendingCount = await _db.Orders
            .AsNoTracking()
            .CountAsync(o =>
                o.UserId == userId &&
                o.EventId == request.EventId &&
                o.Status == OrderStatuses.Pending &&
                o.ExpiresAt > now,
                ct);

        if (activePendingCount >= MaxConcurrentPendingOrdersPerEvent)
        {
            return new BookingResult(
                false,
                false,
                $"Bạn đang có {activePendingCount} đơn hàng chưa thanh toán cho sự kiện này. Vui lòng hoàn tất hoặc hủy đơn cũ trước khi đặt thêm.",
                null);
        }

        var lockKeys = normalizedItems.Select(i => $"lock:ticket_type:{i.TicketTypeId}");
        var locks = await _lockService.AcquireMultiLocksAsync(
            lockKeys,
            TimeSpan.FromSeconds(10),
            maxRetries: 3,
            retryDelayMs: 150,
            cancellationToken: ct);

        if (locks == null)
        {
            return new BookingResult(false, true, "Hệ thống đang bận xử lý hạng vé này, vui lòng thử lại sau giây lát.", null);
        }

        try
        {
            await using var tx = await _db.Database.BeginTransactionAsync(ct);

            var ev = await _db.Events
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == request.EventId, ct);

            if (ev == null || ev.Status != EventStatuses.Published)
            {
                return new BookingResult(false, false, "Sự kiện không tồn tại hoặc chưa mở bán công khai.", null);
            }

            if (ev.EndTime <= now)
            {
                return new BookingResult(false, false, "Sự kiện đã kết thúc.", null);
            }

            var requestedIds = normalizedItems.Select(i => i.TicketTypeId).ToList();
            var ticketTypes = await _db.TicketTypes
                .AsNoTracking()
                .Where(t => requestedIds.Contains(t.Id) && t.EventId == request.EventId)
                .ToDictionaryAsync(t => t.Id, ct);

            if (ticketTypes.Count != requestedIds.Count)
            {
                return new BookingResult(false, false, "Một hoặc nhiều hạng vé không thuộc sự kiện này.", null);
            }

            decimal subTotal = 0m;
            foreach (var item in normalizedItems)
            {
                var tt = ticketTypes[item.TicketTypeId];
                if (now < tt.SaleStartTime || now > tt.SaleEndTime)
                {
                    return new BookingResult(false, false, $"Hạng vé '{tt.Name}' hiện không trong thời gian mở bán.", null);
                }

                if (tt.AvailableQuantity < item.Quantity)
                {
                    return new BookingResult(false, false, $"Hạng vé '{tt.Name}' chỉ còn {Math.Max(0, tt.AvailableQuantity)} vé khả dụng.", null);
                }

                subTotal += tt.Price * item.Quantity;
            }

            Voucher? voucher = null;
            decimal discountAmount = 0m;

            if (!string.IsNullOrWhiteSpace(request.VoucherCode))
            {
                var normalizedCode = request.VoucherCode.Trim().ToUpperInvariant();
                voucher = await _db.Vouchers
                    .AsNoTracking()
                    .FirstOrDefaultAsync(v => v.Code == normalizedCode, ct);

                if (voucher == null)
                {
                    return new BookingResult(false, false, $"Mã giảm giá '{normalizedCode}' không tồn tại.", null);
                }

                if (!voucher.IsActive || now < voucher.ValidFrom || now > voucher.ValidTo)
                {
                    return new BookingResult(false, false, $"Mã giảm giá '{normalizedCode}' đã hết hạn hoặc chưa được kích hoạt.", null);
                }

                if (voucher.EventId.HasValue && voucher.EventId.Value != request.EventId)
                {
                    return new BookingResult(false, false, $"Mã giảm giá '{normalizedCode}' không áp dụng cho sự kiện này.", null);
                }

                if (voucher.UsedCount >= voucher.MaxUsage)
                {
                    return new BookingResult(false, false, $"Mã giảm giá '{normalizedCode}' đã hết lượt sử dụng.", null);
                }

                var computedDiscount = voucher.DiscountType == DiscountTypes.Percent
                    ? Math.Round(subTotal * voucher.DiscountValue / 100m, 0, MidpointRounding.AwayFromZero)
                    : voucher.DiscountValue;

                discountAmount = Math.Min(computedDiscount, subTotal);
            }

            var totalAmount = Math.Max(0m, subTotal - discountAmount);
            var isInstantFreeOrder = totalAmount == 0m;

            // Cập nhật nguyên tử tồn kho theo thứ tự ID tăng dần (Tuyến 2 bảo vệ chống overselling)
            foreach (var item in normalizedItems)
            {
                var tt = ticketTypes[item.TicketTypeId];
                int affected;
                if (isInstantFreeOrder)
                {
                    affected = await _db.Database.ExecuteSqlInterpolatedAsync(
                        $"UPDATE TicketTypes SET SoldQuantity = SoldQuantity + {item.Quantity} WHERE Id = {item.TicketTypeId} AND (SoldQuantity + ReservedQuantity + {item.Quantity}) <= TotalQuantity",
                        ct);
                }
                else
                {
                    affected = await _db.Database.ExecuteSqlInterpolatedAsync(
                        $"UPDATE TicketTypes SET ReservedQuantity = ReservedQuantity + {item.Quantity} WHERE Id = {item.TicketTypeId} AND (SoldQuantity + ReservedQuantity + {item.Quantity}) <= TotalQuantity",
                        ct);
                }

                if (affected == 0)
                {
                    await tx.RollbackAsync(ct);
                    return new BookingResult(false, false, $"Hạng vé '{tt.Name}' không đủ số lượng khả dụng.", null);
                }
            }

            if (voucher != null)
            {
                var voucherAffected = await _db.Database.ExecuteSqlInterpolatedAsync(
                    $"UPDATE Vouchers SET UsedCount = UsedCount + 1 WHERE Id = {voucher.Id} AND IsActive = 1 AND ValidFrom <= {now} AND ValidTo >= {now} AND UsedCount < MaxUsage",
                    ct);

                if (voucherAffected == 0)
                {
                    await tx.RollbackAsync(ct);
                    return new BookingResult(false, false, $"Mã giảm giá '{voucher.Code}' đã hết lượt sử dụng hoặc không còn hiệu lực.", null);
                }
            }

            var orderId = Guid.NewGuid();
            var orderCode = GenerateOrderCode();

            var order = new Order
            {
                Id = orderId,
                OrderCode = orderCode,
                UserId = userId,
                EventId = request.EventId,
                VoucherId = voucher?.Id,
                SubTotal = subTotal,
                DiscountAmount = discountAmount,
                TotalAmount = totalAmount,
                Status = isInstantFreeOrder ? OrderStatuses.Paid : OrderStatuses.Pending,
                PaymentMethod = isInstantFreeOrder ? "Free" : null,
                PaymentTransactionId = isInstantFreeOrder ? $"FREE-{orderCode}" : null,
                ExpiresAt = isInstantFreeOrder ? now : now.AddMinutes(ReservationMinutes),
                PaidAt = isInstantFreeOrder ? now : null,
                CreatedAt = now
            };

            foreach (var item in normalizedItems)
            {
                var tt = ticketTypes[item.TicketTypeId];
                order.OrderItems.Add(new OrderItem
                {
                    Id = Guid.NewGuid(),
                    OrderId = orderId,
                    TicketTypeId = item.TicketTypeId,
                    Quantity = item.Quantity,
                    UnitPrice = tt.Price
                });

                if (isInstantFreeOrder)
                {
                    for (var i = 0; i < item.Quantity; i++)
                    {
                        var ticketCode = _qrService.GenerateTicketCode();
                        order.Tickets.Add(new Ticket
                        {
                            Id = Guid.NewGuid(),
                            OrderId = orderId,
                            TicketTypeId = item.TicketTypeId,
                            TicketCode = ticketCode,
                            QrSignature = _qrService.ComputeSignature(ticketCode, request.EventId),
                            IsCheckedIn = false
                        });
                    }
                }
            }

            _db.Orders.Add(order);
            await _db.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);

            return new BookingResult(true, false, null, order);
        }
        finally
        {
            await _lockService.ReleaseMultiLocksAsync(locks);
        }
    }

    public async Task<PaymentCompletionResult> CompletePaymentAsync(
        string orderCode,
        string gateway,
        string externalTransactionId,
        decimal paidAmount,
        bool isSuccess,
        string? rawPayload,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(orderCode))
        {
            return new PaymentCompletionResult(false, false, "Mã đơn hàng không hợp lệ.", null);
        }

        var order = await _db.Orders
            .Include(o => o.OrderItems)
            .Include(o => o.Tickets)
            .FirstOrDefaultAsync(o => o.OrderCode == orderCode, ct);

        if (order == null)
        {
            return new PaymentCompletionResult(false, false, "Không tìm thấy đơn hàng.", null);
        }

        var now = DateTime.UtcNow;

        if (!isSuccess)
        {
            _db.PaymentTransactions.Add(new PaymentTransaction
            {
                Id = Guid.NewGuid(),
                OrderId = order.Id,
                Gateway = gateway,
                ExternalTransactionId = externalTransactionId,
                Amount = paidAmount,
                Status = PaymentTransactionStatuses.Failed,
                RawPayload = rawPayload,
                CreatedAt = now
            });
            await _db.SaveChangesAsync(ct);

            return new PaymentCompletionResult(false, false, "Giao dịch thanh toán không thành công. Bạn có thể thử thanh toán lại trước khi hết thời gian giữ chỗ.", order);
        }

        // Idempotency: nếu đơn đã Paid thì không xử lý sinh vé trùng
        if (order.Status == OrderStatuses.Paid)
        {
            return new PaymentCompletionResult(true, true, null, order);
        }

        if (order.Status != OrderStatuses.Pending)
        {
            _db.PaymentTransactions.Add(new PaymentTransaction
            {
                Id = Guid.NewGuid(),
                OrderId = order.Id,
                Gateway = gateway,
                ExternalTransactionId = externalTransactionId,
                Amount = paidAmount,
                Status = PaymentTransactionStatuses.Failed,
                RawPayload = rawPayload,
                CreatedAt = now
            });
            await _db.SaveChangesAsync(ct);

            return new PaymentCompletionResult(false, false, "Đơn hàng đã hết hạn giữ chỗ hoặc đã bị hủy trước đó.", order);
        }

        if (Math.Abs(paidAmount - order.TotalAmount) >= 0.01m)
        {
            _db.PaymentTransactions.Add(new PaymentTransaction
            {
                Id = Guid.NewGuid(),
                OrderId = order.Id,
                Gateway = gateway,
                ExternalTransactionId = externalTransactionId,
                Amount = paidAmount,
                Status = PaymentTransactionStatuses.Failed,
                RawPayload = rawPayload,
                CreatedAt = now
            });
            await _db.SaveChangesAsync(ct);

            return new PaymentCompletionResult(false, false, "Số tiền thanh toán không khớp với giá trị đơn hàng.", order);
        }

        await using var tx = await _db.Database.BeginTransactionAsync(ct);
        try
        {
            _db.PaymentTransactions.Add(new PaymentTransaction
            {
                Id = Guid.NewGuid(),
                OrderId = order.Id,
                Gateway = gateway,
                ExternalTransactionId = externalTransactionId,
                Amount = paidAmount,
                Status = PaymentTransactionStatuses.Success,
                RawPayload = rawPayload,
                CreatedAt = now
            });

            order.Status = OrderStatuses.Paid;
            order.PaidAt = now;
            order.PaymentMethod = gateway;
            order.PaymentTransactionId = externalTransactionId;

            foreach (var item in order.OrderItems.OrderBy(i => i.TicketTypeId))
            {
                var updated = await _db.Database.ExecuteSqlInterpolatedAsync(
                    $"UPDATE TicketTypes SET ReservedQuantity = ReservedQuantity - {item.Quantity}, SoldQuantity = SoldQuantity + {item.Quantity} WHERE Id = {item.TicketTypeId} AND ReservedQuantity >= {item.Quantity}",
                    ct);

                if (updated == 0)
                {
                    await tx.RollbackAsync(ct);
                    return new PaymentCompletionResult(false, false, "Không thể xác nhận tồn kho giữ chỗ cho đơn hàng này.", order);
                }

                for (var i = 0; i < item.Quantity; i++)
                {
                    var ticketCode = _qrService.GenerateTicketCode();
                    var ticket = new Ticket
                    {
                        Id = Guid.NewGuid(),
                        OrderId = order.Id,
                        TicketTypeId = item.TicketTypeId,
                        TicketCode = ticketCode,
                        QrSignature = _qrService.ComputeSignature(ticketCode, order.EventId),
                        IsCheckedIn = false
                    };
                    _db.Tickets.Add(ticket);
                }
            }

            await _db.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);

            return new PaymentCompletionResult(true, false, null, order);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            await tx.RollbackAsync(ct);
            _logger.LogWarning(ex, "Xung đột đồng thời khi hoàn tất thanh toán đơn {OrderCode}.", orderCode);

            var latest = await _db.Orders.AsNoTracking().FirstOrDefaultAsync(o => o.OrderCode == orderCode, ct);
            if (latest?.Status == OrderStatuses.Paid)
            {
                return new PaymentCompletionResult(true, true, null, latest);
            }

            return new PaymentCompletionResult(false, false, "Đơn hàng vừa bị thay đổi trạng thái (có thể đã hết hạn). Vui lòng kiểm tra lại.", latest);
        }
    }

    public async Task<OrderActionResult> CancelPendingOrderAsync(Guid orderId, Guid actorUserId, bool isAdmin, CancellationToken ct = default)
    {
        await using var tx = await _db.Database.BeginTransactionAsync(ct);
        try
        {
            var order = await _db.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.Id == orderId, ct);

            if (order == null)
            {
                return new OrderActionResult(false, "Không tìm thấy đơn hàng.");
            }

            if (!isAdmin && order.UserId != actorUserId)
            {
                return new OrderActionResult(false, "Bạn không có quyền thao tác trên đơn hàng này.");
            }

            if (order.Status != OrderStatuses.Pending)
            {
                return new OrderActionResult(false, "Chỉ có thể hủy đơn hàng đang ở trạng thái Chờ thanh toán.");
            }

            order.Status = OrderStatuses.Cancelled;

            foreach (var item in order.OrderItems.OrderBy(i => i.TicketTypeId))
            {
                await _db.Database.ExecuteSqlInterpolatedAsync(
                    $"UPDATE TicketTypes SET ReservedQuantity = CASE WHEN ReservedQuantity >= {item.Quantity} THEN ReservedQuantity - {item.Quantity} ELSE 0 END WHERE Id = {item.TicketTypeId}",
                    ct);
            }

            if (order.VoucherId.HasValue)
            {
                var voucherId = order.VoucherId.Value;
                await _db.Database.ExecuteSqlInterpolatedAsync(
                    $"UPDATE Vouchers SET UsedCount = CASE WHEN UsedCount > 0 THEN UsedCount - 1 ELSE 0 END WHERE Id = {voucherId}",
                    ct);
            }

            await _db.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);
            return new OrderActionResult(true, null);
        }
        catch (DbUpdateConcurrencyException)
        {
            await tx.RollbackAsync(ct);
            return new OrderActionResult(false, "Đơn hàng vừa được cập nhật đồng thời. Vui lòng tải lại trang.");
        }
    }

    public async Task<OrderActionResult> RefundPaidOrderAsync(Guid orderId, Guid actorUserId, bool isAdmin, CancellationToken ct = default)
    {
        await using var tx = await _db.Database.BeginTransactionAsync(ct);
        try
        {
            var order = await _db.Orders
                .Include(o => o.Event)
                .Include(o => o.OrderItems)
                .Include(o => o.Tickets)
                .FirstOrDefaultAsync(o => o.Id == orderId, ct);

            if (order == null)
            {
                return new OrderActionResult(false, "Không tìm thấy đơn hàng.");
            }

            if (!isAdmin && order.Event.OrganizerId != actorUserId)
            {
                return new OrderActionResult(false, "Bạn không có quyền hoàn vé cho đơn hàng thuộc sự kiện này.");
            }

            if (order.Status != OrderStatuses.Paid)
            {
                return new OrderActionResult(false, "Chỉ có thể hoàn vé cho đơn hàng đã thanh toán.");
            }

            if (order.Event.StartTime <= DateTime.UtcNow)
            {
                return new OrderActionResult(false, "Không thể hoàn vé vì sự kiện đã bắt đầu hoặc đã kết thúc.");
            }

            if (order.Tickets.Any(t => t.IsCheckedIn))
            {
                return new OrderActionResult(false, "Không thể hoàn vé vì đơn hàng đã có vé thực hiện check-in.");
            }

            order.Status = OrderStatuses.Refunded;

            foreach (var item in order.OrderItems.OrderBy(i => i.TicketTypeId))
            {
                await _db.Database.ExecuteSqlInterpolatedAsync(
                    $"UPDATE TicketTypes SET SoldQuantity = CASE WHEN SoldQuantity >= {item.Quantity} THEN SoldQuantity - {item.Quantity} ELSE 0 END WHERE Id = {item.TicketTypeId}",
                    ct);
            }

            await _db.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);
            return new OrderActionResult(true, null);
        }
        catch (DbUpdateConcurrencyException)
        {
            await tx.RollbackAsync(ct);
            return new OrderActionResult(false, "Đơn hàng vừa được cập nhật đồng thời. Vui lòng thử lại.");
        }
    }

    public async Task<bool> ExpireSingleOrderAsync(Guid orderId, CancellationToken ct = default)
    {
        await using var tx = await _db.Database.BeginTransactionAsync(ct);
        try
        {
            var now = DateTime.UtcNow;
            var order = await _db.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.Id == orderId, ct);

            if (order == null || order.Status != OrderStatuses.Pending || order.ExpiresAt >= now)
            {
                return false;
            }

            order.Status = OrderStatuses.Expired;

            foreach (var item in order.OrderItems.OrderBy(i => i.TicketTypeId))
            {
                await _db.Database.ExecuteSqlInterpolatedAsync(
                    $"UPDATE TicketTypes SET ReservedQuantity = CASE WHEN ReservedQuantity >= {item.Quantity} THEN ReservedQuantity - {item.Quantity} ELSE 0 END WHERE Id = {item.TicketTypeId}",
                    ct);
            }

            if (order.VoucherId.HasValue)
            {
                var voucherId = order.VoucherId.Value;
                await _db.Database.ExecuteSqlInterpolatedAsync(
                    $"UPDATE Vouchers SET UsedCount = CASE WHEN UsedCount > 0 THEN UsedCount - 1 ELSE 0 END WHERE Id = {voucherId}",
                    ct);
            }

            await _db.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);
            return true;
        }
        catch (DbUpdateConcurrencyException)
        {
            await tx.RollbackAsync(ct);
            return false;
        }
    }

    public async Task<CheckInResult> CheckInTicketAsync(
        Guid eventId,
        string rawQrPayload,
        Guid actorUserId,
        bool isAdmin,
        CancellationToken ct = default)
    {
        var ev = await _db.Events
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == eventId, ct);

        if (ev == null)
        {
            return new CheckInResult(false, false, "Không tìm thấy sự kiện.");
        }

        if (!isAdmin && ev.OrganizerId != actorUserId)
        {
            return new CheckInResult(false, false, "Bạn không có quyền check-in vé cho sự kiện này.");
        }

        if (!_qrService.TryParseQrPayload(rawQrPayload, out var ticketCode, out var payloadEventId, out var providedSig))
        {
            return new CheckInResult(false, false, "Định dạng mã QR không hợp lệ. Chuỗi chuẩn phải là TicketCode|EventId|Signature.");
        }

        if (payloadEventId != eventId)
        {
            return new CheckInResult(false, false, "Mã QR này thuộc một sự kiện khác, không thể check-in tại đây.", TicketCode: ticketCode);
        }

        if (!_qrService.VerifySignature(ticketCode, payloadEventId, providedSig))
        {
            return new CheckInResult(false, false, "Cảnh báo bảo mật: Chữ ký HMAC-SHA256 của mã QR không hợp lệ!", TicketCode: ticketCode);
        }

        var ticket = await _db.Tickets
            .AsNoTracking()
            .Include(t => t.TicketType)
            .Include(t => t.Order)
                .ThenInclude(o => o.User)
            .FirstOrDefaultAsync(t => t.TicketCode == ticketCode, ct);

        if (ticket == null || ticket.Order.EventId != eventId)
        {
            return new CheckInResult(false, false, $"Không tìm thấy vé mã '{ticketCode}' thuộc sự kiện này.", TicketCode: ticketCode);
        }

        if (ticket.Order.Status != OrderStatuses.Paid)
        {
            return new CheckInResult(
                false,
                false,
                $"Vé không hợp lệ vì đơn hàng đang ở trạng thái '{EventDisplayHelper.OrderStatusLabel(ticket.Order.Status)}'.",
                TicketCode: ticket.TicketCode,
                TicketTypeName: ticket.TicketType.Name,
                AttendeeName: ticket.Order.User.FullName,
                AttendeeEmail: ticket.Order.User.Email,
                OrderCode: ticket.Order.OrderCode);
        }

        // Cập nhật nguyên tử chống race condition khi quét đúp QR đồng thời (SPEC 7.2 bước 4)
        var now = DateTime.UtcNow;
        var rowsAffected = await _db.Database.ExecuteSqlInterpolatedAsync(
            $"UPDATE Tickets SET IsCheckedIn = 1, CheckedInAt = {now}, CheckedInBy = {actorUserId} WHERE Id = {ticket.Id} AND IsCheckedIn = 0",
            ct);

        if (rowsAffected == 1)
        {
            return new CheckInResult(
                true,
                false,
                "Check-in thành công! Chào mừng khán giả vào sự kiện.",
                TicketCode: ticket.TicketCode,
                TicketTypeName: ticket.TicketType.Name,
                AttendeeName: ticket.Order.User.FullName,
                AttendeeEmail: ticket.Order.User.Email,
                OrderCode: ticket.Order.OrderCode,
                CheckedInAt: now);
        }

        var latestCheckedInAt = await _db.Tickets
            .AsNoTracking()
            .Where(t => t.Id == ticket.Id)
            .Select(t => t.CheckedInAt)
            .FirstOrDefaultAsync(ct);

        var timeText = latestCheckedInAt.HasValue
            ? VietnamTimeHelper.FormatDateTime(latestCheckedInAt.Value)
            : "trước đó";

        return new CheckInResult(
            false,
            true,
            $"Cảnh báo: Vé '{ticket.TicketCode}' đã được check-in lúc {timeText}!",
            TicketCode: ticket.TicketCode,
            TicketTypeName: ticket.TicketType.Name,
            AttendeeName: ticket.Order.User.FullName,
            AttendeeEmail: ticket.Order.User.Email,
            OrderCode: ticket.Order.OrderCode,
            CheckedInAt: latestCheckedInAt);
    }

    private static string GenerateOrderCode()
    {
        Span<byte> bytes = stackalloc byte[3];
        RandomNumberGenerator.Fill(bytes);
        return $"ORD-{VietnamTimeHelper.NowVietnam:yyyyMMdd}-{Convert.ToHexString(bytes)}";
    }
}
