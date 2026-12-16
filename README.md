# Hệ thống Quản lý Sự kiện và Đặt vé Thông minh (EventTicketing)

**Đồ án Tốt nghiệp — Khoa Công nghệ thông tin, Trường Đại học Đại Nam**

- **Sinh viên thực hiện:** Nguyễn Trung Kiên (MSV: `1771020400`, Lớp: `CNTT 17-02`)
- **Giảng viên hướng dẫn:** ThS. Lê Thái Bảo
- **Tên tiếng Anh:** *An Intelligent Event Management and Ticketing System with AI-Powered Search and Customer Support*

---

## 1. Tổng quan hệ thống

Nền tảng Web quản lý sự kiện và đặt vé trực tuyến xây dựng trên **ASP.NET Core MVC (.NET 9 / C#)**, **SQL Server (Entity Framework Core)** và **Redis**, hướng tới hai trụ cột kỹ thuật chính:

1. **Giữ chỗ hai pha chống bán trùng dưới tải cao:** Khóa phân tán Redis (`SET NX` + giải phóng nguyên tử qua Lua Script) kết hợp cập nhật hạn ngạch nguyên tử trong giao dịch ACID trên SQL Server, tự động thu hồi vé quá hạn qua Background Worker và thanh toán Sandbox lũy đẳng.
2. **Tìm kiếm thông minh & Hỗ trợ khách hàng bằng AI:** Kiến trúc mở rộng microservice hỗ trợ tìm kiếm lai ngữ nghĩa và giải đáp chính sách sự kiện.

---

## 2. Công nghệ nền tảng

- **Backend & Web UI:** ASP.NET Core MVC (.NET 9 / C#), Entity Framework Core 9, Razor Views, Bootstrap 5
- **Cơ sở dữ liệu & Bộ nhớ đệm:** SQL Server, Redis (`StackExchange.Redis`)
- **Tiện ích & Hạ tầng:** QRCoder + HMAC-SHA256, Docker Compose

---

## 3. Cấu trúc thư mục hiện tại

```text
├── Controllers/          # AccountController, HomeController, EventController
├── Data/                 # AppDbContext, EF Core Migrations, DbInitializer & SeedData
├── Models/               # Domain Entities & ViewModels
├── Services/             # RedisLockService, BookingService, PaymentService, QrTicketService
├── Views/                # Razor Views (Account, Home, Event, Shared)
├── Workers/              # ExpiredOrderCleanupWorker
└── docker-compose.yml    # Dịch vụ hạ tầng cục bộ
```

---

## 4. Hướng dẫn chạy cục bộ

1. Khởi chạy Redis:
   ```bash
   docker compose up -d redis
   ```
2. Cấu hình chuỗi kết nối SQL Server trong `appsettings.Development.json`, áp dụng migration và chạy ứng dụng:
   ```bash
   dotnet ef database update
   dotnet run
   ```
