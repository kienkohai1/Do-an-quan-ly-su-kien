using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using quản_lý_sự_kiện.Models.Entities;

namespace quản_lý_sự_kiện.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("DbInitializer");

        if (!await context.Database.CanConnectAsync())
        {
            logger.LogWarning("Không thể kết nối SQL Server. Bỏ qua bước Seed dữ liệu.");
            return;
        }

        // Chỉ seed khi bảng Users chưa có dữ liệu
        if (await context.Users.AnyAsync())
        {
            return;
        }

        var passwordHasher = new PasswordHasher<User>();
        var now = DateTime.UtcNow;

        // 1. Seed 3 tài khoản chuẩn (Admin, Organizer, Attendee)
        var admin = new User
        {
            Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            FullName = "Quản trị viên Hệ thống",
            Email = "admin@eventticketing.vn",
            PhoneNumber = "0901000001",
            Role = UserRoles.Admin,
            IsActive = true,
            CreatedAt = now
        };
        admin.PasswordHash = passwordHasher.HashPassword(admin, "Admin@123");

        var organizer = new User
        {
            Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
            FullName = "Công ty Sự kiện Ánh Dương",
            Email = "organizer@eventticketing.vn",
            PhoneNumber = "0901000002",
            Role = UserRoles.Organizer,
            IsActive = true,
            CreatedAt = now
        };
        organizer.PasswordHash = passwordHasher.HashPassword(organizer, "Organizer@123");

        var attendee = new User
        {
            Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
            FullName = "Nguyễn Minh Anh",
            Email = "attendee@eventticketing.vn",
            PhoneNumber = "0901000003",
            Role = UserRoles.Attendee,
            IsActive = true,
            CreatedAt = now
        };
        attendee.PasswordHash = passwordHasher.HashPassword(attendee, "Attendee@123");

        context.Users.AddRange(admin, organizer, attendee);

        // 2. Seed 5 sự kiện mẫu (Published) kèm các hạng vé
        var event1Id = Guid.Parse("aaaaaaaa-0001-0001-0001-000000000001");
        var event2Id = Guid.Parse("aaaaaaaa-0002-0002-0002-000000000002");
        var event3Id = Guid.Parse("aaaaaaaa-0003-0003-0003-000000000003");
        var event4Id = Guid.Parse("aaaaaaaa-0004-0004-0004-000000000004");
        var event5Id = Guid.Parse("aaaaaaaa-0005-0005-0005-000000000005");

        var events = new List<Event>
        {
            new()
            {
                Id = event1Id,
                OrganizerId = organizer.Id,
                Title = "Đêm nhạc Acoustic Mùa Đông",
                Slug = "dem-nhac-acoustic-mua-dong",
                Category = EventCategories.Music,
                Description = "Đêm nhạc mộc ấm cúng với sự góp mặt của các nghệ sĩ Indie và Acoustic nổi tiếng tại Hà Nội. Không gian gần gũi, âm thanh sống động, phù hợp cho cuối tuần thư giãn.",
                City = "Hà Nội",
                VenueName = "Nhà hát Tuổi Trẻ",
                VenueAddress = "11 Ngô Thì Nhậm, Hai Bà Trưng, Hà Nội",
                BannerUrl = "/images/events/acoustic-winter.jpg",
                StartTime = now.AddDays(3).Date.AddHours(12).AddMinutes(30), // 19:30 UTC+7
                EndTime = now.AddDays(3).Date.AddHours(15),
                Status = EventStatuses.Published,
                CreatedAt = now,
                UpdatedAt = now,
                TicketTypes = new List<TicketType>
                {
                    new()
                    {
                        Name = "Early Bird",
                        Description = "Số lượng có hạn dành cho khán giả đặt sớm, khu vực tầng 2.",
                        Price = 250000m,
                        TotalQuantity = 50,
                        SaleStartTime = now.AddDays(-10),
                        SaleEndTime = now.AddDays(3).Date.AddHours(11)
                    },
                    new()
                    {
                        Name = "Standard",
                        Description = "Ghế tiêu chuẩn khu vực trung tâm tầng 1.",
                        Price = 400000m,
                        TotalQuantity = 120,
                        SaleStartTime = now.AddDays(-10),
                        SaleEndTime = now.AddDays(3).Date.AddHours(11)
                    },
                    new()
                    {
                        Name = "VIP",
                        Description = "Hàng ghế đầu sát sân khấu, tặng kèm đồ uống và chụp ảnh lưu niệm cùng nghệ sĩ.",
                        Price = 800000m,
                        TotalQuantity = 30,
                        SaleStartTime = now.AddDays(-10),
                        SaleEndTime = now.AddDays(3).Date.AddHours(11)
                    }
                }
            },
            new()
            {
                Id = event2Id,
                OrganizerId = organizer.Id,
                Title = "Workshop AI Agent & FastAPI Thực Chiến",
                Slug = "workshop-ai-agent-fastapi-thuc-chien",
                Category = EventCategories.Workshop,
                Description = "Buổi thực hành chuyên sâu xây dựng hệ thống AI Agent tích hợp RAG, Function Calling và Redis Memory bằng Python FastAPI và Gemini API. Học viên mang theo laptop để code trực tiếp.",
                City = "TP.HCM",
                VenueName = "Dreamplex Điện Biên Phủ",
                VenueAddress = "195 Điện Biên Phủ, Bình Thạnh, TP.HCM",
                BannerUrl = "/images/events/ai-workshop.jpg",
                StartTime = now.AddDays(7).Date.AddHours(2), // 09:00 UTC+7
                EndTime = now.AddDays(7).Date.AddHours(9),
                Status = EventStatuses.Published,
                CreatedAt = now,
                UpdatedAt = now,
                TicketTypes = new List<TicketType>
                {
                    new()
                    {
                        Name = "Standard",
                        Description = "Tham dự toàn bộ workshop + tài liệu mã nguồn mẫu.",
                        Price = 350000m,
                        TotalQuantity = 60,
                        SaleStartTime = now.AddDays(-5),
                        SaleEndTime = now.AddDays(6).Date.AddHours(16)
                    },
                    new()
                    {
                        Name = "VIP",
                        Description = "Gồm quyền lợi Standard + ăn trưa networking cùng diễn giả và 1 buổi review kiến trúc.",
                        Price = 650000m,
                        TotalQuantity = 20,
                        SaleStartTime = now.AddDays(-5),
                        SaleEndTime = now.AddDays(6).Date.AddHours(16)
                    }
                }
            },
            new()
            {
                Id = event3Id,
                OrganizerId = organizer.Id,
                Title = "Vietnam Tech Summit 2026",
                Slug = "vietnam-tech-summit-2026",
                Category = EventCategories.Conference,
                Description = "Hội nghị công nghệ quy mô lớn quy tụ hơn 40 diễn giả hàng đầu về AI, Cloud Native, Microservices và An toàn thông tin.",
                City = "TP.HCM",
                VenueName = "GEM Center",
                VenueAddress = "08 Nguyễn Bỉnh Khiêm, Quận 1, TP.HCM",
                BannerUrl = "/images/events/tech-summit.jpg",
                StartTime = now.AddDays(14).Date.AddHours(1).AddMinutes(30),
                EndTime = now.AddDays(14).Date.AddHours(10),
                Status = EventStatuses.Published,
                CreatedAt = now,
                UpdatedAt = now,
                TicketTypes = new List<TicketType>
                {
                    new()
                    {
                        Name = "Early Bird",
                        Description = "Vé ưu đãi đặt sớm cho toàn bộ phiên hội thảo chính.",
                        Price = 500000m,
                        TotalQuantity = 100,
                        SaleStartTime = now.AddDays(-15),
                        SaleEndTime = now.AddDays(13).Date.AddHours(16)
                    },
                    new()
                    {
                        Name = "Standard",
                        Description = "Tham dự tất cả track kỹ thuật và khu vực triển lãm doanh nghiệp.",
                        Price = 900000m,
                        TotalQuantity = 250,
                        SaleStartTime = now.AddDays(-15),
                        SaleEndTime = now.AddDays(13).Date.AddHours(16)
                    },
                    new()
                    {
                        Name = "VIP",
                        Description = "Lối check-in riêng, VIP Lounge, tiệc tối Gala Dinner cùng diễn giả.",
                        Price = 1800000m,
                        TotalQuantity = 40,
                        SaleStartTime = now.AddDays(-15),
                        SaleEndTime = now.AddDays(13).Date.AddHours(16)
                    }
                }
            },
            new()
            {
                Id = event4Id,
                OrganizerId = organizer.Id,
                Title = "Giải chạy Đêm Sông Hàn Đà Nẵng",
                Slug = "giai-chay-dem-song-han-da-nang",
                Category = EventCategories.Sports,
                Description = "Trải nghiệm đường chạy đêm rực rỡ qua các cây cầu biểu tượng của Đà Nẵng. Racekit gồm áo chạy, BIB gắn chip tính giờ và huy chương hoàn thành.",
                City = "Đà Nẵng",
                VenueName = "Công viên Biển Đông",
                VenueAddress = "Đường Võ Nguyên Giáp, Sơn Trà, Đà Nẵng",
                BannerUrl = "/images/events/danang-night-run.jpg",
                StartTime = now.AddDays(20).Date.AddHours(13),
                EndTime = now.AddDays(20).Date.AddHours(18),
                Status = EventStatuses.Published,
                CreatedAt = now,
                UpdatedAt = now,
                TicketTypes = new List<TicketType>
                {
                    new()
                    {
                        Name = "Cự ly 5KM",
                        Description = "Phù hợp người mới bắt đầu và gia đình, bao gồm Racekit tiêu chuẩn.",
                        Price = 200000m,
                        TotalQuantity = 300,
                        SaleStartTime = now.AddDays(-10),
                        SaleEndTime = now.AddDays(18)
                    },
                    new()
                    {
                        Name = "Cự ly 10KM",
                        Description = "Cự ly trung bình kèm chip tính giờ điện tử và áo Finisher.",
                        Price = 350000m,
                        TotalQuantity = 200,
                        SaleStartTime = now.AddDays(-10),
                        SaleEndTime = now.AddDays(18)
                    },
                    new()
                    {
                        Name = "Cự ly 21KM",
                        Description = "Bán marathon chuyên nghiệp với trạm tiếp nước và phục hồi riêng.",
                        Price = 550000m,
                        TotalQuantity = 100,
                        SaleStartTime = now.AddDays(-10),
                        SaleEndTime = now.AddDays(18)
                    }
                }
            },
            new()
            {
                Id = event5Id,
                OrganizerId = organizer.Id,
                Title = "Triển lãm Nghệ thuật Thị giác Ánh Sáng",
                Slug = "trien-lam-nghe-thuat-thi-giac-anh-sang",
                Category = EventCategories.Art,
                Description = "Không gian trình diễn ánh sáng tương tác 3D Mapping và nghệ thuật sắp đặt đương đại kết hợp âm thanh không gian đa chiều.",
                City = "Hà Nội",
                VenueName = "Trung tâm Nghệ thuật Đương đại VCCA",
                VenueAddress = "B1-R3 Royal City, 72A Nguyễn Trãi, Thanh Xuân, Hà Nội",
                BannerUrl = "/images/events/light-art-expo.jpg",
                StartTime = now.AddDays(5).Date.AddHours(3),
                EndTime = now.AddDays(5).Date.AddHours(13),
                Status = EventStatuses.Published,
                CreatedAt = now,
                UpdatedAt = now,
                TicketTypes = new List<TicketType>
                {
                    new()
                    {
                        Name = "Standard",
                        Description = "Vé tham quan tự do tất cả phòng trưng bày ánh sáng.",
                        Price = 150000m,
                        TotalQuantity = 200,
                        SaleStartTime = now.AddDays(-7),
                        SaleEndTime = now.AddDays(5).Date.AddHours(12)
                    },
                    new()
                    {
                        Name = "VIP Art Tour",
                        Description = "Tham quan kèm giám tuyển thuyết minh riêng và sách ảnh kỷ niệm.",
                        Price = 350000m,
                        TotalQuantity = 40,
                        SaleStartTime = now.AddDays(-7),
                        SaleEndTime = now.AddDays(5).Date.AddHours(12)
                    }
                }
            }
        };

        context.Events.AddRange(events);

        // 3. Seed Voucher mẫu (1 toàn sàn + 1 theo sự kiện)
        var vouchers = new List<Voucher>
        {
            new()
            {
                EventId = null,
                Code = "WELCOME10",
                DiscountType = DiscountTypes.Percent,
                DiscountValue = 10m,
                MaxUsage = 100,
                UsedCount = 0,
                ValidFrom = now.AddDays(-1),
                ValidTo = now.AddDays(60),
                IsActive = true
            },
            new()
            {
                EventId = event1Id,
                Code = "ACOUSTIC50K",
                DiscountType = DiscountTypes.FixedAmount,
                DiscountValue = 50000m,
                MaxUsage = 50,
                UsedCount = 0,
                ValidFrom = now.AddDays(-1),
                ValidTo = now.AddDays(10),
                IsActive = true
            }
        };

        context.Vouchers.AddRange(vouchers);

        // 4. Seed 5 FAQ mẫu (nguồn nạp cho RAG)
        var faqs = new List<EventFaq>
        {
            new()
            {
                EventId = null,
                Category = "Refund",
                Question = "Tôi có thể hoàn vé sau khi đã thanh toán không?",
                Answer = "Vé đã mua có thể yêu cầu hoàn trước giờ diễn ra sự kiện tối thiểu 72 giờ với mức phí xử lý 15%. Trong vòng 72 giờ trước sự kiện hoặc khi vé đã check-in, hệ thống không hỗ trợ hoàn vé. Tiền hoàn sẽ về tài khoản trong 5-7 ngày làm việc.",
                UpdatedAt = now
            },
            new()
            {
                EventId = null,
                Category = "CheckIn",
                Question = "Tôi cần mang gì khi đi check-in tại sự kiện?",
                Answer = "Bạn chỉ cần mở vé điện tử trong mục 'Đơn hàng của tôi' trên website hoặc ảnh chụp rõ nét mã QR của vé. Mỗi mã QR chỉ có giá trị check-in 01 lần duy nhất; vui lòng không chia sẻ mã QR công khai.",
                UpdatedAt = now
            },
            new()
            {
                EventId = null,
                Category = "General",
                Question = "Thời gian giữ chỗ khi đặt vé là bao lâu?",
                Answer = "Sau khi nhấn đặt vé, hệ thống sẽ giữ chỗ cho bạn trong vòng 15 phút để hoàn tất thanh toán. Nếu quá 15 phút chưa thanh toán, đơn hàng sẽ tự động hết hạn và vé được nhả lại cho người mua khác.",
                UpdatedAt = now
            },
            new()
            {
                EventId = null,
                Category = "Invoice",
                Question = "Tôi có thể xuất hóa đơn VAT cho đơn hàng mua vé không?",
                Answer = "Có. Bạn vui lòng gửi mã đơn hàng, tên công ty, mã số thuế và email nhận hóa đơn trong vòng 48 giờ sau khi thanh toán thành công qua mục Hỗ trợ khách hàng để bộ phận kế toán xuất hóa đơn điện tử.",
                UpdatedAt = now
            },
            new()
            {
                EventId = event1Id,
                Category = "CheckIn",
                Question = "Đêm nhạc Acoustic Mùa Đông có cho phép trẻ em tham dự và chụp ảnh không?",
                Answer = "Sự kiện khuyến nghị khán giả từ 8 tuổi trở lên. Khán giả được phép chụp ảnh không bật đèn flash và không livestream toàn bộ chương trình để tôn trọng bản quyền nghệ sĩ.",
                UpdatedAt = now
            }
        };

        context.EventFaqs.AddRange(faqs);

        await context.SaveChangesAsync();
        logger.LogInformation("Đã seed dữ liệu mẫu thành công (3 users, 5 events, 2 vouchers, 5 FAQs).");
    }
}
