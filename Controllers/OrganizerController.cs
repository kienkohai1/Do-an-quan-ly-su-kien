using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using quản_lý_sự_kiện.Data;
using quản_lý_sự_kiện.Models.Entities;
using quản_lý_sự_kiện.Models.ViewModels;
using quản_lý_sự_kiện.Services;

namespace quản_lý_sự_kiện.Controllers;

[Authorize(Roles = $"{UserRoles.Organizer},{UserRoles.Admin}")]
public class OrganizerController : Controller
{
    private readonly AppDbContext _db;
    private readonly IImageUploadService _imageUpload;
    private readonly IAiSyncService _aiSync;
    private readonly IBookingService _bookingService;

    public OrganizerController(
        AppDbContext db,
        IImageUploadService imageUpload,
        IAiSyncService aiSync,
        IBookingService bookingService)
    {
        _db = db;
        _imageUpload = imageUpload;
        _aiSync = aiSync;
        _bookingService = bookingService;
    }

    // 1. Dashboard danh sách sự kiện của Organizer
    [HttpGet]
    public async Task<IActionResult> Index(string? status, CancellationToken cancellationToken = default)
    {
        var userId = User.GetUserId();
        if (!userId.HasValue)
        {
            return Challenge();
        }

        var baseQuery = _db.Events
            .AsNoTracking()
            .Where(e => e.OrganizerId == userId.Value);

        var allRows = await baseQuery
            .OrderByDescending(e => e.CreatedAt)
            .Select(e => new OrganizerEventRowViewModel
            {
                Id = e.Id,
                Title = e.Title,
                Slug = e.Slug,
                Category = e.Category,
                City = e.City,
                Status = e.Status,
                StartTime = e.StartTime,
                EndTime = e.EndTime,
                TicketTypeCount = e.TicketTypes.Count,
                TotalQuantity = e.TicketTypes.Sum(t => t.TotalQuantity),
                SoldQuantity = e.TicketTypes.Sum(t => t.SoldQuantity),
                ReservedQuantity = e.TicketTypes.Sum(t => t.ReservedQuantity),
                Revenue = e.Orders
                    .Where(o => o.Status == OrderStatuses.Paid)
                    .Sum(o => (decimal?)o.TotalAmount) ?? 0m
            })
            .ToListAsync(cancellationToken);

        var filtered = string.IsNullOrWhiteSpace(status)
            ? allRows
            : allRows.Where(r => r.Status == status).ToList();

        var vm = new OrganizerDashboardViewModel
        {
            TotalEvents = allRows.Count,
            PublishedEvents = allRows.Count(r => r.Status == EventStatuses.Published),
            PendingEvents = allRows.Count(r => r.Status == EventStatuses.Pending),
            TotalTicketsSold = allRows.Sum(r => r.SoldQuantity),
            TotalRevenue = allRows.Sum(r => r.Revenue),
            StatusFilter = status,
            Events = filtered
        };

        return View(vm);
    }

    // 2. Tạo sự kiện mới
    [HttpGet]
    public IActionResult CreateEvent()
    {
        var defaultStart = VietnamTimeHelper.NowVietnam.Date.AddDays(7).AddHours(19);
        var model = new EventFormViewModel
        {
            StartTimeLocal = defaultStart,
            EndTimeLocal = defaultStart.AddHours(3),
            SubmitForApproval = false
        };
        return View("EventForm", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateEvent(EventFormViewModel model, CancellationToken cancellationToken = default)
    {
        var userId = User.GetUserId();
        if (!userId.HasValue)
        {
            return Challenge();
        }

        ValidateEventForm(model);
        if (!ModelState.IsValid)
        {
            return View("EventForm", model);
        }

        string? bannerUrl = string.IsNullOrWhiteSpace(model.ExistingBannerUrl) ? null : model.ExistingBannerUrl.Trim();
        if (model.BannerFile is { Length: > 0 })
        {
            var upload = await _imageUpload.SaveEventBannerAsync(model.BannerFile, cancellationToken);
            if (!upload.Success)
            {
                ModelState.AddModelError(nameof(model.BannerFile), upload.ErrorMessage ?? "Không thể tải ảnh lên.");
                return View("EventForm", model);
            }
            bannerUrl = upload.Url;
        }

        var now = DateTime.UtcNow;
        var slug = await SlugHelper.GenerateUniqueEventSlugAsync(_db, model.Title, null, cancellationToken);

        var ev = new Event
        {
            Id = Guid.NewGuid(),
            OrganizerId = userId.Value,
            Title = model.Title.Trim(),
            Slug = slug,
            Category = model.Category,
            Description = model.Description.Trim(),
            City = model.City.Trim(),
            VenueName = model.VenueName.Trim(),
            VenueAddress = model.VenueAddress.Trim(),
            BannerUrl = bannerUrl,
            StartTime = VietnamTimeHelper.FromVietnamLocalToUtc(model.StartTimeLocal),
            EndTime = VietnamTimeHelper.FromVietnamLocalToUtc(model.EndTimeLocal),
            Status = model.SubmitForApproval ? EventStatuses.Pending : EventStatuses.Draft,
            CreatedAt = now,
            UpdatedAt = now
        };

        _db.Events.Add(ev);
        await _db.SaveChangesAsync(cancellationToken);

        TempData["SuccessMessage"] = ev.Status == EventStatuses.Pending
            ? "Đã tạo sự kiện và gửi yêu cầu phê duyệt. Bạn hãy thêm các hạng vé bên dưới."
            : "Đã tạo bản nháp sự kiện. Hãy thêm hạng vé trước khi gửi Admin duyệt.";

        return RedirectToAction(nameof(ManageEvent), new { id = ev.Id, tab = "tickets" });
    }

    // 3. Chỉnh sửa sự kiện
    [HttpGet]
    public async Task<IActionResult> EditEvent(Guid id, CancellationToken cancellationToken = default)
    {
        var ev = await LoadOwnedEventAsync(id, cancellationToken);
        if (ev == null)
        {
            return NotFound();
        }

        if (ev.Status == EventStatuses.Cancelled)
        {
            TempData["ErrorMessage"] = "Không thể chỉnh sửa sự kiện đã bị hủy.";
            return RedirectToAction(nameof(ManageEvent), new { id });
        }

        var model = new EventFormViewModel
        {
            Id = ev.Id,
            Title = ev.Title,
            Category = ev.Category,
            Description = ev.Description,
            City = ev.City,
            VenueName = ev.VenueName,
            VenueAddress = ev.VenueAddress,
            StartTimeLocal = VietnamTimeHelper.ToVietnamTime(ev.StartTime),
            EndTimeLocal = VietnamTimeHelper.ToVietnamTime(ev.EndTime),
            ExistingBannerUrl = ev.BannerUrl,
            CurrentStatus = ev.Status,
            SubmitForApproval = ev.Status == EventStatuses.Pending
        };

        return View("EventForm", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditEvent(Guid id, EventFormViewModel model, CancellationToken cancellationToken = default)
    {
        var ev = await LoadOwnedEventAsync(id, cancellationToken);
        if (ev == null)
        {
            return NotFound();
        }

        if (ev.Status == EventStatuses.Cancelled)
        {
            TempData["ErrorMessage"] = "Không thể chỉnh sửa sự kiện đã bị hủy.";
            return RedirectToAction(nameof(ManageEvent), new { id });
        }

        model.Id = ev.Id;
        model.CurrentStatus = ev.Status;
        ValidateEventForm(model);

        if (!ModelState.IsValid)
        {
            return View("EventForm", model);
        }

        if (model.BannerFile is { Length: > 0 })
        {
            var upload = await _imageUpload.SaveEventBannerAsync(model.BannerFile, cancellationToken);
            if (!upload.Success)
            {
                ModelState.AddModelError(nameof(model.BannerFile), upload.ErrorMessage ?? "Không thể tải ảnh lên.");
                return View("EventForm", model);
            }

            _imageUpload.DeleteBannerIfManaged(ev.BannerUrl);
            ev.BannerUrl = upload.Url;
        }
        else if (!string.IsNullOrWhiteSpace(model.ExistingBannerUrl))
        {
            ev.BannerUrl = model.ExistingBannerUrl.Trim();
        }

        var titleChanged = !string.Equals(ev.Title, model.Title.Trim(), StringComparison.Ordinal);
        ev.Title = model.Title.Trim();
        if (titleChanged)
        {
            ev.Slug = await SlugHelper.GenerateUniqueEventSlugAsync(_db, ev.Title, ev.Id, cancellationToken);
        }

        ev.Category = model.Category;
        ev.Description = model.Description.Trim();
        ev.City = model.City.Trim();
        ev.VenueName = model.VenueName.Trim();
        ev.VenueAddress = model.VenueAddress.Trim();
        ev.StartTime = VietnamTimeHelper.FromVietnamLocalToUtc(model.StartTimeLocal);
        ev.EndTime = VietnamTimeHelper.FromVietnamLocalToUtc(model.EndTimeLocal);
        ev.UpdatedAt = DateTime.UtcNow;

        var wasPublished = ev.Status == EventStatuses.Published;
        var isAdmin = User.IsInRole(UserRoles.Admin);
        var movedBackToPending = false;

        if (wasPublished && !isAdmin)
        {
            // Theo yêu cầu: Organizer sửa sự kiện đang Published -> tự động đưa về Pending chờ Admin duyệt lại
            ev.Status = EventStatuses.Pending;
            movedBackToPending = true;
        }
        else if ((ev.Status == EventStatuses.Draft || ev.Status == EventStatuses.Rejected) && model.SubmitForApproval)
        {
            ev.Status = EventStatuses.Pending;
        }

        await _db.SaveChangesAsync(cancellationToken);

        if (movedBackToPending)
        {
            await _aiSync.DeleteEventAsync(ev.Id, cancellationToken);
            TempData["InfoMessage"] = "Đã lưu thay đổi. Vì sự kiện đang công khai đã được chỉnh sửa, trạng thái đã chuyển về 'Chờ duyệt' để Quản trị viên duyệt lại.";
        }
        else if (ev.Status == EventStatuses.Published)
        {
            await _aiSync.SyncEventAsync(ev.Id, cancellationToken);
            TempData["SuccessMessage"] = "Đã cập nhật thông tin sự kiện.";
        }
        else
        {
            TempData["SuccessMessage"] = "Đã cập nhật thông tin sự kiện thành công.";
        }

        return RedirectToAction(nameof(ManageEvent), new { id = ev.Id });
    }

    // 4. Gửi duyệt sự kiện (Draft / Rejected -> Pending)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SubmitForApproval(Guid id, CancellationToken cancellationToken = default)
    {
        var ev = await LoadOwnedEventAsync(id, cancellationToken, includeDetails: true);
        if (ev == null)
        {
            return NotFound();
        }

        if (ev.Status != EventStatuses.Draft && ev.Status != EventStatuses.Rejected)
        {
            TempData["InfoMessage"] = "Sự kiện hiện không ở trạng thái Bản nháp hoặc Bị từ chối.";
            return RedirectToAction(nameof(ManageEvent), new { id });
        }

        if (!ev.TicketTypes.Any())
        {
            TempData["ErrorMessage"] = "Vui lòng tạo ít nhất 01 hạng vé trước khi gửi duyệt sự kiện.";
            return RedirectToAction(nameof(ManageEvent), new { id, tab = "tickets" });
        }

        ev.Status = EventStatuses.Pending;
        ev.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(cancellationToken);

        TempData["SuccessMessage"] = "Đã gửi sự kiện lên Quản trị viên phê duyệt.";
        return RedirectToAction(nameof(ManageEvent), new { id });
    }

    // 5. Hủy sự kiện
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelEvent(Guid id, CancellationToken cancellationToken = default)
    {
        var ev = await LoadOwnedEventAsync(id, cancellationToken);
        if (ev == null)
        {
            return NotFound();
        }

        if (ev.Status == EventStatuses.Cancelled)
        {
            TempData["InfoMessage"] = "Sự kiện đã ở trạng thái hủy.";
            return RedirectToAction(nameof(ManageEvent), new { id });
        }

        ev.Status = EventStatuses.Cancelled;
        ev.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(cancellationToken);
        await _aiSync.DeleteEventAsync(ev.Id, cancellationToken);

        TempData["SuccessMessage"] = $"Đã hủy sự kiện '{ev.Title}'.";
        return RedirectToAction(nameof(Index));
    }

    // 6. Không gian quản lý chi tiết 1 sự kiện (Hạng vé, Voucher, FAQ)
    [HttpGet]
    public async Task<IActionResult> ManageEvent(Guid id, string tab = "tickets", CancellationToken cancellationToken = default)
    {
        var ev = await LoadOwnedEventAsync(id, cancellationToken, includeDetails: true);
        if (ev == null)
        {
            return NotFound();
        }

        var revenue = await _db.Orders
            .AsNoTracking()
            .Where(o => o.EventId == ev.Id && o.Status == OrderStatuses.Paid)
            .SumAsync(o => (decimal?)o.TotalAmount, cancellationToken) ?? 0m;

        var nowVn = VietnamTimeHelper.NowVietnam;
        var eventStartVn = VietnamTimeHelper.ToVietnamTime(ev.StartTime);
        var defaultSaleEnd = eventStartVn > nowVn ? eventStartVn : nowVn.AddDays(7);

        var vm = new OrganizerManageEventViewModel
        {
            Id = ev.Id,
            Title = ev.Title,
            Slug = ev.Slug,
            Category = ev.Category,
            City = ev.City,
            VenueName = ev.VenueName,
            Status = ev.Status,
            StartTime = ev.StartTime,
            EndTime = ev.EndTime,
            ActiveTab = tab is "tickets" or "vouchers" or "faqs" ? tab : "tickets",
            TotalQuantity = ev.TicketTypes.Sum(t => t.TotalQuantity),
            SoldQuantity = ev.TicketTypes.Sum(t => t.SoldQuantity),
            ReservedQuantity = ev.TicketTypes.Sum(t => t.ReservedQuantity),
            Revenue = revenue,
            TicketTypes = ev.TicketTypes.OrderBy(t => t.Price).ToList(),
            Vouchers = ev.Vouchers.OrderByDescending(v => v.IsActive).ThenBy(v => v.Code).ToList(),
            Faqs = ev.Faqs.OrderByDescending(f => f.UpdatedAt).ToList(),
            NewTicketType = new TicketTypeFormViewModel
            {
                EventId = ev.Id,
                SaleStartTimeLocal = nowVn,
                SaleEndTimeLocal = defaultSaleEnd
            },
            NewVoucher = new VoucherFormViewModel
            {
                EventId = ev.Id,
                ValidFromLocal = nowVn,
                ValidToLocal = defaultSaleEnd,
                IsActive = true
            },
            NewFaq = new FaqFormViewModel
            {
                EventId = ev.Id,
                Category = "General"
            }
        };

        return View(vm);
    }

    // ==================== TICKET TYPES CRUD ====================

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddTicketType(TicketTypeFormViewModel model, CancellationToken cancellationToken = default)
    {
        var ev = await LoadOwnedEventAsync(model.EventId, cancellationToken);
        if (ev == null)
        {
            return NotFound();
        }

        if (string.IsNullOrWhiteSpace(model.Name) || model.Price < 0 || model.TotalQuantity <= 0)
        {
            TempData["ErrorMessage"] = "Thông tin hạng vé không hợp lệ (tên bắt buộc, giá >= 0, số lượng > 0).";
            return RedirectToAction(nameof(ManageEvent), new { id = ev.Id, tab = "tickets" });
        }

        if (model.SaleEndTimeLocal < model.SaleStartTimeLocal)
        {
            TempData["ErrorMessage"] = "Thời gian kết thúc mở bán phải lớn hơn hoặc bằng thời gian bắt đầu mở bán.";
            return RedirectToAction(nameof(ManageEvent), new { id = ev.Id, tab = "tickets" });
        }

        var tt = new TicketType
        {
            Id = Guid.NewGuid(),
            EventId = ev.Id,
            Name = model.Name.Trim(),
            Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim(),
            Price = model.Price,
            TotalQuantity = model.TotalQuantity,
            SoldQuantity = 0,
            ReservedQuantity = 0,
            SaleStartTime = VietnamTimeHelper.FromVietnamLocalToUtc(model.SaleStartTimeLocal),
            SaleEndTime = VietnamTimeHelper.FromVietnamLocalToUtc(model.SaleEndTimeLocal)
        };

        _db.TicketTypes.Add(tt);
        ev.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(cancellationToken);

        if (ev.Status == EventStatuses.Published)
        {
            await _aiSync.SyncEventAsync(ev.Id, cancellationToken);
        }

        TempData["SuccessMessage"] = $"Đã thêm hạng vé '{tt.Name}'.";
        return RedirectToAction(nameof(ManageEvent), new { id = ev.Id, tab = "tickets" });
    }

    [HttpGet]
    public async Task<IActionResult> EditTicketType(Guid id, CancellationToken cancellationToken = default)
    {
        var tt = await _db.TicketTypes
            .Include(t => t.Event)
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

        if (tt == null || !CanManage(tt.Event))
        {
            return NotFound();
        }

        var vm = new TicketTypeFormViewModel
        {
            Id = tt.Id,
            EventId = tt.EventId,
            EventTitle = tt.Event.Title,
            Name = tt.Name,
            Description = tt.Description,
            Price = tt.Price,
            TotalQuantity = tt.TotalQuantity,
            SoldQuantity = tt.SoldQuantity,
            ReservedQuantity = tt.ReservedQuantity,
            SaleStartTimeLocal = VietnamTimeHelper.ToVietnamTime(tt.SaleStartTime),
            SaleEndTimeLocal = VietnamTimeHelper.ToVietnamTime(tt.SaleEndTime)
        };

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditTicketType(Guid id, TicketTypeFormViewModel model, CancellationToken cancellationToken = default)
    {
        var tt = await _db.TicketTypes
            .Include(t => t.Event)
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

        if (tt == null || !CanManage(tt.Event))
        {
            return NotFound();
        }

        model.Id = tt.Id;
        model.EventId = tt.EventId;
        model.EventTitle = tt.Event.Title;
        model.SoldQuantity = tt.SoldQuantity;
        model.ReservedQuantity = tt.ReservedQuantity;

        var minAllowedQuantity = tt.SoldQuantity + tt.ReservedQuantity;
        if (model.TotalQuantity < minAllowedQuantity)
        {
            ModelState.AddModelError(
                nameof(model.TotalQuantity),
                $"Tổng số lượng không được nhỏ hơn số vé đã bán + đang giữ chỗ ({minAllowedQuantity}).");
        }

        if (model.SaleEndTimeLocal < model.SaleStartTimeLocal)
        {
            ModelState.AddModelError(
                nameof(model.SaleEndTimeLocal),
                "Thời gian kết thúc mở bán phải lớn hơn hoặc bằng thời gian bắt đầu.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        tt.Name = model.Name.Trim();
        tt.Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim();
        tt.Price = model.Price;
        tt.TotalQuantity = model.TotalQuantity;
        tt.SaleStartTime = VietnamTimeHelper.FromVietnamLocalToUtc(model.SaleStartTimeLocal);
        tt.SaleEndTime = VietnamTimeHelper.FromVietnamLocalToUtc(model.SaleEndTimeLocal);
        tt.Event.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(cancellationToken);

        if (tt.Event.Status == EventStatuses.Published)
        {
            await _aiSync.SyncEventAsync(tt.EventId, cancellationToken);
        }

        TempData["SuccessMessage"] = $"Đã cập nhật hạng vé '{tt.Name}'.";
        return RedirectToAction(nameof(ManageEvent), new { id = tt.EventId, tab = "tickets" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteTicketType(Guid id, CancellationToken cancellationToken = default)
    {
        var tt = await _db.TicketTypes
            .Include(t => t.Event)
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

        if (tt == null || !CanManage(tt.Event))
        {
            return NotFound();
        }

        // SPEC 7.4: Không được xóa TicketType khi SoldQuantity > 0 hoặc ReservedQuantity > 0
        if (tt.SoldQuantity > 0 || tt.ReservedQuantity > 0)
        {
            TempData["ErrorMessage"] = $"Không thể xóa hạng vé '{tt.Name}' vì đã có vé bán ra ({tt.SoldQuantity}) hoặc đang giữ chỗ ({tt.ReservedQuantity}).";
            return RedirectToAction(nameof(ManageEvent), new { id = tt.EventId, tab = "tickets" });
        }

        var hasOrderItems = await _db.OrderItems.AsNoTracking().AnyAsync(oi => oi.TicketTypeId == tt.Id, cancellationToken);
        if (hasOrderItems)
        {
            TempData["ErrorMessage"] = $"Không thể xóa hạng vé '{tt.Name}' vì đã phát sinh lịch sử đơn hàng.";
            return RedirectToAction(nameof(ManageEvent), new { id = tt.EventId, tab = "tickets" });
        }

        var eventId = tt.EventId;
        var isPublished = tt.Event.Status == EventStatuses.Published;
        _db.TicketTypes.Remove(tt);
        await _db.SaveChangesAsync(cancellationToken);

        if (isPublished)
        {
            await _aiSync.SyncEventAsync(eventId, cancellationToken);
        }

        TempData["SuccessMessage"] = $"Đã xóa hạng vé '{tt.Name}'.";
        return RedirectToAction(nameof(ManageEvent), new { id = eventId, tab = "tickets" });
    }

    // ==================== VOUCHERS CRUD ====================

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddVoucher(VoucherFormViewModel model, CancellationToken cancellationToken = default)
    {
        if (!model.EventId.HasValue)
        {
            return BadRequest();
        }

        var ev = await LoadOwnedEventAsync(model.EventId.Value, cancellationToken);
        if (ev == null)
        {
            return NotFound();
        }

        var normalizedCode = (model.Code ?? string.Empty).Trim().ToUpperInvariant();
        if (string.IsNullOrWhiteSpace(normalizedCode) || normalizedCode.Length < 3)
        {
            TempData["ErrorMessage"] = "Mã voucher phải có ít nhất 3 ký tự.";
            return RedirectToAction(nameof(ManageEvent), new { id = ev.Id, tab = "vouchers" });
        }

        if (model.DiscountType != DiscountTypes.Percent && model.DiscountType != DiscountTypes.FixedAmount)
        {
            TempData["ErrorMessage"] = "Loại giảm giá không hợp lệ.";
            return RedirectToAction(nameof(ManageEvent), new { id = ev.Id, tab = "vouchers" });
        }

        if (model.DiscountValue <= 0 || (model.DiscountType == DiscountTypes.Percent && model.DiscountValue > 100))
        {
            TempData["ErrorMessage"] = model.DiscountType == DiscountTypes.Percent
                ? "Mức giảm theo phần trăm phải nằm trong khoảng 1 - 100%."
                : "Số tiền giảm phải lớn hơn 0.";
            return RedirectToAction(nameof(ManageEvent), new { id = ev.Id, tab = "vouchers" });
        }

        if (model.MaxUsage <= 0 || model.ValidToLocal <= model.ValidFromLocal)
        {
            TempData["ErrorMessage"] = "Số lượt tối đa phải > 0 và ngày hết hạn phải sau ngày bắt đầu.";
            return RedirectToAction(nameof(ManageEvent), new { id = ev.Id, tab = "vouchers" });
        }

        var codeExists = await _db.Vouchers.AsNoTracking().AnyAsync(v => v.Code == normalizedCode, cancellationToken);
        if (codeExists)
        {
            TempData["ErrorMessage"] = $"Mã voucher '{normalizedCode}' đã tồn tại trên hệ thống. Vui lòng chọn mã khác.";
            return RedirectToAction(nameof(ManageEvent), new { id = ev.Id, tab = "vouchers" });
        }

        var voucher = new Voucher
        {
            Id = Guid.NewGuid(),
            EventId = ev.Id,
            Code = normalizedCode,
            DiscountType = model.DiscountType,
            DiscountValue = model.DiscountValue,
            MaxUsage = model.MaxUsage,
            UsedCount = 0,
            ValidFrom = VietnamTimeHelper.FromVietnamLocalToUtc(model.ValidFromLocal),
            ValidTo = VietnamTimeHelper.FromVietnamLocalToUtc(model.ValidToLocal),
            IsActive = model.IsActive
        };

        _db.Vouchers.Add(voucher);
        await _db.SaveChangesAsync(cancellationToken);

        TempData["SuccessMessage"] = $"Đã tạo mã giảm giá '{voucher.Code}'.";
        return RedirectToAction(nameof(ManageEvent), new { id = ev.Id, tab = "vouchers" });
    }

    [HttpGet]
    public async Task<IActionResult> EditVoucher(Guid id, CancellationToken cancellationToken = default)
    {
        var voucher = await _db.Vouchers
            .Include(v => v.Event)
            .FirstOrDefaultAsync(v => v.Id == id && v.EventId != null, cancellationToken);

        if (voucher == null || voucher.Event == null || !CanManage(voucher.Event))
        {
            return NotFound();
        }

        var vm = new VoucherFormViewModel
        {
            Id = voucher.Id,
            EventId = voucher.EventId,
            EventTitle = voucher.Event.Title,
            Code = voucher.Code,
            DiscountType = voucher.DiscountType,
            DiscountValue = voucher.DiscountValue,
            MaxUsage = voucher.MaxUsage,
            UsedCount = voucher.UsedCount,
            ValidFromLocal = VietnamTimeHelper.ToVietnamTime(voucher.ValidFrom),
            ValidToLocal = VietnamTimeHelper.ToVietnamTime(voucher.ValidTo),
            IsActive = voucher.IsActive
        };

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditVoucher(Guid id, VoucherFormViewModel model, CancellationToken cancellationToken = default)
    {
        var voucher = await _db.Vouchers
            .Include(v => v.Event)
            .FirstOrDefaultAsync(v => v.Id == id && v.EventId != null, cancellationToken);

        if (voucher == null || voucher.Event == null || !CanManage(voucher.Event))
        {
            return NotFound();
        }

        model.Id = voucher.Id;
        model.EventId = voucher.EventId;
        model.EventTitle = voucher.Event.Title;
        model.UsedCount = voucher.UsedCount;

        var normalizedCode = (model.Code ?? string.Empty).Trim().ToUpperInvariant();
        if (await _db.Vouchers.AsNoTracking().AnyAsync(v => v.Code == normalizedCode && v.Id != voucher.Id, cancellationToken))
        {
            ModelState.AddModelError(nameof(model.Code), $"Mã '{normalizedCode}' đã tồn tại.");
        }

        if (model.DiscountType == DiscountTypes.Percent && model.DiscountValue > 100)
        {
            ModelState.AddModelError(nameof(model.DiscountValue), "Giảm giá theo % tối đa là 100%.");
        }

        if (model.MaxUsage < voucher.UsedCount)
        {
            ModelState.AddModelError(nameof(model.MaxUsage), $"Số lượt tối đa không được nhỏ hơn số lượt đã dùng ({voucher.UsedCount}).");
        }

        if (model.ValidToLocal <= model.ValidFromLocal)
        {
            ModelState.AddModelError(nameof(model.ValidToLocal), "Thời gian kết thúc phải lớn hơn thời gian bắt đầu.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        voucher.Code = normalizedCode;
        voucher.DiscountType = model.DiscountType;
        voucher.DiscountValue = model.DiscountValue;
        voucher.MaxUsage = model.MaxUsage;
        voucher.ValidFrom = VietnamTimeHelper.FromVietnamLocalToUtc(model.ValidFromLocal);
        voucher.ValidTo = VietnamTimeHelper.FromVietnamLocalToUtc(model.ValidToLocal);
        voucher.IsActive = model.IsActive;

        await _db.SaveChangesAsync(cancellationToken);

        TempData["SuccessMessage"] = $"Đã cập nhật mã giảm giá '{voucher.Code}'.";
        return RedirectToAction(nameof(ManageEvent), new { id = voucher.EventId, tab = "vouchers" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleVoucher(Guid id, CancellationToken cancellationToken = default)
    {
        var voucher = await _db.Vouchers
            .Include(v => v.Event)
            .FirstOrDefaultAsync(v => v.Id == id && v.EventId != null, cancellationToken);

        if (voucher == null || voucher.Event == null || !CanManage(voucher.Event))
        {
            return NotFound();
        }

        voucher.IsActive = !voucher.IsActive;
        await _db.SaveChangesAsync(cancellationToken);

        TempData["SuccessMessage"] = voucher.IsActive
            ? $"Đã kích hoạt voucher '{voucher.Code}'."
            : $"Đã tạm tắt voucher '{voucher.Code}'.";

        return RedirectToAction(nameof(ManageEvent), new { id = voucher.EventId, tab = "vouchers" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteVoucher(Guid id, CancellationToken cancellationToken = default)
    {
        var voucher = await _db.Vouchers
            .Include(v => v.Event)
            .FirstOrDefaultAsync(v => v.Id == id && v.EventId != null, cancellationToken);

        if (voucher == null || voucher.Event == null || !CanManage(voucher.Event))
        {
            return NotFound();
        }

        var hasOrders = voucher.UsedCount > 0 || await _db.Orders.AsNoTracking().AnyAsync(o => o.VoucherId == voucher.Id, cancellationToken);
        if (hasOrders)
        {
            TempData["ErrorMessage"] = $"Voucher '{voucher.Code}' đã được sử dụng trong đơn hàng nên không thể xóa. Bạn có thể tạm tắt nó.";
            return RedirectToAction(nameof(ManageEvent), new { id = voucher.EventId, tab = "vouchers" });
        }

        var eventId = voucher.EventId!.Value;
        _db.Vouchers.Remove(voucher);
        await _db.SaveChangesAsync(cancellationToken);

        TempData["SuccessMessage"] = $"Đã xóa voucher '{voucher.Code}'.";
        return RedirectToAction(nameof(ManageEvent), new { id = eventId, tab = "vouchers" });
    }

    // ==================== EVENT FAQS CRUD ====================

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddFaq(FaqFormViewModel model, CancellationToken cancellationToken = default)
    {
        if (!model.EventId.HasValue)
        {
            return BadRequest();
        }

        var ev = await LoadOwnedEventAsync(model.EventId.Value, cancellationToken);
        if (ev == null)
        {
            return NotFound();
        }

        if (string.IsNullOrWhiteSpace(model.Question) || string.IsNullOrWhiteSpace(model.Answer))
        {
            TempData["ErrorMessage"] = "Vui lòng nhập đầy đủ câu hỏi và câu trả lời.";
            return RedirectToAction(nameof(ManageEvent), new { id = ev.Id, tab = "faqs" });
        }

        var faq = new EventFaq
        {
            Id = Guid.NewGuid(),
            EventId = ev.Id,
            Category = string.IsNullOrWhiteSpace(model.Category) ? "General" : model.Category.Trim(),
            Question = model.Question.Trim(),
            Answer = model.Answer.Trim(),
            UpdatedAt = DateTime.UtcNow
        };

        _db.EventFaqs.Add(faq);
        await _db.SaveChangesAsync(cancellationToken);
        await _aiSync.SyncFaqAsync(faq.Id, cancellationToken);

        TempData["SuccessMessage"] = "Đã thêm FAQ riêng cho sự kiện.";
        return RedirectToAction(nameof(ManageEvent), new { id = ev.Id, tab = "faqs" });
    }

    [HttpGet]
    public async Task<IActionResult> EditFaq(Guid id, CancellationToken cancellationToken = default)
    {
        var faq = await _db.EventFaqs
            .Include(f => f.Event)
            .FirstOrDefaultAsync(f => f.Id == id && f.EventId != null, cancellationToken);

        if (faq == null || faq.Event == null || !CanManage(faq.Event))
        {
            return NotFound();
        }

        var vm = new FaqFormViewModel
        {
            Id = faq.Id,
            EventId = faq.EventId,
            EventTitle = faq.Event.Title,
            Category = faq.Category,
            Question = faq.Question,
            Answer = faq.Answer
        };

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditFaq(Guid id, FaqFormViewModel model, CancellationToken cancellationToken = default)
    {
        var faq = await _db.EventFaqs
            .Include(f => f.Event)
            .FirstOrDefaultAsync(f => f.Id == id && f.EventId != null, cancellationToken);

        if (faq == null || faq.Event == null || !CanManage(faq.Event))
        {
            return NotFound();
        }

        model.Id = faq.Id;
        model.EventId = faq.EventId;
        model.EventTitle = faq.Event.Title;

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        faq.Category = model.Category.Trim();
        faq.Question = model.Question.Trim();
        faq.Answer = model.Answer.Trim();
        faq.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(cancellationToken);
        await _aiSync.SyncFaqAsync(faq.Id, cancellationToken);

        TempData["SuccessMessage"] = "Đã cập nhật FAQ sự kiện.";
        return RedirectToAction(nameof(ManageEvent), new { id = faq.EventId, tab = "faqs" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteFaq(Guid id, CancellationToken cancellationToken = default)
    {
        var faq = await _db.EventFaqs
            .Include(f => f.Event)
            .FirstOrDefaultAsync(f => f.Id == id && f.EventId != null, cancellationToken);

        if (faq == null || faq.Event == null || !CanManage(faq.Event))
        {
            return NotFound();
        }

        var eventId = faq.EventId!.Value;
        _db.EventFaqs.Remove(faq);
        await _db.SaveChangesAsync(cancellationToken);
        await _aiSync.DeleteFaqAsync(id, cancellationToken);

        TempData["SuccessMessage"] = "Đã xóa FAQ sự kiện.";
        return RedirectToAction(nameof(ManageEvent), new { id = eventId, tab = "faqs" });
    }

    // ==================== QR CHECK-IN & ORDERS / REFUND ====================

    [HttpGet]
    public async Task<IActionResult> CheckIn(Guid id, CancellationToken cancellationToken = default)
    {
        var ev = await LoadOwnedEventAsync(id, cancellationToken);
        if (ev == null)
        {
            return NotFound();
        }

        var paidTicketsQuery = _db.Tickets
            .AsNoTracking()
            .Where(t => t.Order.EventId == ev.Id && t.Order.Status == OrderStatuses.Paid);

        var totalSold = await paidTicketsQuery.CountAsync(cancellationToken);
        var checkedInCount = await paidTicketsQuery.CountAsync(t => t.IsCheckedIn, cancellationToken);

        var recentCheckIns = await paidTicketsQuery
            .Where(t => t.IsCheckedIn && t.CheckedInAt != null)
            .OrderByDescending(t => t.CheckedInAt)
            .Take(15)
            .Select(t => new RecentCheckInItemViewModel
            {
                TicketCode = t.TicketCode,
                TicketTypeName = t.TicketType.Name,
                AttendeeName = t.Order.User.FullName,
                OrderCode = t.Order.OrderCode,
                CheckedInAt = t.CheckedInAt!.Value
            })
            .ToListAsync(cancellationToken);

        var vm = new OrganizerCheckInViewModel
        {
            EventId = ev.Id,
            EventTitle = ev.Title,
            EventSlug = ev.Slug,
            EventStatus = ev.Status,
            StartTime = ev.StartTime,
            VenueName = ev.VenueName,
            TotalSoldTickets = totalSold,
            CheckedInTickets = checkedInCount,
            RecentCheckIns = recentCheckIns
        };

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CheckIn([FromBody] CheckInRequestDto request, CancellationToken cancellationToken = default)
    {
        var userId = User.GetUserId();
        if (!userId.HasValue)
        {
            return Unauthorized();
        }

        if (request == null || request.EventId == Guid.Empty || string.IsNullOrWhiteSpace(request.QrPayload))
        {
            return BadRequest(new { success = false, alreadyCheckedIn = false, message = "Thiếu dữ liệu mã QR hoặc sự kiện." });
        }

        var result = await _bookingService.CheckInTicketAsync(
            request.EventId,
            request.QrPayload,
            userId.Value,
            User.IsInRole(UserRoles.Admin),
            cancellationToken);

        var paidTicketsQuery = _db.Tickets
            .AsNoTracking()
            .Where(t => t.Order.EventId == request.EventId && t.Order.Status == OrderStatuses.Paid);

        var totalSold = await paidTicketsQuery.CountAsync(cancellationToken);
        var checkedInCount = await paidTicketsQuery.CountAsync(t => t.IsCheckedIn, cancellationToken);

        return Json(new
        {
            success = result.Success,
            alreadyCheckedIn = result.AlreadyCheckedIn,
            message = result.Message,
            ticketCode = result.TicketCode,
            ticketTypeName = result.TicketTypeName,
            attendeeName = result.AttendeeName,
            attendeeEmail = result.AttendeeEmail,
            orderCode = result.OrderCode,
            checkedInAt = result.CheckedInAt.HasValue ? VietnamTimeHelper.FormatDateTime(result.CheckedInAt.Value) : null,
            totalSold,
            checkedInCount
        });
    }

    [HttpGet]
    public async Task<IActionResult> EventOrders(Guid id, string? status = null, CancellationToken cancellationToken = default)
    {
        var ev = await LoadOwnedEventAsync(id, cancellationToken);
        if (ev == null)
        {
            return NotFound();
        }

        var query = _db.Orders
            .AsNoTracking()
            .Where(o => o.EventId == ev.Id);

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(o => o.Status == status);
        }

        var now = DateTime.UtcNow;
        var rows = await query
            .OrderByDescending(o => o.CreatedAt)
            .Select(o => new OrganizerOrderRowViewModel
            {
                OrderId = o.Id,
                OrderCode = o.OrderCode,
                BuyerName = o.User.FullName,
                BuyerEmail = o.User.Email,
                Status = o.Status,
                PaymentMethod = o.PaymentMethod,
                TotalAmount = o.TotalAmount,
                TicketCount = o.OrderItems.Sum(i => i.Quantity),
                CheckedInCount = o.Tickets.Count(t => t.IsCheckedIn),
                CreatedAt = o.CreatedAt,
                PaidAt = o.PaidAt,
                CanRefund = o.Status == OrderStatuses.Paid && ev.StartTime > now && !o.Tickets.Any(t => t.IsCheckedIn)
            })
            .ToListAsync(cancellationToken);

        var vm = new OrganizerEventOrdersViewModel
        {
            EventId = ev.Id,
            EventTitle = ev.Title,
            EventSlug = ev.Slug,
            EventStartTime = ev.StartTime,
            StatusFilter = status,
            Orders = rows
        };

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RefundOrder(Guid orderId, CancellationToken cancellationToken = default)
    {
        var userId = User.GetUserId();
        if (!userId.HasValue)
        {
            return Challenge();
        }

        var orderInfo = await _db.Orders
            .AsNoTracking()
            .Where(o => o.Id == orderId)
            .Select(o => new { o.EventId, o.OrderCode })
            .FirstOrDefaultAsync(cancellationToken);

        if (orderInfo == null)
        {
            return NotFound();
        }

        var result = await _bookingService.RefundPaidOrderAsync(
            orderId,
            userId.Value,
            User.IsInRole(UserRoles.Admin),
            cancellationToken);

        if (result.Success)
        {
            TempData["SuccessMessage"] = $"Đã hoàn vé cho đơn {orderInfo.OrderCode}. Toàn bộ vé QR thuộc đơn này đã bị vô hiệu hóa.";
        }
        else
        {
            TempData["ErrorMessage"] = result.ErrorMessage ?? "Không thể hoàn vé cho đơn hàng này.";
        }

        return RedirectToAction(nameof(EventOrders), new { id = orderInfo.EventId });
    }

    // ==================== HELPERS ====================

    private void ValidateEventForm(EventFormViewModel model)
    {
        if (!EventDisplayHelper.AllCategories.Contains(model.Category))
        {
            ModelState.AddModelError(nameof(model.Category), "Thể loại sự kiện không hợp lệ.");
        }

        if (model.EndTimeLocal <= model.StartTimeLocal)
        {
            ModelState.AddModelError(nameof(model.EndTimeLocal), "Thời gian kết thúc phải lớn hơn thời gian bắt đầu.");
        }
    }

    private bool CanManage(Event ev)
    {
        if (User.IsInRole(UserRoles.Admin))
        {
            return true;
        }

        var userId = User.GetUserId();
        return userId.HasValue && ev.OrganizerId == userId.Value;
    }

    private async Task<Event?> LoadOwnedEventAsync(Guid id, CancellationToken cancellationToken, bool includeDetails = false)
    {
        IQueryable<Event> query = _db.Events;
        if (includeDetails)
        {
            query = query
                .Include(e => e.TicketTypes)
                .Include(e => e.Vouchers)
                .Include(e => e.Faqs);
        }

        var ev = await query.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        if (ev == null || !CanManage(ev))
        {
            return null;
        }

        return ev;
    }
}
