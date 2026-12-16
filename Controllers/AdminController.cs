using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using quản_lý_sự_kiện.Data;
using quản_lý_sự_kiện.Models.Entities;
using quản_lý_sự_kiện.Models.ViewModels;
using quản_lý_sự_kiện.Services;

namespace quản_lý_sự_kiện.Controllers;

[Authorize(Roles = UserRoles.Admin)]
public class AdminController : Controller
{
    private readonly AppDbContext _db;
    private readonly IAiSyncService _aiSync;

    public AdminController(AppDbContext db, IAiSyncService aiSync)
    {
        _db = db;
        _aiSync = aiSync;
    }

    // 1. Tổng quan & Kiểm duyệt sự kiện
    [HttpGet]
    public async Task<IActionResult> Index(string? status = null, string? keyword = null, CancellationToken cancellationToken = default)
    {
        var pendingCount = await _db.Events.AsNoTracking().CountAsync(e => e.Status == EventStatuses.Pending, cancellationToken);
        var publishedCount = await _db.Events.AsNoTracking().CountAsync(e => e.Status == EventStatuses.Published, cancellationToken);
        var usersCount = await _db.Users.AsNoTracking().CountAsync(cancellationToken);
        var globalFaqsCount = await _db.EventFaqs.AsNoTracking().CountAsync(f => f.EventId == null, cancellationToken);

        var query = _db.Events.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(e => e.Status == status);
        }

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var term = keyword.Trim();
            query = query.Where(e =>
                e.Title.Contains(term) ||
                e.City.Contains(term) ||
                e.Organizer.FullName.Contains(term) ||
                e.Organizer.Email.Contains(term));
        }

        var events = await query
            .OrderByDescending(e => e.Status == EventStatuses.Pending)
            .ThenByDescending(e => e.UpdatedAt)
            .Select(e => new AdminEventRowViewModel
            {
                Id = e.Id,
                Title = e.Title,
                Slug = e.Slug,
                Category = e.Category,
                City = e.City,
                OrganizerName = e.Organizer.FullName,
                OrganizerEmail = e.Organizer.Email,
                Status = e.Status,
                StartTime = e.StartTime,
                UpdatedAt = e.UpdatedAt,
                TicketTypeCount = e.TicketTypes.Count,
                TotalQuantity = e.TicketTypes.Sum(t => t.TotalQuantity),
                SoldQuantity = e.TicketTypes.Sum(t => t.SoldQuantity)
            })
            .ToListAsync(cancellationToken);

        var vm = new AdminDashboardViewModel
        {
            PendingEventsCount = pendingCount,
            PublishedEventsCount = publishedCount,
            TotalUsersCount = usersCount,
            GlobalFaqsCount = globalFaqsCount,
            StatusFilter = status,
            Keyword = keyword,
            Events = events
        };

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ApproveEvent(Guid id, string? returnStatus = null, CancellationToken cancellationToken = default)
    {
        var ev = await _db.Events
            .Include(e => e.TicketTypes)
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

        if (ev == null)
        {
            return NotFound();
        }

        if (!ev.TicketTypes.Any())
        {
            TempData["ErrorMessage"] = $"Không thể duyệt sự kiện '{ev.Title}' vì chưa có hạng vé nào.";
            return RedirectToAction(nameof(Index), new { status = returnStatus });
        }

        ev.Status = EventStatuses.Published;
        ev.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(cancellationToken);
        await _aiSync.SyncEventAsync(ev.Id, cancellationToken);

        TempData["SuccessMessage"] = $"Đã phê duyệt và công khai sự kiện '{ev.Title}'.";
        return RedirectToAction(nameof(Index), new { status = returnStatus });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RejectEvent(Guid id, string? returnStatus = null, CancellationToken cancellationToken = default)
    {
        var ev = await _db.Events.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        if (ev == null)
        {
            return NotFound();
        }

        ev.Status = EventStatuses.Rejected;
        ev.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(cancellationToken);
        await _aiSync.DeleteEventAsync(ev.Id, cancellationToken);

        TempData["InfoMessage"] = $"Đã từ chối sự kiện '{ev.Title}'.";
        return RedirectToAction(nameof(Index), new { status = returnStatus });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelEvent(Guid id, string? returnStatus = null, CancellationToken cancellationToken = default)
    {
        var ev = await _db.Events.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        if (ev == null)
        {
            return NotFound();
        }

        ev.Status = EventStatuses.Cancelled;
        ev.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(cancellationToken);
        await _aiSync.DeleteEventAsync(ev.Id, cancellationToken);

        TempData["InfoMessage"] = $"Đã hủy sự kiện '{ev.Title}'.";
        return RedirectToAction(nameof(Index), new { status = returnStatus });
    }

    // 2. Quản lý tài khoản & Phân quyền (Cấp quyền Organizer)
    [HttpGet]
    public async Task<IActionResult> Users(string? role = null, string? keyword = null, CancellationToken cancellationToken = default)
    {
        var currentAdminId = User.GetUserId() ?? Guid.Empty;
        var query = _db.Users.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(role))
        {
            query = query.Where(u => u.Role == role);
        }

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var term = keyword.Trim();
            query = query.Where(u => u.FullName.Contains(term) || u.Email.Contains(term));
        }

        var users = await query
            .OrderByDescending(u => u.CreatedAt)
            .Select(u => new AdminUserRowViewModel
            {
                Id = u.Id,
                FullName = u.FullName,
                Email = u.Email,
                PhoneNumber = u.PhoneNumber,
                Role = u.Role,
                IsActive = u.IsActive,
                CreatedAt = u.CreatedAt,
                OrganizedEventCount = u.OrganizedEvents.Count,
                OrderCount = u.Orders.Count
            })
            .ToListAsync(cancellationToken);

        var vm = new AdminUsersViewModel
        {
            RoleFilter = role,
            Keyword = keyword,
            CurrentAdminId = currentAdminId,
            Users = users
        };

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateUserRole(Guid id, string role, CancellationToken cancellationToken = default)
    {
        var currentAdminId = User.GetUserId();
        if (currentAdminId.HasValue && currentAdminId.Value == id)
        {
            TempData["ErrorMessage"] = "Bạn không thể tự thay đổi vai trò của chính tài khoản Admin đang đăng nhập.";
            return RedirectToAction(nameof(Users));
        }

        if (role != UserRoles.Attendee && role != UserRoles.Organizer && role != UserRoles.Admin)
        {
            TempData["ErrorMessage"] = "Vai trò được chọn không hợp lệ.";
            return RedirectToAction(nameof(Users));
        }

        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
        if (user == null)
        {
            return NotFound();
        }

        user.Role = role;
        await _db.SaveChangesAsync(cancellationToken);

        TempData["SuccessMessage"] = $"Đã cập nhật vai trò của {user.FullName} thành {EventDisplayHelper.RoleLabel(role)}.";
        return RedirectToAction(nameof(Users));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleUserActive(Guid id, CancellationToken cancellationToken = default)
    {
        var currentAdminId = User.GetUserId();
        if (currentAdminId.HasValue && currentAdminId.Value == id)
        {
            TempData["ErrorMessage"] = "Bạn không thể tự khóa tài khoản Admin đang đăng nhập.";
            return RedirectToAction(nameof(Users));
        }

        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
        if (user == null)
        {
            return NotFound();
        }

        user.IsActive = !user.IsActive;
        await _db.SaveChangesAsync(cancellationToken);

        TempData["SuccessMessage"] = user.IsActive
            ? $"Đã mở khóa tài khoản {user.Email}."
            : $"Đã khóa tài khoản {user.Email}.";
        return RedirectToAction(nameof(Users));
    }

    // 3. Quản lý FAQ Chính sách chung toàn sàn (EventId == null)
    [HttpGet]
    public async Task<IActionResult> Faqs(CancellationToken cancellationToken = default)
    {
        var faqs = await _db.EventFaqs
            .AsNoTracking()
            .Where(f => f.EventId == null)
            .OrderBy(f => f.Category)
            .ThenByDescending(f => f.UpdatedAt)
            .ToListAsync(cancellationToken);

        var vm = new AdminFaqsViewModel
        {
            GlobalFaqs = faqs,
            NewFaq = new FaqFormViewModel { Category = "General" }
        };
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddGlobalFaq(FaqFormViewModel model, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(model.Question) || string.IsNullOrWhiteSpace(model.Answer))
        {
            TempData["ErrorMessage"] = "Vui lòng nhập đầy đủ câu hỏi và câu trả lời.";
            return RedirectToAction(nameof(Faqs));
        }

        var faq = new EventFaq
        {
            Id = Guid.NewGuid(),
            EventId = null,
            Category = string.IsNullOrWhiteSpace(model.Category) ? "General" : model.Category.Trim(),
            Question = model.Question.Trim(),
            Answer = model.Answer.Trim(),
            UpdatedAt = DateTime.UtcNow
        };

        _db.EventFaqs.Add(faq);
        await _db.SaveChangesAsync(cancellationToken);
        await _aiSync.SyncFaqAsync(faq.Id, cancellationToken);

        TempData["SuccessMessage"] = "Đã thêm FAQ chính sách chung của sàn.";
        return RedirectToAction(nameof(Faqs));
    }

    [HttpGet]
    public async Task<IActionResult> EditGlobalFaq(Guid id, CancellationToken cancellationToken = default)
    {
        var faq = await _db.EventFaqs.FirstOrDefaultAsync(f => f.Id == id && f.EventId == null, cancellationToken);
        if (faq == null)
        {
            return NotFound();
        }

        return View(new FaqFormViewModel
        {
            Id = faq.Id,
            Category = faq.Category,
            Question = faq.Question,
            Answer = faq.Answer
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditGlobalFaq(Guid id, FaqFormViewModel model, CancellationToken cancellationToken = default)
    {
        var faq = await _db.EventFaqs.FirstOrDefaultAsync(f => f.Id == id && f.EventId == null, cancellationToken);
        if (faq == null)
        {
            return NotFound();
        }

        model.Id = faq.Id;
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

        TempData["SuccessMessage"] = "Đã cập nhật FAQ chính sách chung.";
        return RedirectToAction(nameof(Faqs));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteGlobalFaq(Guid id, CancellationToken cancellationToken = default)
    {
        var faq = await _db.EventFaqs.FirstOrDefaultAsync(f => f.Id == id && f.EventId == null, cancellationToken);
        if (faq == null)
        {
            return NotFound();
        }

        _db.EventFaqs.Remove(faq);
        await _db.SaveChangesAsync(cancellationToken);
        await _aiSync.DeleteFaqAsync(id, cancellationToken);

        TempData["SuccessMessage"] = "Đã xóa FAQ chính sách chung.";
        return RedirectToAction(nameof(Faqs));
    }

    // 4. Quản lý Voucher toàn sàn (EventId == null)
    [HttpGet]
    public async Task<IActionResult> Vouchers(CancellationToken cancellationToken = default)
    {
        var vouchers = await _db.Vouchers
            .AsNoTracking()
            .Where(v => v.EventId == null)
            .OrderByDescending(v => v.IsActive)
            .ThenBy(v => v.Code)
            .ToListAsync(cancellationToken);

        var nowVn = VietnamTimeHelper.NowVietnam;
        var vm = new AdminVouchersViewModel
        {
            GlobalVouchers = vouchers,
            NewVoucher = new VoucherFormViewModel
            {
                ValidFromLocal = nowVn,
                ValidToLocal = nowVn.AddDays(30),
                IsActive = true
            }
        };

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddGlobalVoucher(VoucherFormViewModel model, CancellationToken cancellationToken = default)
    {
        var normalizedCode = (model.Code ?? string.Empty).Trim().ToUpperInvariant();
        if (normalizedCode.Length < 3 || model.DiscountValue <= 0 || model.MaxUsage <= 0 || model.ValidToLocal <= model.ValidFromLocal)
        {
            TempData["ErrorMessage"] = "Thông tin voucher toàn sàn không hợp lệ.";
            return RedirectToAction(nameof(Vouchers));
        }

        if (model.DiscountType == DiscountTypes.Percent && model.DiscountValue > 100)
        {
            TempData["ErrorMessage"] = "Mức giảm phần trăm không được vượt quá 100%.";
            return RedirectToAction(nameof(Vouchers));
        }

        if (await _db.Vouchers.AsNoTracking().AnyAsync(v => v.Code == normalizedCode, cancellationToken))
        {
            TempData["ErrorMessage"] = $"Mã voucher '{normalizedCode}' đã tồn tại.";
            return RedirectToAction(nameof(Vouchers));
        }

        var voucher = new Voucher
        {
            Id = Guid.NewGuid(),
            EventId = null,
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

        TempData["SuccessMessage"] = $"Đã tạo voucher toàn sàn '{voucher.Code}'.";
        return RedirectToAction(nameof(Vouchers));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleGlobalVoucher(Guid id, CancellationToken cancellationToken = default)
    {
        var voucher = await _db.Vouchers.FirstOrDefaultAsync(v => v.Id == id && v.EventId == null, cancellationToken);
        if (voucher == null)
        {
            return NotFound();
        }

        voucher.IsActive = !voucher.IsActive;
        await _db.SaveChangesAsync(cancellationToken);

        TempData["SuccessMessage"] = voucher.IsActive
            ? $"Đã kích hoạt voucher '{voucher.Code}'."
            : $"Đã tạm tắt voucher '{voucher.Code}'.";
        return RedirectToAction(nameof(Vouchers));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteGlobalVoucher(Guid id, CancellationToken cancellationToken = default)
    {
        var voucher = await _db.Vouchers.FirstOrDefaultAsync(v => v.Id == id && v.EventId == null, cancellationToken);
        if (voucher == null)
        {
            return NotFound();
        }

        var hasOrders = voucher.UsedCount > 0 || await _db.Orders.AsNoTracking().AnyAsync(o => o.VoucherId == voucher.Id, cancellationToken);
        if (hasOrders)
        {
            TempData["ErrorMessage"] = $"Voucher '{voucher.Code}' đã được sử dụng nên không thể xóa.";
            return RedirectToAction(nameof(Vouchers));
        }

        _db.Vouchers.Remove(voucher);
        await _db.SaveChangesAsync(cancellationToken);

        TempData["SuccessMessage"] = $"Đã xóa voucher toàn sàn '{voucher.Code}'.";
        return RedirectToAction(nameof(Vouchers));
    }

    // 5. Đồng bộ lại toàn bộ Vector DB (SPEC 7.3 & 8.1)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResyncVectorDb(CancellationToken cancellationToken = default)
    {
        var result = await _aiSync.RebuildAllAsync(cancellationToken);
        if (result.Success)
        {
            TempData["SuccessMessage"] = $"Đã đồng bộ lại Vector DB thành công ({result.EventsIndexed} sự kiện, {result.FaqsIndexed} FAQ).";
        }
        else
        {
            TempData["ErrorMessage"] = result.ErrorMessage ?? "Không thể đồng bộ Vector DB.";
        }

        return RedirectToAction(nameof(Index));
    }

    // 6. Quản lý phiếu hỗ trợ CSKH chuyển tiếp từ AI Agent
    [HttpGet]
    public async Task<IActionResult> SupportTickets(string? status = null, CancellationToken cancellationToken = default)
    {
        var query = _db.SupportTickets.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(t => t.Status == status);
        }

        var tickets = await query
            .OrderByDescending(t => t.Status == SupportTicketStatuses.Open)
            .ThenByDescending(t => t.CreatedAt)
            .Select(t => new AdminSupportTicketRowViewModel
            {
                Id = t.Id,
                TicketNumber = t.TicketNumber,
                UserName = t.User != null ? t.User.FullName : null,
                UserEmail = t.User != null ? t.User.Email : null,
                OrderCode = t.OrderCode,
                SessionId = t.SessionId,
                Category = t.Category,
                Summary = t.Summary,
                Status = t.Status,
                CreatedAt = t.CreatedAt
            })
            .ToListAsync(cancellationToken);

        return View(new AdminSupportTicketsViewModel
        {
            StatusFilter = status,
            Tickets = tickets
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateSupportTicketStatus(Guid id, string status, CancellationToken cancellationToken = default)
    {
        if (status != SupportTicketStatuses.Open &&
            status != SupportTicketStatuses.InProgress &&
            status != SupportTicketStatuses.Resolved &&
            status != SupportTicketStatuses.Closed)
        {
            TempData["ErrorMessage"] = "Trạng thái phiếu hỗ trợ không hợp lệ.";
            return RedirectToAction(nameof(SupportTickets));
        }

        var ticket = await _db.SupportTickets.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
        if (ticket == null)
        {
            return NotFound();
        }

        ticket.Status = status;
        await _db.SaveChangesAsync(cancellationToken);

        TempData["SuccessMessage"] = $"Đã cập nhật phiếu {ticket.TicketNumber} sang '{EventDisplayHelper.SupportTicketStatusLabel(status)}'.";
        return RedirectToAction(nameof(SupportTickets));
    }
}
