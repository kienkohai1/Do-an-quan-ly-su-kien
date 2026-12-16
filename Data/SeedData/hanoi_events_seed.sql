-- =============================================================================
-- Seed data: 20 upcoming public events in Hanoi (Music, Conference, Workshop, Sports)
-- Schema source: docs/SPEC.md & Data/AppDbContext.cs (EventTicketingAI)
-- All DATETIME2 columns are stored in UTC (Vietnam display = UTC+7)
-- Generated deterministically from Data/SeedData/hanoi_events_seed.json
-- =============================================================================

SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRANSACTION;

DECLARE @OrganizerId UNIQUEIDENTIFIER = '22222222-2222-2222-2222-222222222222';
IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Id = @OrganizerId)
BEGIN
    SELECT TOP 1 @OrganizerId = Id FROM dbo.Users WHERE Role = N'Organizer' ORDER BY CreatedAt;
END
IF @OrganizerId IS NULL
BEGIN
    THROW 50001, N'Khong tim thay tai khoan Organizer trong dbo.Users. Vui long chay DbInitializer truoc khi import.', 1;
END

-- 1. Insert Events (20 rows)
IF NOT EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0001-0000-4000-8000-000000000001' AS UNIQUEIDENTIFIER) OR Slug = N'kosmik-live-concert-2026-hanoi-homecoming')
BEGIN
    INSERT INTO dbo.Events (Id, OrganizerId, Title, Slug, Category, Description, City, VenueName, VenueAddress, BannerUrl, StartTime, EndTime, Status, CreatedAt, UpdatedAt)
    VALUES (
        CAST('bbbb0001-0000-4000-8000-000000000001' AS UNIQUEIDENTIFIER),
        @OrganizerId,
        N'KOSMIK Live Concert 2026 in Hanoi: Homecoming',
        N'kosmik-live-concert-2026-hanoi-homecoming',
        N'Music',
        N'Đại nhạc hội hip-hop, rap và nhạc điện tử quy mô lớn đánh dấu màn trở lại bùng nổ của dàn nghệ sĩ SpaceSpeakers tại Thủ đô Hà Nội. Sân khấu đầu tư hệ thống âm thanh ánh sáng chuẩn quốc tế, mang đến bữa tiệc âm nhạc cuồng nhiệt cùng các bản hit đình đám.',
        N'Hà Nội',
        N'Cung Điền kinh Mỹ Đình',
        N'Trần Hữu Dực, Cầu Diễn, Nam Từ Liêm, Hà Nội',
        N'https://images.unsplash.com/photo-1470229722913-7c0e2dbbafd3?auto=format&fit=crop&w=1200&q=80',
        CAST('2026-12-12T12:00:00' AS DATETIME2),
        CAST('2026-12-12T15:30:00' AS DATETIME2),
        N'Published',
        CAST('2026-12-06T03:00:00' AS DATETIME2),
        CAST('2026-12-06T03:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0002-0000-4000-8000-000000000002' AS UNIQUEIDENTIFIER) OR Slug = N'hbashow-gia-nhu-anh-la-em-le-quyen')
BEGIN
    INSERT INTO dbo.Events (Id, OrganizerId, Title, Slug, Category, Description, City, VenueName, VenueAddress, BannerUrl, StartTime, EndTime, Status, CreatedAt, UpdatedAt)
    VALUES (
        CAST('bbbb0002-0000-4000-8000-000000000002' AS UNIQUEIDENTIFIER),
        @OrganizerId,
        N'HBAShow: Giá Như Anh Là Em – Lệ Quyên (Đêm Giáng Sinh)',
        N'hbashow-gia-nhu-anh-la-em-le-quyen',
        N'Music',
        N'Đêm nhạc đặc biệt nhân dịp lễ Giáng Sinh trong không gian phòng trà sang trọng và ấm cúng tại SOL 8 Live Stage. Khán giả sẽ được thưởng thức những tình khúc bolero, nhạc trữ tình sâu lắng qua giọng hát nội lực của ca sĩ Lệ Quyên cùng ban nhạc sống.',
        N'Hà Nội',
        N'SOL 8 - Live Stage',
        N'Số 8 Nguyễn Công Hoan, Giảng Võ, Ba Đình, Hà Nội',
        N'https://images.unsplash.com/photo-1514525253161-7a46d19cd819?auto=format&fit=crop&w=1200&q=80',
        CAST('2026-12-25T13:00:00' AS DATETIME2),
        CAST('2026-12-25T15:30:00' AS DATETIME2),
        N'Published',
        CAST('2026-12-06T03:00:00' AS DATETIME2),
        CAST('2026-12-06T03:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0003-0000-4000-8000-000000000003' AS UNIQUEIDENTIFIER) OR Slug = N'tam-concert-noi-ta-gap-lai-ha-noi')
BEGIN
    INSERT INTO dbo.Events (Id, OrganizerId, Title, Slug, Category, Description, City, VenueName, VenueAddress, BannerUrl, StartTime, EndTime, Status, CreatedAt, UpdatedAt)
    VALUES (
        CAST('bbbb0003-0000-4000-8000-000000000003' AS UNIQUEIDENTIFIER),
        @OrganizerId,
        N'Tâm Concert: Nơi Ta Gặp Lại',
        N'tam-concert-noi-ta-gap-lai-ha-noi',
        N'Music',
        N'Liveshow âm nhạc giàu cảm xúc do Vi21 Media tổ chức dưới sự dẫn dắt của Tổng Đạo diễn Võ Văn Tâm và Giám đốc Âm nhạc Hoài Sa. Chương trình thiết kế toàn bộ khu vực vé ngồi hướng thẳng về sân khấu, kết nối khán giả qua những bản phối giao hưởng đương đại tinh tế.',
        N'Hà Nội',
        N'Cung Điền kinh Mỹ Đình',
        N'Trần Hữu Dực, Cầu Diễn, Nam Từ Liêm, Hà Nội',
        N'https://images.unsplash.com/photo-1524368535928-5b5e00ddc76b?auto=format&fit=crop&w=1200&q=80',
        CAST('2026-12-27T12:30:00' AS DATETIME2),
        CAST('2026-12-27T15:30:00' AS DATETIME2),
        N'Published',
        CAST('2026-12-06T03:00:00' AS DATETIME2),
        CAST('2026-12-06T03:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0004-0000-4000-8000-000000000004' AS UNIQUEIDENTIFIER) OR Slug = N'the-41st-golden-disc-awards-hanoi-2027')
BEGIN
    INSERT INTO dbo.Events (Id, OrganizerId, Title, Slug, Category, Description, City, VenueName, VenueAddress, BannerUrl, StartTime, EndTime, Status, CreatedAt, UpdatedAt)
    VALUES (
        CAST('bbbb0004-0000-4000-8000-000000000004' AS UNIQUEIDENTIFIER),
        @OrganizerId,
        N'Lễ Trao Giải Golden Disc Lần Thứ 41 (The 41st Golden Disc Awards in Hanoi)',
        N'the-41st-golden-disc-awards-hanoi-2027',
        N'Music',
        N'Sự kiện âm nhạc và lễ trao giải quốc tế danh giá lần đầu tiên tổ chức tại Hà Nội, quy tụ hàng loạt nhóm nhạc thần tượng K-pop và nghệ sĩ nổi tiếng châu Á. Khán giả được trải nghiệm thảm đỏ hoành tráng cùng các tiết mục trình diễn live đẳng cấp tại Trung tâm Triển lãm Việt Nam.',
        N'Hà Nội',
        N'Trung tâm Triển lãm Việt Nam (VEC)',
        N'Đường Cầu Tứ Liên, Đông Anh, Hà Nội',
        N'https://images.unsplash.com/photo-1429962714451-bb934ecdc4ec?auto=format&fit=crop&w=1200&q=80',
        CAST('2027-01-09T11:00:00' AS DATETIME2),
        CAST('2027-01-09T15:30:00' AS DATETIME2),
        N'Published',
        CAST('2026-12-06T03:00:00' AS DATETIME2),
        CAST('2026-12-06T03:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0005-0000-4000-8000-000000000005' AS UNIQUEIDENTIFIER) OR Slug = N'nhung-thanh-pho-mo-mang-year-end-2026-ha-noi')
BEGIN
    INSERT INTO dbo.Events (Id, OrganizerId, Title, Slug, Category, Description, City, VenueName, VenueAddress, BannerUrl, StartTime, EndTime, Status, CreatedAt, UpdatedAt)
    VALUES (
        CAST('bbbb0005-0000-4000-8000-000000000005' AS UNIQUEIDENTIFIER),
        @OrganizerId,
        N'Những Thành Phố Mơ Màng Year End 2026 – Hà Nội',
        N'nhung-thanh-pho-mo-mang-year-end-2026-ha-noi',
        N'Music',
        N'Lễ hội âm nhạc Indie và Pop-Rock ngoài trời được mong đợi nhất dịp chuyển giao năm mới của giới trẻ Thủ đô. Sự kiện quy tụ hơn 15 ban nhạc, ca sĩ Indie hàng đầu Việt Nam cùng không gian trải nghiệm ẩm thực, check-in nghệ thuật kéo dài suốt 7 giờ đồng hồ.',
        N'Hà Nội',
        N'Sân Bắc - Trung tâm Triển lãm Việt Nam (VEC)',
        N'Đường Cầu Tứ Liên, Đông Anh, Hà Nội',
        N'https://images.unsplash.com/photo-1540039155733-5bb30b53aa14?auto=format&fit=crop&w=1200&q=80',
        CAST('2027-01-17T08:30:00' AS DATETIME2),
        CAST('2027-01-17T15:30:00' AS DATETIME2),
        N'Published',
        CAST('2026-12-06T03:00:00' AS DATETIME2),
        CAST('2026-12-06T03:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0006-0000-4000-8000-000000000006' AS UNIQUEIDENTIFIER) OR Slug = N'connect-it-hanoi-when-ai-does-more-2026')
BEGIN
    INSERT INTO dbo.Events (Id, OrganizerId, Title, Slug, Category, Description, City, VenueName, VenueAddress, BannerUrl, StartTime, EndTime, Status, CreatedAt, UpdatedAt)
    VALUES (
        CAST('bbbb0006-0000-4000-8000-000000000006' AS UNIQUEIDENTIFIER),
        @OrganizerId,
        N'Connect.IT Hanoi: When AI Does More, What Will You Do Next?',
        N'connect-it-hanoi-when-ai-does-more-2026',
        N'Conference',
        N'Sự kiện công nghệ cộng đồng do Connect.IT (powered by Endava) tổ chức trên nền tảng Meetup tại Hà Nội. Các diễn giả và kỹ sư phần mềm giàu kinh nghiệm sẽ chia sẻ góc nhìn thực tế về cách AI Agent và công cụ tự động hóa thay đổi quy trình phát triển phần mềm cũng như định hướng sự nghiệp kỹ sư.',
        N'Hà Nội',
        N'Tòa nhà Leadvisors Tower',
        N'643 Phạm Văn Đồng, Bắc Từ Liêm, Hà Nội',
        N'https://images.unsplash.com/photo-1542744173-8e7e53415bb0?auto=format&fit=crop&w=1200&q=80',
        CAST('2026-12-16T10:45:00' AS DATETIME2),
        CAST('2026-12-16T13:30:00' AS DATETIME2),
        N'Published',
        CAST('2026-12-06T03:00:00' AS DATETIME2),
        CAST('2026-12-06T03:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0007-0000-4000-8000-000000000007' AS UNIQUEIDENTIFIER) OR Slug = N'ieee-rivf-2026-computing-communication-hanoi')
BEGIN
    INSERT INTO dbo.Events (Id, OrganizerId, Title, Slug, Category, Description, City, VenueName, VenueAddress, BannerUrl, StartTime, EndTime, Status, CreatedAt, UpdatedAt)
    VALUES (
        CAST('bbbb0007-0000-4000-8000-000000000007' AS UNIQUEIDENTIFIER),
        @OrganizerId,
        N'Hội Nghị Quốc Tế IEEE-RIVF 2026: Computing & Communication Technologies',
        N'ieee-rivf-2026-computing-communication-hanoi',
        N'Conference',
        N'Hội nghị khoa học quốc tế uy tín lần thứ 20 về Công nghệ Tính toán và Truyền thông do Trường Đại học VinUni phối hợp cùng IEEE Vietnam Section đăng cai tại Hà Nội. Chương trình gồm các phiên tham luận chuyên sâu về Trí tuệ nhân tạo, Học máy, Thị giác máy tính và Mạng viễn thông thế hệ mới.',
        N'Hà Nội',
        N'Trường Đại học VinUni (VinUniversity)',
        N'Khu đô thị Vinhomes Ocean Park, Gia Lâm, Hà Nội',
        N'https://images.unsplash.com/photo-1573497161249-42447f9f6706?auto=format&fit=crop&w=1200&q=80',
        CAST('2026-12-18T01:30:00' AS DATETIME2),
        CAST('2026-12-18T10:30:00' AS DATETIME2),
        N'Published',
        CAST('2026-12-06T03:00:00' AS DATETIME2),
        CAST('2026-12-06T03:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0008-0000-4000-8000-000000000008' AS UNIQUEIDENTIFIER) OR Slug = N'security-x-ai-meetup-on-cloud-hanoi-2026')
BEGIN
    INSERT INTO dbo.Events (Id, OrganizerId, Title, Slug, Category, Description, City, VenueName, VenueAddress, BannerUrl, StartTime, EndTime, Status, CreatedAt, UpdatedAt)
    VALUES (
        CAST('bbbb0008-0000-4000-8000-000000000008' AS UNIQUEIDENTIFIER),
        @OrganizerId,
        N'Security x AI Meetup on Cloud – Hanoi Edition',
        N'security-x-ai-meetup-on-cloud-hanoi-2026',
        N'Conference',
        N'Diễn đàn thảo luận chuyên đề giữa các chuyên gia An toàn thông tin, DevSecOps và Kỹ sư AI tại Hà Nội. Sự kiện tập trung phân tích bảo mật hạ tầng đám mây cho hệ thống LLM/RAG doanh nghiệp, phòng chống Prompt Injection và giới thiệu lộ trình cuộc thi Security x AI Hackathon 2027.',
        N'Hà Nội',
        N'Toong Tràng Thi',
        N'Số 8 Tràng Thi, Hoàn Kiếm, Hà Nội',
        N'https://images.unsplash.com/photo-1504705929752-a6065ff2cd48?auto=format&fit=crop&w=1200&q=80',
        CAST('2026-12-26T07:00:00' AS DATETIME2),
        CAST('2026-12-26T10:30:00' AS DATETIME2),
        N'Published',
        CAST('2026-12-06T03:00:00' AS DATETIME2),
        CAST('2026-12-06T03:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0009-0000-4000-8000-000000000009' AS UNIQUEIDENTIFIER) OR Slug = N'icamsmt-semas-2026-tech-conference-hanoi')
BEGIN
    INSERT INTO dbo.Events (Id, OrganizerId, Title, Slug, Category, Description, City, VenueName, VenueAddress, BannerUrl, StartTime, EndTime, Status, CreatedAt, UpdatedAt)
    VALUES (
        CAST('bbbb0009-0000-4000-8000-000000000009' AS UNIQUEIDENTIFIER),
        @OrganizerId,
        N'ICAMSMT-26 & SEMAS-26: Hội Thảo Khoa Học Kỹ Thuật & Công Nghệ Quốc Tế',
        N'icamsmt-semas-2026-tech-conference-hanoi',
        N'Conference',
        N'Hội thảo quốc tế liên ngành về Khoa học ứng dụng, Công nghệ sản xuất thông minh và Quản trị kỹ thuật (ICAMSMT-26 & SEMAS-26) mở bán vé tham dự qua Eventbrite tại Hà Nội. Quy tụ nhà nghiên cứu, giảng viên và chuyên gia công nghệ trình bày các công trình mới và kết nối hợp tác R&D.',
        N'Hà Nội',
        N'La Casa Hanoi Hotel',
        N'17 Phạm Đình Hổ, Hai Bà Trưng, Hà Nội',
        N'https://images.unsplash.com/photo-1519389950473-47ba0277781c?auto=format&fit=crop&w=1200&q=80',
        CAST('2026-12-27T01:30:00' AS DATETIME2),
        CAST('2026-12-27T10:00:00' AS DATETIME2),
        N'Published',
        CAST('2026-12-06T03:00:00' AS DATETIME2),
        CAST('2026-12-06T03:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0010-0000-4000-8000-000000000010' AS UNIQUEIDENTIFIER) OR Slug = N'hanoi-tech-mixer-generative-ai-forum-2027')
BEGIN
    INSERT INTO dbo.Events (Id, OrganizerId, Title, Slug, Category, Description, City, VenueName, VenueAddress, BannerUrl, StartTime, EndTime, Status, CreatedAt, UpdatedAt)
    VALUES (
        CAST('bbbb0010-0000-4000-8000-000000000010' AS UNIQUEIDENTIFIER),
        @OrganizerId,
        N'Hanoi Tech Mixer & Generative AI Builders Forum 2027',
        N'hanoi-tech-mixer-generative-ai-forum-2027',
        N'Conference',
        N'Buổi gặp mặt giao lưu chuyên sâu dành cho lập trình viên, Data Scientist, Product Manager và nhà sáng lập startup công nghệ tại Hà Nội. Chương trình kết hợp tọa đàm xu hướng Generative AI 2027, trình diễn sản phẩm thực tế và tiệc nhẹ networking buổi tối tại không gian sáng tạo Complex 01.',
        N'Hà Nội',
        N'Complex 01 Tây Sơn',
        N'Số 29 Ngách 31 Ngõ 167 Tây Sơn, Đống Đa, Hà Nội',
        N'https://images.unsplash.com/photo-1753715613434-9c7cb58876b9?auto=format&fit=crop&w=1200&q=80',
        CAST('2027-01-15T11:30:00' AS DATETIME2),
        CAST('2027-01-15T14:30:00' AS DATETIME2),
        N'Published',
        CAST('2026-12-06T03:00:00' AS DATETIME2),
        CAST('2026-12-06T03:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0011-0000-4000-8000-000000000011' AS UNIQUEIDENTIFIER) OR Slug = N'workshop-lam-gom-thu-cong-viet-clay-ha-noi')
BEGIN
    INSERT INTO dbo.Events (Id, OrganizerId, Title, Slug, Category, Description, City, VenueName, VenueAddress, BannerUrl, StartTime, EndTime, Status, CreatedAt, UpdatedAt)
    VALUES (
        CAST('bbbb0011-0000-4000-8000-000000000011' AS UNIQUEIDENTIFIER),
        @OrganizerId,
        N'Workshop Làm Gốm Thủ Công Bàn Xoay Cuối Tuần – Viet Clay',
        N'workshop-lam-gom-thu-cong-viet-clay-ha-noi',
        N'Workshop',
        N'Trải nghiệm nghệ thuật nặn gốm thủ công và tạo hình trên bàn xoay tại xưởng Viet Clay ấm cúng bên bờ sông Hồng. Học viên được nghệ nhân hướng dẫn từng bước tạo ra 01 sản phẩm cốc, bát hoặc lọ hoa độc bản, bao gồm công đoạn tráng men và nung hoàn thiện.',
        N'Hà Nội',
        N'Viet Clay Studio',
        N'Số 10B Ngõ 695 Bạch Đằng, Chương Dương, Hoàn Kiếm, Hà Nội',
        N'https://images.unsplash.com/photo-1556970256-05e8a6edd190?auto=format&fit=crop&w=1200&q=80',
        CAST('2026-12-19T07:00:00' AS DATETIME2),
        CAST('2026-12-19T10:00:00' AS DATETIME2),
        N'Published',
        CAST('2026-12-06T03:00:00' AS DATETIME2),
        CAST('2026-12-06T03:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0012-0000-4000-8000-000000000012' AS UNIQUEIDENTIFIER) OR Slug = N'workshop-pha-che-nen-thom-mua-dong-lamor')
BEGIN
    INSERT INTO dbo.Events (Id, OrganizerId, Title, Slug, Category, Description, City, VenueName, VenueAddress, BannerUrl, StartTime, EndTime, Status, CreatedAt, UpdatedAt)
    VALUES (
        CAST('bbbb0012-0000-4000-8000-000000000012' AS UNIQUEIDENTIFIER),
        @OrganizerId,
        N'Workshop Pha Chế Nến Thơm Mùa Đông – Lamor Studio',
        N'workshop-pha-che-nen-thom-mua-dong-lamor',
        N'Workshop',
        N'Khám phá thế giới mùi hương tinh tế và tự tay pha chế hũ nến thơm sáp đậu nành thiên nhiên dành riêng cho mùa đông Hà Nội tại Lamor Studio. Bạn sẽ được học cách phối tầng hương gỗ, cam quế, chọn bấc cotton và trang trí hoa khô mang thành phẩm về ngay sau buổi học.',
        N'Hà Nội',
        N'Lamor Studio',
        N'148 Hào Nam, Ô Chợ Dừa, Đống Đa, Hà Nội',
        N'https://images.unsplash.com/photo-1597262975002-c5c3b14bbd62?auto=format&fit=crop&w=1200&q=80',
        CAST('2026-12-20T07:30:00' AS DATETIME2),
        CAST('2026-12-20T10:00:00' AS DATETIME2),
        N'Published',
        CAST('2026-12-06T03:00:00' AS DATETIME2),
        CAST('2026-12-06T03:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0013-0000-4000-8000-000000000013' AS UNIQUEIDENTIFIER) OR Slug = N'workshop-ve-tranh-canvas-pho-dong-ha-noi')
BEGIN
    INSERT INTO dbo.Events (Id, OrganizerId, Title, Slug, Category, Description, City, VenueName, VenueAddress, BannerUrl, StartTime, EndTime, Status, CreatedAt, UpdatedAt)
    VALUES (
        CAST('bbbb0013-0000-4000-8000-000000000013' AS UNIQUEIDENTIFIER),
        @OrganizerId,
        N'Workshop Vẽ Tranh Canvas Thư Giãn "Phố Đông Hà Nội" – Tipsy Art',
        N'workshop-ve-tranh-canvas-pho-dong-ha-noi',
        N'Workshop',
        N'Buổi vẽ tranh acrylic trên toan dành cho người chưa từng cầm cọ, kết hợp âm nhạc nhẹ nhàng và đồ uống thư giãn giữa lòng phố cổ. Dưới sự hướng dẫn trực tiếp của họa sĩ Tipsy Art, bạn sẽ tự tin hoàn thành bức họa mùa đông Hà Nội để trang trí nhà hoặc làm quà tặng.',
        N'Hà Nội',
        N'Tipsy Art Hà Nội',
        N'Tầng 3, 25 Bà Triệu, Hoàn Kiếm, Hà Nội',
        N'https://images.unsplash.com/photo-1620207418302-439b387441b0?auto=format&fit=crop&w=1200&q=80',
        CAST('2026-12-26T11:30:00' AS DATETIME2),
        CAST('2026-12-26T14:30:00' AS DATETIME2),
        N'Published',
        CAST('2026-12-06T03:00:00' AS DATETIME2),
        CAST('2026-12-06T03:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0014-0000-4000-8000-000000000014' AS UNIQUEIDENTIFIER) OR Slug = N'workshop-specialty-coffee-latte-art-ha-noi')
BEGIN
    INSERT INTO dbo.Events (Id, OrganizerId, Title, Slug, Category, Description, City, VenueName, VenueAddress, BannerUrl, StartTime, EndTime, Status, CreatedAt, UpdatedAt)
    VALUES (
        CAST('bbbb0014-0000-4000-8000-000000000014' AS UNIQUEIDENTIFIER),
        @OrganizerId,
        N'Workshop Specialty Coffee & Latte Art Cơ Bản Cho Người Mới',
        N'workshop-specialty-coffee-latte-art-ha-noi',
        N'Workshop',
        N'Khóa thực hành pha chế cà phê đặc sản (Specialty Coffee) và kỹ thuật đánh sữa rót hình Latte Art căn bản cùng các barista đạt chuẩn SCA tại Hà Nội. Học viên được thực hành trực tiếp trên máy pha chuyên nghiệp và nếm thử nhiều dòng hạt rang từ Cầu Đất đến Ethiopia.',
        N'Hà Nội',
        N'Hanoi Coffee Lab',
        N'42 Phan Bội Châu, Cửa Nam, Hoàn Kiếm, Hà Nội',
        N'https://images.unsplash.com/photo-1495474472287-4d71bcdd2085?auto=format&fit=crop&w=1200&q=80',
        CAST('2027-01-10T02:00:00' AS DATETIME2),
        CAST('2027-01-10T05:00:00' AS DATETIME2),
        N'Published',
        CAST('2026-12-06T03:00:00' AS DATETIME2),
        CAST('2026-12-06T03:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0015-0000-4000-8000-000000000015' AS UNIQUEIDENTIFIER) OR Slug = N'workshop-xay-dung-ai-agent-rag-ai-tinkerers-hanoi')
BEGIN
    INSERT INTO dbo.Events (Id, OrganizerId, Title, Slug, Category, Description, City, VenueName, VenueAddress, BannerUrl, StartTime, EndTime, Status, CreatedAt, UpdatedAt)
    VALUES (
        CAST('bbbb0015-0000-4000-8000-000000000015' AS UNIQUEIDENTIFIER),
        @OrganizerId,
        N'Hands-on Workshop: Xây Dựng AI Agent & RAG Thực Chiến (AI Tinkerers Hanoi)',
        N'workshop-xay-dung-ai-agent-rag-ai-tinkerers-hanoi',
        N'Workshop',
        N'Workshop kỹ thuật thực hành chuyên sâu trong ngày do cộng đồng AI Tinkerers Hanoi tổ chức dành cho kỹ sư phần mềm. Học viên mang laptop cá nhân để lập trình trực tiếp hệ thống AI Agent sử dụng FastAPI, ChromaDB Hybrid Search, Function Calling và Redis Memory.',
        N'Hà Nội',
        N'UPGen Coworking Space Lương Yên',
        N'Tầng 8, Số 1 Lương Yên, Hai Bà Trưng, Hà Nội',
        N'https://images.unsplash.com/photo-1517331156700-3c241d2b4d83?auto=format&fit=crop&w=1200&q=80',
        CAST('2027-01-23T02:00:00' AS DATETIME2),
        CAST('2027-01-23T09:30:00' AS DATETIME2),
        N'Published',
        CAST('2026-12-06T03:00:00' AS DATETIME2),
        CAST('2026-12-06T03:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0016-0000-4000-8000-000000000016' AS UNIQUEIDENTIFIER) OR Slug = N'giai-pickleball-cong-dong-ha-noi-mo-rong-2026')
BEGIN
    INSERT INTO dbo.Events (Id, OrganizerId, Title, Slug, Category, Description, City, VenueName, VenueAddress, BannerUrl, StartTime, EndTime, Status, CreatedAt, UpdatedAt)
    VALUES (
        CAST('bbbb0016-0000-4000-8000-000000000016' AS UNIQUEIDENTIFIER),
        @OrganizerId,
        N'Giải Pickleball Học Đường & Cộng Đồng Hà Nội Mở Rộng 2026',
        N'giai-pickleball-cong-dong-ha-noi-mo-rong-2026',
        N'Sports',
        N'Giải đấu Pickleball quy mô lớn tại cụm sân chuẩn quốc tế Happyland Long Biên, quy tụ hàng trăm vận động viên phong trào và học sinh sinh viên Thủ đô. Các nội dung thi đấu gồm đơn nam, đơn nữ, đôi nam nữ chia bảng chuyên nghiệp với hệ thống trọng tài và giải thưởng hấp dẫn.',
        N'Hà Nội',
        N'Cụm sân Happyland Pickleball',
        N'139 Đàm Quang Trung, Long Biên, Hà Nội',
        N'https://images.unsplash.com/photo-1595435934249-5df7ed86e1c0?auto=format&fit=crop&w=1200&q=80',
        CAST('2026-12-26T00:30:00' AS DATETIME2),
        CAST('2026-12-26T10:30:00' AS DATETIME2),
        N'Published',
        CAST('2026-12-06T03:00:00' AS DATETIME2),
        CAST('2026-12-06T03:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0017-0000-4000-8000-000000000017' AS UNIQUEIDENTIFIER) OR Slug = N'vietnam-international-half-marathon-2027-ha-noi')
BEGIN
    INSERT INTO dbo.Events (Id, OrganizerId, Title, Slug, Category, Description, City, VenueName, VenueAddress, BannerUrl, StartTime, EndTime, Status, CreatedAt, UpdatedAt)
    VALUES (
        CAST('bbbb0017-0000-4000-8000-000000000017' AS UNIQUEIDENTIFIER),
        @OrganizerId,
        N'Giải Bán Marathon Quốc Tế Việt Nam 2027 (VIHM Powered by Herbalife)',
        N'vietnam-international-half-marathon-2027-ha-noi',
        N'Sports',
        N'Giải chạy thường niên chào đón năm mới sáng 01/01/2027 tại khu vực Hồ Thiền Quang và các tuyến phố trung tâm Hà Nội, được Liên đoàn Điền kinh Việt Nam cấp phép. Cung đường bằng phẳng đạt chuẩn quốc tế với các cự ly 5km, 10km và 21km, kèm Racekit áo đấu và huy chương Finisher.',
        N'Hà Nội',
        N'Khu vực Hồ Thiền Quang',
        N'Đường Trần Nhân Tông, Hai Bà Trưng, Hà Nội',
        N'https://images.unsplash.com/photo-1461897104016-0b3b00cc81ee?auto=format&fit=crop&w=1200&q=80',
        CAST('2026-12-31T22:00:00' AS DATETIME2),
        CAST('2027-01-01T03:30:00' AS DATETIME2),
        N'Published',
        CAST('2026-12-06T03:00:00' AS DATETIME2),
        CAST('2026-12-06T03:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0018-0000-4000-8000-000000000018' AS UNIQUEIDENTIFIER) OR Slug = N'giai-pickleball-hanoi-masters-open-cup-2027')
BEGIN
    INSERT INTO dbo.Events (Id, OrganizerId, Title, Slug, Category, Description, City, VenueName, VenueAddress, BannerUrl, StartTime, EndTime, Status, CreatedAt, UpdatedAt)
    VALUES (
        CAST('bbbb0018-0000-4000-8000-000000000018' AS UNIQUEIDENTIFIER),
        @OrganizerId,
        N'Giải Pickleball Hanoi Masters Open Cup 2027 – Tranh Cúp DNSE',
        N'giai-pickleball-hanoi-masters-open-cup-2027',
        N'Sports',
        N'Giải đấu Pickleball mở rộng đầu năm mới 2027 trên nền tảng SportConnect dành cho các tay vợt phong trào và nâng cao tại Hà Nội. Thi đấu theo các trình điểm đôi nam và đôi hỗn hợp (dưới 5.8 đến dưới 7.6), mang đến bầu không khí tranh tài sôi động đầu xuân.',
        N'Hà Nội',
        N'Sân Happyland Pickleball',
        N'139 Đàm Quang Trung, Long Biên, Hà Nội',
        N'https://images.unsplash.com/photo-1595537725181-0f127e2feeb2?auto=format&fit=crop&w=1200&q=80',
        CAST('2027-01-02T01:00:00' AS DATETIME2),
        CAST('2027-01-02T11:00:00' AS DATETIME2),
        N'Published',
        CAST('2026-12-06T03:00:00' AS DATETIME2),
        CAST('2026-12-06T03:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0019-0000-4000-8000-000000000019' AS UNIQUEIDENTIFIER) OR Slug = N'hanoi-morning-yoga-wellness-festival-2027')
BEGIN
    INSERT INTO dbo.Events (Id, OrganizerId, Title, Slug, Category, Description, City, VenueName, VenueAddress, BannerUrl, StartTime, EndTime, Status, CreatedAt, UpdatedAt)
    VALUES (
        CAST('bbbb0019-0000-4000-8000-000000000019' AS UNIQUEIDENTIFIER),
        @OrganizerId,
        N'Hanoi Morning Yoga & Wellness Festival 2027',
        N'hanoi-morning-yoga-wellness-festival-2027',
        N'Sports',
        N'Ngày hội rèn luyện sức khỏe, đồng diễn Yoga ngoài trời và thiền âm thanh buổi sáng tại Công viên Thống Nhất. Chương trình gồm các buổi tập Vinyasa Flow, cân bằng cột sống cho dân văn phòng cùng khu vực tư vấn dinh dưỡng thể thao và quà tặng thảm tập kỷ niệm.',
        N'Hà Nội',
        N'Công viên Thống Nhất',
        N'354A Lê Duẩn, Đống Đa, Hà Nội',
        N'https://images.unsplash.com/photo-1544367567-0f2fcb009e0b?auto=format&fit=crop&w=1200&q=80',
        CAST('2027-01-16T23:30:00' AS DATETIME2),
        CAST('2027-01-17T03:30:00' AS DATETIME2),
        N'Published',
        CAST('2026-12-06T03:00:00' AS DATETIME2),
        CAST('2026-12-06T03:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0020-0000-4000-8000-000000000020' AS UNIQUEIDENTIFIER) OR Slug = N'tay-ho-half-marathon-2027-ha-noi')
BEGIN
    INSERT INTO dbo.Events (Id, OrganizerId, Title, Slug, Category, Description, City, VenueName, VenueAddress, BannerUrl, StartTime, EndTime, Status, CreatedAt, UpdatedAt)
    VALUES (
        CAST('bbbb0020-0000-4000-8000-000000000020' AS UNIQUEIDENTIFIER),
        @OrganizerId,
        N'Tây Hồ Half Marathon 2027 – Chinh Phục Hồ Tây',
        N'tay-ho-half-marathon-2027-ha-noi',
        N'Sports',
        N'Giải chạy biểu tượng mùa xuân tại quận Tây Hồ với cung đường ven hồ thơ mộng đi qua Chùa Trấn Quốc, Phủ Tây Hồ và Đền Quán Thánh. Sự kiện mang đến các cự ly 5km, 15km và 21.1km được tính giờ điện tử chính xác cùng bộ Racekit cao cấp và huy chương di sản.',
        N'Hà Nội',
        N'Không gian Văn hóa Sáng tạo Tây Hồ',
        N'Phố đi bộ Trịnh Công Sơn, Nhật Tân, Tây Hồ, Hà Nội',
        N'https://images.unsplash.com/photo-1727094141271-9bea5bc8c757?auto=format&fit=crop&w=1200&q=80',
        CAST('2027-04-10T22:00:00' AS DATETIME2),
        CAST('2027-04-11T03:30:00' AS DATETIME2),
        N'Published',
        CAST('2026-12-06T03:00:00' AS DATETIME2),
        CAST('2026-12-06T03:00:00' AS DATETIME2)
    );
END

-- 2. Insert TicketTypes (44 rows)
IF NOT EXISTS (SELECT 1 FROM dbo.TicketTypes WHERE Id = CAST('cccc0001-0001-4000-8000-000000000001' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0001-0000-4000-8000-000000000001' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.TicketTypes (Id, EventId, Name, Description, Price, TotalQuantity, SoldQuantity, ReservedQuantity, SaleStartTime, SaleEndTime)
    VALUES (
        CAST('cccc0001-0001-4000-8000-000000000001' AS UNIQUEIDENTIFIER),
        CAST('bbbb0001-0000-4000-8000-000000000001' AS UNIQUEIDENTIFIER),
        N'Early Bird',
        N'Vé đứng khu vực GA ưu đãi đặt sớm, tặng kèm vòng tay phát sáng chính thức.',
        650000.00,
        150,
        0,
        0,
        CAST('2026-12-01T00:00:00' AS DATETIME2),
        CAST('2026-12-12T10:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.TicketTypes WHERE Id = CAST('cccc0001-0002-4000-8000-000000000002' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0001-0000-4000-8000-000000000001' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.TicketTypes (Id, EventId, Name, Description, Price, TotalQuantity, SoldQuantity, ReservedQuantity, SaleStartTime, SaleEndTime)
    VALUES (
        CAST('cccc0001-0002-4000-8000-000000000002' AS UNIQUEIDENTIFIER),
        CAST('bbbb0001-0000-4000-8000-000000000001' AS UNIQUEIDENTIFIER),
        N'Standard',
        N'Vé khu vực đứng/ngồi tiêu chuẩn, tầm nhìn trực diện sân khấu chính.',
        1200000.00,
        400,
        0,
        0,
        CAST('2026-12-01T00:00:00' AS DATETIME2),
        CAST('2026-12-12T10:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.TicketTypes WHERE Id = CAST('cccc0001-0003-4000-8000-000000000003' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0001-0000-4000-8000-000000000001' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.TicketTypes (Id, EventId, Name, Description, Price, TotalQuantity, SoldQuantity, ReservedQuantity, SaleStartTime, SaleEndTime)
    VALUES (
        CAST('cccc0001-0003-4000-8000-000000000003' AS UNIQUEIDENTIFIER),
        CAST('bbbb0001-0000-4000-8000-000000000001' AS UNIQUEIDENTIFIER),
        N'VIP',
        N'Khu vực Fanzone sát sân khấu, lối check-in riêng, bộ quà tặng merchandise và 01 đồ uống.',
        2500000.00,
        100,
        0,
        0,
        CAST('2026-12-01T00:00:00' AS DATETIME2),
        CAST('2026-12-12T10:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.TicketTypes WHERE Id = CAST('cccc0002-0001-4000-8000-000000000004' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0002-0000-4000-8000-000000000002' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.TicketTypes (Id, EventId, Name, Description, Price, TotalQuantity, SoldQuantity, ReservedQuantity, SaleStartTime, SaleEndTime)
    VALUES (
        CAST('cccc0002-0001-4000-8000-000000000004' AS UNIQUEIDENTIFIER),
        CAST('bbbb0002-0000-4000-8000-000000000002' AS UNIQUEIDENTIFIER),
        N'Standard',
        N'Ghế ngồi tiêu chuẩn tầng 1 tại phòng trà SOL 8, kèm 01 phần nước chào mừng.',
        900000.00,
        180,
        0,
        0,
        CAST('2026-12-01T00:00:00' AS DATETIME2),
        CAST('2026-12-25T11:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.TicketTypes WHERE Id = CAST('cccc0002-0002-4000-8000-000000000005' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0002-0000-4000-8000-000000000002' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.TicketTypes (Id, EventId, Name, Description, Price, TotalQuantity, SoldQuantity, ReservedQuantity, SaleStartTime, SaleEndTime)
    VALUES (
        CAST('cccc0002-0002-4000-8000-000000000005' AS UNIQUEIDENTIFIER),
        CAST('bbbb0002-0000-4000-8000-000000000002' AS UNIQUEIDENTIFIER),
        N'VIP',
        N'Bàn VIP trung tâm sát sân khấu, tặng kèm set bánh ngọt Giáng Sinh và đồ uống cao cấp.',
        1900000.00,
        60,
        0,
        0,
        CAST('2026-12-01T00:00:00' AS DATETIME2),
        CAST('2026-12-25T11:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.TicketTypes WHERE Id = CAST('cccc0003-0001-4000-8000-000000000006' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0003-0000-4000-8000-000000000003' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.TicketTypes (Id, EventId, Name, Description, Price, TotalQuantity, SoldQuantity, ReservedQuantity, SaleStartTime, SaleEndTime)
    VALUES (
        CAST('cccc0003-0001-4000-8000-000000000006' AS UNIQUEIDENTIFIER),
        CAST('bbbb0003-0000-4000-8000-000000000003' AS UNIQUEIDENTIFIER),
        N'Standard',
        N'Vé ngồi khán đài tiêu chuẩn có số ghế định danh, âm thanh rõ nét.',
        1000000.00,
        350,
        0,
        0,
        CAST('2026-12-01T00:00:00' AS DATETIME2),
        CAST('2026-12-27T10:30:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.TicketTypes WHERE Id = CAST('cccc0003-0002-4000-8000-000000000007' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0003-0000-4000-8000-000000000003' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.TicketTypes (Id, EventId, Name, Description, Price, TotalQuantity, SoldQuantity, ReservedQuantity, SaleStartTime, SaleEndTime)
    VALUES (
        CAST('cccc0003-0002-4000-8000-000000000007' AS UNIQUEIDENTIFIER),
        CAST('bbbb0003-0000-4000-8000-000000000003' AS UNIQUEIDENTIFIER),
        N'VIP',
        N'Ghế VIP khu vực trung tâm sát sân khấu, quà lưu niệm chương trình và lối vào ưu tiên.',
        2200000.00,
        100,
        0,
        0,
        CAST('2026-12-01T00:00:00' AS DATETIME2),
        CAST('2026-12-27T10:30:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.TicketTypes WHERE Id = CAST('cccc0004-0001-4000-8000-000000000008' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0004-0000-4000-8000-000000000004' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.TicketTypes (Id, EventId, Name, Description, Price, TotalQuantity, SoldQuantity, ReservedQuantity, SaleStartTime, SaleEndTime)
    VALUES (
        CAST('cccc0004-0001-4000-8000-000000000008' AS UNIQUEIDENTIFIER),
        CAST('bbbb0004-0000-4000-8000-000000000004' AS UNIQUEIDENTIFIER),
        N'Standard',
        N'Vé ngồi khu vực khán đài tiêu chuẩn theo dõi toàn bộ lễ trao giải và sân khấu trình diễn.',
        1800000.00,
        500,
        0,
        0,
        CAST('2026-12-01T00:00:00' AS DATETIME2),
        CAST('2027-01-09T09:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.TicketTypes WHERE Id = CAST('cccc0004-0002-4000-8000-000000000009' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0004-0000-4000-8000-000000000004' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.TicketTypes (Id, EventId, Name, Description, Price, TotalQuantity, SoldQuantity, ReservedQuantity, SaleStartTime, SaleEndTime)
    VALUES (
        CAST('cccc0004-0002-4000-8000-000000000009' AS UNIQUEIDENTIFIER),
        CAST('bbbb0004-0000-4000-8000-000000000004' AS UNIQUEIDENTIFIER),
        N'VIP',
        N'Ghế VIP hàng đầu khu vực trung tâm, kèm quyền tham dự khu vực thảm đỏ và bộ lightstick kỷ niệm.',
        3500000.00,
        150,
        0,
        0,
        CAST('2026-12-01T00:00:00' AS DATETIME2),
        CAST('2027-01-09T09:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.TicketTypes WHERE Id = CAST('cccc0005-0001-4000-8000-000000000010' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0005-0000-4000-8000-000000000005' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.TicketTypes (Id, EventId, Name, Description, Price, TotalQuantity, SoldQuantity, ReservedQuantity, SaleStartTime, SaleEndTime)
    VALUES (
        CAST('cccc0005-0001-4000-8000-000000000010' AS UNIQUEIDENTIFIER),
        CAST('bbbb0005-0000-4000-8000-000000000005' AS UNIQUEIDENTIFIER),
        N'Early Bird',
        N'Vé đứng khu vực lễ hội chung mở bán sớm với số lượng giới hạn.',
        499000.00,
        200,
        0,
        0,
        CAST('2026-12-01T00:00:00' AS DATETIME2),
        CAST('2027-01-17T06:30:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.TicketTypes WHERE Id = CAST('cccc0005-0002-4000-8000-000000000011' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0005-0000-4000-8000-000000000005' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.TicketTypes (Id, EventId, Name, Description, Price, TotalQuantity, SoldQuantity, ReservedQuantity, SaleStartTime, SaleEndTime)
    VALUES (
        CAST('cccc0005-0002-4000-8000-000000000011' AS UNIQUEIDENTIFIER),
        CAST('bbbb0005-0000-4000-8000-000000000005' AS UNIQUEIDENTIFIER),
        N'Standard',
        N'Vé tham dự toàn bộ 7 tiếng đại nhạc hội và khu trải nghiệm nghệ thuật ngoài trời.',
        699000.00,
        500,
        0,
        0,
        CAST('2026-12-01T00:00:00' AS DATETIME2),
        CAST('2027-01-17T06:30:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.TicketTypes WHERE Id = CAST('cccc0005-0003-4000-8000-000000000012' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0005-0000-4000-8000-000000000005' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.TicketTypes (Id, EventId, Name, Description, Price, TotalQuantity, SoldQuantity, ReservedQuantity, SaleStartTime, SaleEndTime)
    VALUES (
        CAST('cccc0005-0003-4000-8000-000000000012' AS UNIQUEIDENTIFIER),
        CAST('bbbb0005-0000-4000-8000-000000000005' AS UNIQUEIDENTIFIER),
        N'VIP',
        N'Khu vực đứng gần sân khấu, lối check-in ưu tiên, khu nghỉ có ghế ngồi riêng và 02 đồ uống.',
        1199000.00,
        120,
        0,
        0,
        CAST('2026-12-01T00:00:00' AS DATETIME2),
        CAST('2027-01-17T06:30:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.TicketTypes WHERE Id = CAST('cccc0006-0001-4000-8000-000000000013' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0006-0000-4000-8000-000000000006' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.TicketTypes (Id, EventId, Name, Description, Price, TotalQuantity, SoldQuantity, ReservedQuantity, SaleStartTime, SaleEndTime)
    VALUES (
        CAST('cccc0006-0001-4000-8000-000000000013' AS UNIQUEIDENTIFIER),
        CAST('bbbb0006-0000-4000-8000-000000000006' AS UNIQUEIDENTIFIER),
        N'Standard',
        N'Vé tham dự toàn bộ phiên chia sẻ chuyên đề, teabreak và slide tài liệu sau sự kiện.',
        150000.00,
        120,
        0,
        0,
        CAST('2026-12-01T00:00:00' AS DATETIME2),
        CAST('2026-12-16T08:45:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.TicketTypes WHERE Id = CAST('cccc0006-0002-4000-8000-000000000014' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0006-0000-4000-8000-000000000006' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.TicketTypes (Id, EventId, Name, Description, Price, TotalQuantity, SoldQuantity, ReservedQuantity, SaleStartTime, SaleEndTime)
    VALUES (
        CAST('cccc0006-0002-4000-8000-000000000014' AS UNIQUEIDENTIFIER),
        CAST('bbbb0006-0000-4000-8000-000000000006' AS UNIQUEIDENTIFIER),
        N'VIP',
        N'Hàng ghế đầu, giao lưu riêng với diễn giả và nhận sách chuyên đề kỹ thuật AI.',
        400000.00,
        30,
        0,
        0,
        CAST('2026-12-01T00:00:00' AS DATETIME2),
        CAST('2026-12-16T08:45:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.TicketTypes WHERE Id = CAST('cccc0007-0001-4000-8000-000000000015' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0007-0000-4000-8000-000000000007' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.TicketTypes (Id, EventId, Name, Description, Price, TotalQuantity, SoldQuantity, ReservedQuantity, SaleStartTime, SaleEndTime)
    VALUES (
        CAST('cccc0007-0001-4000-8000-000000000015' AS UNIQUEIDENTIFIER),
        CAST('bbbb0007-0000-4000-8000-000000000007' AS UNIQUEIDENTIFIER),
        N'Standard',
        N'Vé tham dự các phiên báo cáo khoa học chính thức, teabreak và kỷ yếu điện tử.',
        950000.00,
        250,
        0,
        0,
        CAST('2026-12-01T00:00:00' AS DATETIME2),
        CAST('2026-12-17T23:30:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.TicketTypes WHERE Id = CAST('cccc0007-0002-4000-8000-000000000016' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0007-0000-4000-8000-000000000007' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.TicketTypes (Id, EventId, Name, Description, Price, TotalQuantity, SoldQuantity, ReservedQuantity, SaleStartTime, SaleEndTime)
    VALUES (
        CAST('cccc0007-0002-4000-8000-000000000016' AS UNIQUEIDENTIFIER),
        CAST('bbbb0007-0000-4000-8000-000000000007' AS UNIQUEIDENTIFIER),
        N'VIP',
        N'Full pass kèm tiệc tối Gala Dinner cùng ban tổ chức và các giáo sư chủ tọa quốc tế.',
        2200000.00,
        60,
        0,
        0,
        CAST('2026-12-01T00:00:00' AS DATETIME2),
        CAST('2026-12-17T23:30:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.TicketTypes WHERE Id = CAST('cccc0008-0001-4000-8000-000000000017' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0008-0000-4000-8000-000000000008' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.TicketTypes (Id, EventId, Name, Description, Price, TotalQuantity, SoldQuantity, ReservedQuantity, SaleStartTime, SaleEndTime)
    VALUES (
        CAST('cccc0008-0001-4000-8000-000000000017' AS UNIQUEIDENTIFIER),
        CAST('bbbb0008-0000-4000-8000-000000000008' AS UNIQUEIDENTIFIER),
        N'Standard',
        N'Tham dự đầy đủ các phiên thảo luận Security x AI, teabreak và tài liệu demo.',
        200000.00,
        100,
        0,
        0,
        CAST('2026-12-01T00:00:00' AS DATETIME2),
        CAST('2026-12-26T05:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.TicketTypes WHERE Id = CAST('cccc0008-0002-4000-8000-000000000018' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0008-0000-4000-8000-000000000008' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.TicketTypes (Id, EventId, Name, Description, Price, TotalQuantity, SoldQuantity, ReservedQuantity, SaleStartTime, SaleEndTime)
    VALUES (
        CAST('cccc0008-0002-4000-8000-000000000018' AS UNIQUEIDENTIFIER),
        CAST('bbbb0008-0000-4000-8000-000000000008' AS UNIQUEIDENTIFIER),
        N'VIP',
        N'Vị trí ngồi ưu tiên, bộ checklist bảo mật LLM doanh nghiệp và suất mentor Hackathon 2027.',
        500000.00,
        30,
        0,
        0,
        CAST('2026-12-01T00:00:00' AS DATETIME2),
        CAST('2026-12-26T05:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.TicketTypes WHERE Id = CAST('cccc0009-0001-4000-8000-000000000019' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0009-0000-4000-8000-000000000009' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.TicketTypes (Id, EventId, Name, Description, Price, TotalQuantity, SoldQuantity, ReservedQuantity, SaleStartTime, SaleEndTime)
    VALUES (
        CAST('cccc0009-0001-4000-8000-000000000019' AS UNIQUEIDENTIFIER),
        CAST('bbbb0009-0000-4000-8000-000000000009' AS UNIQUEIDENTIFIER),
        N'Standard',
        N'Vé tham dự hội thảo cả ngày, bộ tài liệu hội nghị và giấy chứng nhận tham gia.',
        800000.00,
        180,
        0,
        0,
        CAST('2026-12-01T00:00:00' AS DATETIME2),
        CAST('2026-12-26T23:30:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.TicketTypes WHERE Id = CAST('cccc0009-0002-4000-8000-000000000020' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0009-0000-4000-8000-000000000009' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.TicketTypes (Id, EventId, Name, Description, Price, TotalQuantity, SoldQuantity, ReservedQuantity, SaleStartTime, SaleEndTime)
    VALUES (
        CAST('cccc0009-0002-4000-8000-000000000020' AS UNIQUEIDENTIFIER),
        CAST('bbbb0009-0000-4000-8000-000000000009' AS UNIQUEIDENTIFIER),
        N'VIP',
        N'Bao gồm quyền lợi Standard, tiệc trưa buffet tại khách sạn và phiên kết nối đối tác.',
        1600000.00,
        50,
        0,
        0,
        CAST('2026-12-01T00:00:00' AS DATETIME2),
        CAST('2026-12-26T23:30:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.TicketTypes WHERE Id = CAST('cccc0010-0001-4000-8000-000000000021' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0010-0000-4000-8000-000000000010' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.TicketTypes (Id, EventId, Name, Description, Price, TotalQuantity, SoldQuantity, ReservedQuantity, SaleStartTime, SaleEndTime)
    VALUES (
        CAST('cccc0010-0001-4000-8000-000000000021' AS UNIQUEIDENTIFIER),
        CAST('bbbb0010-0000-4000-8000-000000000010' AS UNIQUEIDENTIFIER),
        N'Standard',
        N'Tham dự phiên tọa đàm, demo sản phẩm GenAI và 01 phần đồ uống networking.',
        180000.00,
        120,
        0,
        0,
        CAST('2026-12-01T00:00:00' AS DATETIME2),
        CAST('2027-01-15T09:30:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.TicketTypes WHERE Id = CAST('cccc0010-0002-4000-8000-000000000022' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0010-0000-4000-8000-000000000010' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.TicketTypes (Id, EventId, Name, Description, Price, TotalQuantity, SoldQuantity, ReservedQuantity, SaleStartTime, SaleEndTime)
    VALUES (
        CAST('cccc0010-0002-4000-8000-000000000022' AS UNIQUEIDENTIFIER),
        CAST('bbbb0010-0000-4000-8000-000000000010' AS UNIQUEIDENTIFIER),
        N'VIP',
        N'Ghế ưu tiên, bàn tiệc nhẹ kết nối founder/nhà đầu tư và 02 đồ uống tự chọn.',
        450000.00,
        40,
        0,
        0,
        CAST('2026-12-01T00:00:00' AS DATETIME2),
        CAST('2027-01-15T09:30:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.TicketTypes WHERE Id = CAST('cccc0011-0001-4000-8000-000000000023' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0011-0000-4000-8000-000000000011' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.TicketTypes (Id, EventId, Name, Description, Price, TotalQuantity, SoldQuantity, ReservedQuantity, SaleStartTime, SaleEndTime)
    VALUES (
        CAST('cccc0011-0001-4000-8000-000000000023' AS UNIQUEIDENTIFIER),
        CAST('bbbb0011-0000-4000-8000-000000000011' AS UNIQUEIDENTIFIER),
        N'Standard',
        N'Trọn gói 3 giờ thực hành đất sét, công cụ bàn xoay, tráng men và nung 01 sản phẩm.',
        350000.00,
        30,
        0,
        0,
        CAST('2026-12-01T00:00:00' AS DATETIME2),
        CAST('2026-12-19T05:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.TicketTypes WHERE Id = CAST('cccc0011-0002-4000-8000-000000000024' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0011-0000-4000-8000-000000000011' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.TicketTypes (Id, EventId, Name, Description, Price, TotalQuantity, SoldQuantity, ReservedQuantity, SaleStartTime, SaleEndTime)
    VALUES (
        CAST('cccc0011-0002-4000-8000-000000000024' AS UNIQUEIDENTIFIER),
        CAST('bbbb0011-0000-4000-8000-000000000011' AS UNIQUEIDENTIFIER),
        N'VIP',
        N'Bao gồm nung 02 sản phẩm, màu vẽ men cao cấp không giới hạn và giao hàng tận nơi.',
        550000.00,
        12,
        0,
        0,
        CAST('2026-12-01T00:00:00' AS DATETIME2),
        CAST('2026-12-19T05:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.TicketTypes WHERE Id = CAST('cccc0012-0001-4000-8000-000000000025' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0012-0000-4000-8000-000000000012' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.TicketTypes (Id, EventId, Name, Description, Price, TotalQuantity, SoldQuantity, ReservedQuantity, SaleStartTime, SaleEndTime)
    VALUES (
        CAST('cccc0012-0001-4000-8000-000000000025' AS UNIQUEIDENTIFIER),
        CAST('bbbb0012-0000-4000-8000-000000000012' AS UNIQUEIDENTIFIER),
        N'Standard',
        N'Đầy đủ nguyên liệu sáp đậu nành, tinh dầu tự chọn và 01 hũ nến thành phẩm 200g.',
        290000.00,
        35,
        0,
        0,
        CAST('2026-12-01T00:00:00' AS DATETIME2),
        CAST('2026-12-20T05:30:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.TicketTypes WHERE Id = CAST('cccc0012-0002-4000-8000-000000000026' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0012-0000-4000-8000-000000000012' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.TicketTypes (Id, EventId, Name, Description, Price, TotalQuantity, SoldQuantity, ReservedQuantity, SaleStartTime, SaleEndTime)
    VALUES (
        CAST('cccc0012-0002-4000-8000-000000000026' AS UNIQUEIDENTIFIER),
        CAST('bbbb0012-0000-4000-8000-000000000012' AS UNIQUEIDENTIFIER),
        N'VIP',
        N'Làm 02 hũ nến kèm sáp thơm treo tủ, tinh dầu nhập khẩu và hộp quà gói ruy băng.',
        490000.00,
        15,
        0,
        0,
        CAST('2026-12-01T00:00:00' AS DATETIME2),
        CAST('2026-12-20T05:30:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.TicketTypes WHERE Id = CAST('cccc0013-0001-4000-8000-000000000027' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0013-0000-4000-8000-000000000013' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.TicketTypes (Id, EventId, Name, Description, Price, TotalQuantity, SoldQuantity, ReservedQuantity, SaleStartTime, SaleEndTime)
    VALUES (
        CAST('cccc0013-0001-4000-8000-000000000027' AS UNIQUEIDENTIFIER),
        CAST('bbbb0013-0000-4000-8000-000000000013' AS UNIQUEIDENTIFIER),
        N'Standard',
        N'Bao gồm toan vẽ 30x40cm, màu acrylic, cọ, tạp dề và 01 đồ uống tự chọn.',
        390000.00,
        40,
        0,
        0,
        CAST('2026-12-01T00:00:00' AS DATETIME2),
        CAST('2026-12-26T09:30:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.TicketTypes WHERE Id = CAST('cccc0013-0002-4000-8000-000000000028' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0013-0000-4000-8000-000000000013' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.TicketTypes (Id, EventId, Name, Description, Price, TotalQuantity, SoldQuantity, ReservedQuantity, SaleStartTime, SaleEndTime)
    VALUES (
        CAST('cccc0013-0002-4000-8000-000000000028' AS UNIQUEIDENTIFIER),
        CAST('bbbb0013-0000-4000-8000-000000000013' AS UNIQUEIDENTIFIER),
        N'VIP',
        N'Toan vẽ cỡ lớn 40x50cm, đóng khung gỗ thông hoàn thiện và set trà bánh nhẹ.',
        590000.00,
        15,
        0,
        0,
        CAST('2026-12-01T00:00:00' AS DATETIME2),
        CAST('2026-12-26T09:30:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.TicketTypes WHERE Id = CAST('cccc0014-0001-4000-8000-000000000029' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0014-0000-4000-8000-000000000014' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.TicketTypes (Id, EventId, Name, Description, Price, TotalQuantity, SoldQuantity, ReservedQuantity, SaleStartTime, SaleEndTime)
    VALUES (
        CAST('cccc0014-0001-4000-8000-000000000029' AS UNIQUEIDENTIFIER),
        CAST('bbbb0014-0000-4000-8000-000000000014' AS UNIQUEIDENTIFIER),
        N'Standard',
        N'Thực hành chiết xuất Espresso, đánh sữa cơ bản và nếm thử 03 dòng hạt đặc sản.',
        320000.00,
        25,
        0,
        0,
        CAST('2026-12-01T00:00:00' AS DATETIME2),
        CAST('2027-01-10T00:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.TicketTypes WHERE Id = CAST('cccc0014-0002-4000-8000-000000000030' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0014-0000-4000-8000-000000000014' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.TicketTypes (Id, EventId, Name, Description, Price, TotalQuantity, SoldQuantity, ReservedQuantity, SaleStartTime, SaleEndTime)
    VALUES (
        CAST('cccc0014-0002-4000-8000-000000000030' AS UNIQUEIDENTIFIER),
        CAST('bbbb0014-0000-4000-8000-000000000014' AS UNIQUEIDENTIFIER),
        N'VIP',
        N'Kèm 1-1 chỉnh kỹ thuật rót hình tim/tulip với giảng viên và túi hạt Specialty 250g mang về.',
        580000.00,
        10,
        0,
        0,
        CAST('2026-12-01T00:00:00' AS DATETIME2),
        CAST('2027-01-10T00:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.TicketTypes WHERE Id = CAST('cccc0015-0001-4000-8000-000000000031' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0015-0000-4000-8000-000000000015' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.TicketTypes (Id, EventId, Name, Description, Price, TotalQuantity, SoldQuantity, ReservedQuantity, SaleStartTime, SaleEndTime)
    VALUES (
        CAST('cccc0015-0001-4000-8000-000000000031' AS UNIQUEIDENTIFIER),
        CAST('bbbb0015-0000-4000-8000-000000000015' AS UNIQUEIDENTIFIER),
        N'Standard',
        N'Tham dự thực hành cả ngày, cung cấp source code mẫu, teabreak sáng chiều.',
        450000.00,
        60,
        0,
        0,
        CAST('2026-12-01T00:00:00' AS DATETIME2),
        CAST('2027-01-23T00:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.TicketTypes WHERE Id = CAST('cccc0015-0002-4000-8000-000000000032' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0015-0000-4000-8000-000000000015' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.TicketTypes (Id, EventId, Name, Description, Price, TotalQuantity, SoldQuantity, ReservedQuantity, SaleStartTime, SaleEndTime)
    VALUES (
        CAST('cccc0015-0002-4000-8000-000000000032' AS UNIQUEIDENTIFIER),
        CAST('bbbb0015-0000-4000-8000-000000000015' AS UNIQUEIDENTIFIER),
        N'VIP',
        N'Gồm quyền lợi Standard + ăn trưa networking cùng diễn giả và 01 buổi review kiến trúc 1-1.',
        850000.00,
        20,
        0,
        0,
        CAST('2026-12-01T00:00:00' AS DATETIME2),
        CAST('2027-01-23T00:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.TicketTypes WHERE Id = CAST('cccc0016-0001-4000-8000-000000000033' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0016-0000-4000-8000-000000000016' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.TicketTypes (Id, EventId, Name, Description, Price, TotalQuantity, SoldQuantity, ReservedQuantity, SaleStartTime, SaleEndTime)
    VALUES (
        CAST('cccc0016-0001-4000-8000-000000000033' AS UNIQUEIDENTIFIER),
        CAST('bbbb0016-0000-4000-8000-000000000016' AS UNIQUEIDENTIFIER),
        N'Standard',
        N'Suất đăng ký thi đấu nội dung phong trào, áo giải đấu, nước điện giải và bảo hiểm thể thao.',
        300000.00,
        200,
        0,
        0,
        CAST('2026-12-01T00:00:00' AS DATETIME2),
        CAST('2026-12-24T00:30:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.TicketTypes WHERE Id = CAST('cccc0016-0002-4000-8000-000000000034' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0016-0000-4000-8000-000000000016' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.TicketTypes (Id, EventId, Name, Description, Price, TotalQuantity, SoldQuantity, ReservedQuantity, SaleStartTime, SaleEndTime)
    VALUES (
        CAST('cccc0016-0002-4000-8000-000000000034' AS UNIQUEIDENTIFIER),
        CAST('bbbb0016-0000-4000-8000-000000000016' AS UNIQUEIDENTIFIER),
        N'VIP',
        N'Bao gồm suất thi đấu, bộ quà tặng bóng & quấn cán, khu vực hồi phục VIP và ăn trưa VĐV.',
        650000.00,
        60,
        0,
        0,
        CAST('2026-12-01T00:00:00' AS DATETIME2),
        CAST('2026-12-24T00:30:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.TicketTypes WHERE Id = CAST('cccc0017-0001-4000-8000-000000000035' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0017-0000-4000-8000-000000000017' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.TicketTypes (Id, EventId, Name, Description, Price, TotalQuantity, SoldQuantity, ReservedQuantity, SaleStartTime, SaleEndTime)
    VALUES (
        CAST('cccc0017-0001-4000-8000-000000000035' AS UNIQUEIDENTIFIER),
        CAST('bbbb0017-0000-4000-8000-000000000017' AS UNIQUEIDENTIFIER),
        N'Early Bird',
        N'BIB cự ly 5KM/10KM ưu đãi đặt sớm, gồm áo chạy, chip tính giờ và huy chương hoàn thành.',
        450000.00,
        200,
        0,
        0,
        CAST('2026-12-01T00:00:00' AS DATETIME2),
        CAST('2026-12-29T22:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.TicketTypes WHERE Id = CAST('cccc0017-0002-4000-8000-000000000036' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0017-0000-4000-8000-000000000017' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.TicketTypes (Id, EventId, Name, Description, Price, TotalQuantity, SoldQuantity, ReservedQuantity, SaleStartTime, SaleEndTime)
    VALUES (
        CAST('cccc0017-0002-4000-8000-000000000036' AS UNIQUEIDENTIFIER),
        CAST('bbbb0017-0000-4000-8000-000000000017' AS UNIQUEIDENTIFIER),
        N'Standard',
        N'BIB cự ly 21KM Half Marathon tiêu chuẩn, kèm Racekit đầy đủ và áo Finisher.',
        650000.00,
        400,
        0,
        0,
        CAST('2026-12-01T00:00:00' AS DATETIME2),
        CAST('2026-12-29T22:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.TicketTypes WHERE Id = CAST('cccc0017-0003-4000-8000-000000000037' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0017-0000-4000-8000-000000000017' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.TicketTypes (Id, EventId, Name, Description, Price, TotalQuantity, SoldQuantity, ReservedQuantity, SaleStartTime, SaleEndTime)
    VALUES (
        CAST('cccc0017-0003-4000-8000-000000000037' AS UNIQUEIDENTIFIER),
        CAST('bbbb0017-0000-4000-8000-000000000017' AS UNIQUEIDENTIFIER),
        N'VIP',
        N'BIB cự ly tự chọn, khu vực gửi đồ ưu tiên, VIP Lounge phục hồi cơ bắp và buffet sáng.',
        1150000.00,
        100,
        0,
        0,
        CAST('2026-12-01T00:00:00' AS DATETIME2),
        CAST('2026-12-29T22:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.TicketTypes WHERE Id = CAST('cccc0018-0001-4000-8000-000000000038' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0018-0000-4000-8000-000000000018' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.TicketTypes (Id, EventId, Name, Description, Price, TotalQuantity, SoldQuantity, ReservedQuantity, SaleStartTime, SaleEndTime)
    VALUES (
        CAST('cccc0018-0001-4000-8000-000000000038' AS UNIQUEIDENTIFIER),
        CAST('bbbb0018-0000-4000-8000-000000000018' AS UNIQUEIDENTIFIER),
        N'Standard',
        N'Suất thi đấu 01 nội dung đôi (trình dưới 5.8 hoặc 6.5), gồm áo thi đấu và nước uống cả ngày.',
        500000.00,
        220,
        0,
        0,
        CAST('2026-12-01T00:00:00' AS DATETIME2),
        CAST('2026-12-31T01:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.TicketTypes WHERE Id = CAST('cccc0018-0002-4000-8000-000000000039' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0018-0000-4000-8000-000000000018' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.TicketTypes (Id, EventId, Name, Description, Price, TotalQuantity, SoldQuantity, ReservedQuantity, SaleStartTime, SaleEndTime)
    VALUES (
        CAST('cccc0018-0002-4000-8000-000000000039' AS UNIQUEIDENTIFIER),
        CAST('bbbb0018-0000-4000-8000-000000000018' AS UNIQUEIDENTIFIER),
        N'VIP',
        N'Đăng ký hạng Open nâng cao, bộ quà tặng DNSE, massage giãn cơ và tiệc giao lưu bế mạc.',
        1000000.00,
        60,
        0,
        0,
        CAST('2026-12-01T00:00:00' AS DATETIME2),
        CAST('2026-12-31T01:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.TicketTypes WHERE Id = CAST('cccc0019-0001-4000-8000-000000000040' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0019-0000-4000-8000-000000000019' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.TicketTypes (Id, EventId, Name, Description, Price, TotalQuantity, SoldQuantity, ReservedQuantity, SaleStartTime, SaleEndTime)
    VALUES (
        CAST('cccc0019-0001-4000-8000-000000000040' AS UNIQUEIDENTIFIER),
        CAST('bbbb0019-0000-4000-8000-000000000019' AS UNIQUEIDENTIFIER),
        N'Standard',
        N'Tham gia 2 phiên tập Yoga & Thiền âm thanh ngoài trời, tặng nước detox và khăn tập.',
        250000.00,
        200,
        0,
        0,
        CAST('2026-12-01T00:00:00' AS DATETIME2),
        CAST('2027-01-14T23:30:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.TicketTypes WHERE Id = CAST('cccc0019-0002-4000-8000-000000000041' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0019-0000-4000-8000-000000000019' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.TicketTypes (Id, EventId, Name, Description, Price, TotalQuantity, SoldQuantity, ReservedQuantity, SaleStartTime, SaleEndTime)
    VALUES (
        CAST('cccc0019-0002-4000-8000-000000000041' AS UNIQUEIDENTIFIER),
        CAST('bbbb0019-0000-4000-8000-000000000019' AS UNIQUEIDENTIFIER),
        N'VIP',
        N'Vị trí thảm hàng đầu gần sân khấu, tặng kèm thảm TPE cao cấp và bữa sáng healthy.',
        550000.00,
        50,
        0,
        0,
        CAST('2026-12-01T00:00:00' AS DATETIME2),
        CAST('2027-01-14T23:30:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.TicketTypes WHERE Id = CAST('cccc0020-0001-4000-8000-000000000042' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0020-0000-4000-8000-000000000020' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.TicketTypes (Id, EventId, Name, Description, Price, TotalQuantity, SoldQuantity, ReservedQuantity, SaleStartTime, SaleEndTime)
    VALUES (
        CAST('cccc0020-0001-4000-8000-000000000042' AS UNIQUEIDENTIFIER),
        CAST('bbbb0020-0000-4000-8000-000000000020' AS UNIQUEIDENTIFIER),
        N'Early Bird',
        N'BIB cự ly 5KM Một thoáng Tây Hồ ưu đãi đặt sớm, đầy đủ áo chạy và huy chương.',
        490000.00,
        200,
        0,
        0,
        CAST('2026-12-01T00:00:00' AS DATETIME2),
        CAST('2027-04-08T22:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.TicketTypes WHERE Id = CAST('cccc0020-0002-4000-8000-000000000043' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0020-0000-4000-8000-000000000020' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.TicketTypes (Id, EventId, Name, Description, Price, TotalQuantity, SoldQuantity, ReservedQuantity, SaleStartTime, SaleEndTime)
    VALUES (
        CAST('cccc0020-0002-4000-8000-000000000043' AS UNIQUEIDENTIFIER),
        CAST('bbbb0020-0000-4000-8000-000000000020' AS UNIQUEIDENTIFIER),
        N'Standard',
        N'BIB cự ly 15KM hoặc 21.1KM Half Marathon, chip tính giờ chuẩn và túi Racekit di sản.',
        750000.00,
        450,
        0,
        0,
        CAST('2026-12-01T00:00:00' AS DATETIME2),
        CAST('2027-04-08T22:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.TicketTypes WHERE Id = CAST('cccc0020-0003-4000-8000-000000000044' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0020-0000-4000-8000-000000000020' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.TicketTypes (Id, EventId, Name, Description, Price, TotalQuantity, SoldQuantity, ReservedQuantity, SaleStartTime, SaleEndTime)
    VALUES (
        CAST('cccc0020-0003-4000-8000-000000000044' AS UNIQUEIDENTIFIER),
        CAST('bbbb0020-0000-4000-8000-000000000020' AS UNIQUEIDENTIFIER),
        N'VIP',
        N'BIB cự ly tùy chọn kèm khu vực xuất phát ưu tiên, áo khoác Finisher và lều phục hồi VIP.',
        1250000.00,
        100,
        0,
        0,
        CAST('2026-12-01T00:00:00' AS DATETIME2),
        CAST('2027-04-08T22:00:00' AS DATETIME2)
    );
END

-- 3. Insert EventFaqs (51 rows)
IF NOT EXISTS (SELECT 1 FROM dbo.EventFaqs WHERE Id = CAST('dddd0001-0001-4000-8000-000000000001' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0001-0000-4000-8000-000000000001' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.EventFaqs (Id, EventId, Category, Question, Answer, UpdatedAt)
    VALUES (
        CAST('dddd0001-0001-4000-8000-000000000001' AS UNIQUEIDENTIFIER),
        CAST('bbbb0001-0000-4000-8000-000000000001' AS UNIQUEIDENTIFIER),
        N'CheckIn',
        N'Cổng check-in KOSMIK Live Concert mở cửa từ mấy giờ và quy định đồ mang vào là gì?',
        N'Cổng kiểm soát mã QR mở từ 17:00 (trước giờ diễn 2 tiếng) để đổi vòng tay. Khán giả vui lòng không mang theo máy ảnh chuyên nghiệp, gậy selfie, đồ ăn thức uống bên ngoài hoặc vật sắc nhọn vào khu vực Cung Điền kinh Mỹ Đình.',
        CAST('2026-12-06T03:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.EventFaqs WHERE Id = CAST('dddd0001-0002-4000-8000-000000000002' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0001-0000-4000-8000-000000000001' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.EventFaqs (Id, EventId, Category, Question, Answer, UpdatedAt)
    VALUES (
        CAST('dddd0001-0002-4000-8000-000000000002' AS UNIQUEIDENTIFIER),
        CAST('bbbb0001-0000-4000-8000-000000000001' AS UNIQUEIDENTIFIER),
        N'General',
        N'Chương trình có giới hạn độ tuổi khán giả tham dự không?',
        N'Sự kiện dành cho khán giả từ 14 tuổi trở lên. Khán giả từ 14 đến dưới 16 tuổi cần đi cùng người giám hộ hợp pháp có vé tham dự hợp lệ.',
        CAST('2026-12-06T03:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.EventFaqs WHERE Id = CAST('dddd0001-0003-4000-8000-000000000003' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0001-0000-4000-8000-000000000001' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.EventFaqs (Id, EventId, Category, Question, Answer, UpdatedAt)
    VALUES (
        CAST('dddd0001-0003-4000-8000-000000000003' AS UNIQUEIDENTIFIER),
        CAST('bbbb0001-0000-4000-8000-000000000001' AS UNIQUEIDENTIFIER),
        N'Refund',
        N'Vé KOSMIK đã mua có thể đổi hạng vé hoặc hoàn hủy không?',
        N'Vé đã thanh toán thành công không hỗ trợ hoàn trả, ngoại trừ trường hợp sự kiện bị hủy bởi Ban tổ chức. Khán giả có thể liên hệ CSKH để hỗ trợ nâng hạng từ Standard lên VIP nếu còn chỗ trống trước 72 giờ.',
        CAST('2026-12-06T03:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.EventFaqs WHERE Id = CAST('dddd0002-0001-4000-8000-000000000004' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0002-0000-4000-8000-000000000002' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.EventFaqs (Id, EventId, Category, Question, Answer, UpdatedAt)
    VALUES (
        CAST('dddd0002-0001-4000-8000-000000000004' AS UNIQUEIDENTIFIER),
        CAST('bbbb0002-0000-4000-8000-000000000002' AS UNIQUEIDENTIFIER),
        N'CheckIn',
        N'Khán giả đến SOL 8 Live Stage gửi xe ở đâu và check-in như thế nào?',
        N'Khu vực số 8 Nguyễn Công Hoan có bãi đỗ xe máy và ô tô ngay trong khuôn viên tòa nhà. Bạn chỉ cần xuất trình mã QR vé điện tử tại quầy lễ tân tầng 1 từ 19:00 để nhân viên dẫn vào đúng số bàn đã đặt.',
        CAST('2026-12-06T03:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.EventFaqs WHERE Id = CAST('dddd0002-0002-4000-8000-000000000005' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0002-0000-4000-8000-000000000002' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.EventFaqs (Id, EventId, Category, Question, Answer, UpdatedAt)
    VALUES (
        CAST('dddd0002-0002-4000-8000-000000000005' AS UNIQUEIDENTIFIER),
        CAST('bbbb0002-0000-4000-8000-000000000002' AS UNIQUEIDENTIFIER),
        N'General',
        N'Giá vé đêm nhạc Giáng Sinh có bao gồm đồ ăn và nước uống không?',
        N'Vé Standard đã bao gồm 01 phần đồ uống chào mừng miễn phí. Vé VIP bao gồm set bánh ngọt Giáng Sinh và đồ uống cao cấp theo thực đơn riêng của phòng trà; khán giả có thể gọi thêm món tại bàn.',
        CAST('2026-12-06T03:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.EventFaqs WHERE Id = CAST('dddd0003-0001-4000-8000-000000000006' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0003-0000-4000-8000-000000000003' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.EventFaqs (Id, EventId, Category, Question, Answer, UpdatedAt)
    VALUES (
        CAST('dddd0003-0001-4000-8000-000000000006' AS UNIQUEIDENTIFIER),
        CAST('bbbb0003-0000-4000-8000-000000000003' AS UNIQUEIDENTIFIER),
        N'CheckIn',
        N'Tất cả hạng vé Tâm Concert có phải là vé ngồi không?',
        N'Đúng vậy. Toàn bộ hạng vé Standard và VIP của Tâm Concert tại Cung Điền kinh Mỹ Đình đều là vé ngồi có số ghế cố định hướng thẳng về sân khấu chính.',
        CAST('2026-12-06T03:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.EventFaqs WHERE Id = CAST('dddd0003-0002-4000-8000-000000000007' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0003-0000-4000-8000-000000000003' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.EventFaqs (Id, EventId, Category, Question, Answer, UpdatedAt)
    VALUES (
        CAST('dddd0003-0002-4000-8000-000000000007' AS UNIQUEIDENTIFIER),
        CAST('bbbb0003-0000-4000-8000-000000000003' AS UNIQUEIDENTIFIER),
        N'Refund',
        N'Chính sách hoàn vé hoặc chuyển nhượng vé Tâm Concert như thế nào?',
        N'Bạn có thể yêu cầu hoàn vé trước giờ diễn tối thiểu 72 giờ theo chính sách chung của sàn (phí xử lý 15%), hoặc gửi mã QR vé điện tử cho người thân đi thay nếu chưa check-in.',
        CAST('2026-12-06T03:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.EventFaqs WHERE Id = CAST('dddd0003-0003-4000-8000-000000000008' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0003-0000-4000-8000-000000000003' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.EventFaqs (Id, EventId, Category, Question, Answer, UpdatedAt)
    VALUES (
        CAST('dddd0003-0003-4000-8000-000000000008' AS UNIQUEIDENTIFIER),
        CAST('bbbb0003-0000-4000-8000-000000000003' AS UNIQUEIDENTIFIER),
        N'General',
        N'Trẻ em có được tham dự Tâm Concert không?',
        N'Trẻ em từ 6 tuổi trở lên được tham dự khi có vé riêng và người lớn đi kèm. Ban tổ chức khuyến nghị không đưa trẻ dưới 6 tuổi vào khu vực âm thanh lớn.',
        CAST('2026-12-06T03:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.EventFaqs WHERE Id = CAST('dddd0004-0001-4000-8000-000000000009' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0004-0000-4000-8000-000000000004' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.EventFaqs (Id, EventId, Category, Question, Answer, UpdatedAt)
    VALUES (
        CAST('dddd0004-0001-4000-8000-000000000009' AS UNIQUEIDENTIFIER),
        CAST('bbbb0004-0000-4000-8000-000000000004' AS UNIQUEIDENTIFIER),
        N'CheckIn',
        N'Lễ trao giải Golden Disc Awards yêu cầu giấy tờ gì khi quét mã QR check-in?',
        N'Bên cạnh mã QR vé điện tử trên website, khán giả vui lòng mang theo CCCD hoặc Hộ chiếu bản gốc trùng khớp thông tin người đặt vé để đối chiếu tại cổng an ninh Trung tâm Triển lãm Việt Nam (VEC).',
        CAST('2026-12-06T03:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.EventFaqs WHERE Id = CAST('dddd0004-0002-4000-8000-000000000010' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0004-0000-4000-8000-000000000004' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.EventFaqs (Id, EventId, Category, Question, Answer, UpdatedAt)
    VALUES (
        CAST('dddd0004-0002-4000-8000-000000000010' AS UNIQUEIDENTIFIER),
        CAST('bbbb0004-0000-4000-8000-000000000004' AS UNIQUEIDENTIFIER),
        N'General',
        N'Có xe buýt trung chuyển tới Trung tâm Triển lãm Việt Nam ở Đông Anh không?',
        N'Ban tổ chức bố trí tuyến xe buýt điện đưa đón hai chiều từ khu vực Hồ Gươm và Mỹ Đình đến VEC Đông Anh từ 15:00 đến 23:30. Lịch trình điểm đón chi tiết sẽ được gửi qua email trước ngày diễn 3 ngày.',
        CAST('2026-12-06T03:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.EventFaqs WHERE Id = CAST('dddd0004-0003-4000-8000-000000000011' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0004-0000-4000-8000-000000000004' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.EventFaqs (Id, EventId, Category, Question, Answer, UpdatedAt)
    VALUES (
        CAST('dddd0004-0003-4000-8000-000000000011' AS UNIQUEIDENTIFIER),
        CAST('bbbb0004-0000-4000-8000-000000000004' AS UNIQUEIDENTIFIER),
        N'Refund',
        N'Vé sự kiện quốc tế Golden Disc Awards có được hoàn tiền nếu bận đột xuất không?',
        N'Theo quy định từ đơn vị bản quyền Hàn Quốc, vé đã phát hành cho Golden Disc Awards không áp dụng hoàn hủy hoặc đổi ngày sau khi thanh toán thành công.',
        CAST('2026-12-06T03:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.EventFaqs WHERE Id = CAST('dddd0005-0001-4000-8000-000000000012' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0005-0000-4000-8000-000000000005' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.EventFaqs (Id, EventId, Category, Question, Answer, UpdatedAt)
    VALUES (
        CAST('dddd0005-0001-4000-8000-000000000012' AS UNIQUEIDENTIFIER),
        CAST('bbbb0005-0000-4000-8000-000000000005' AS UNIQUEIDENTIFIER),
        N'CheckIn',
        N'Đại nhạc hội Những Thành Phố Mơ Màng kéo dài 7 tiếng, khán giả có được ra ngoài rồi vào lại không?',
        N'Sau khi quét mã QR và đeo vòng tay định danh tại cổng Sân Bắc VEC, khán giả được phép ra vào khu vực sự kiện nhiều lần trong ngày miễn là vòng tay còn nguyên vẹn không bị rách.',
        CAST('2026-12-06T03:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.EventFaqs WHERE Id = CAST('dddd0005-0002-4000-8000-000000000013' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0005-0000-4000-8000-000000000005' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.EventFaqs (Id, EventId, Category, Question, Answer, UpdatedAt)
    VALUES (
        CAST('dddd0005-0002-4000-8000-000000000013' AS UNIQUEIDENTIFIER),
        CAST('bbbb0005-0000-4000-8000-000000000005' AS UNIQUEIDENTIFIER),
        N'General',
        N'Sự kiện tổ chức ngoài trời tháng 1 tại Hà Nội có cần lưu ý trang phục gì không?',
        N'Thời tiết Hà Nội buổi tối tháng 1 khá lạnh và có gió tại khu vực Đông Anh, khán giả nên mặc áo ấm, mang giày thể thao thoải mái và chuẩn bị áo mưa mỏng (sân khấu không cho phép mang ô cán dài).',
        CAST('2026-12-06T03:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.EventFaqs WHERE Id = CAST('dddd0006-0001-4000-8000-000000000014' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0006-0000-4000-8000-000000000006' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.EventFaqs (Id, EventId, Category, Question, Answer, UpdatedAt)
    VALUES (
        CAST('dddd0006-0001-4000-8000-000000000014' AS UNIQUEIDENTIFIER),
        CAST('bbbb0006-0000-4000-8000-000000000006' AS UNIQUEIDENTIFIER),
        N'General',
        N'Ngôn ngữ trình bày chính tại sự kiện Connect.IT Hanoi là tiếng Anh hay tiếng Việt?',
        N'Các phiên chia sẻ sử dụng song ngữ Việt – Anh kèm slide tiếng Anh. Phiên hỏi đáp Q&A hỗ trợ đặt câu hỏi bằng cả tiếng Việt và tiếng Anh.',
        CAST('2026-12-06T03:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.EventFaqs WHERE Id = CAST('dddd0006-0002-4000-8000-000000000015' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0006-0000-4000-8000-000000000006' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.EventFaqs (Id, EventId, Category, Question, Answer, UpdatedAt)
    VALUES (
        CAST('dddd0006-0002-4000-8000-000000000015' AS UNIQUEIDENTIFIER),
        CAST('bbbb0006-0000-4000-8000-000000000006' AS UNIQUEIDENTIFIER),
        N'CheckIn',
        N'Tôi cần check-in tại tòa nhà Leadvisors Tower lúc mấy giờ?',
        N'Bàn đón tiếp tại sảnh tầng 1 Leadvisors Tower mở cửa từ 17:15. Bạn vui lòng mang theo mã QR vé điện tử để nhận thẻ khách và dùng teabreak trước khi vào hội trường lúc 17:45.',
        CAST('2026-12-06T03:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.EventFaqs WHERE Id = CAST('dddd0007-0001-4000-8000-000000000016' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0007-0000-4000-8000-000000000007' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.EventFaqs (Id, EventId, Category, Question, Answer, UpdatedAt)
    VALUES (
        CAST('dddd0007-0001-4000-8000-000000000016' AS UNIQUEIDENTIFIER),
        CAST('bbbb0007-0000-4000-8000-000000000007' AS UNIQUEIDENTIFIER),
        N'Invoice',
        N'Trường đại học hoặc doanh nghiệp mua vé tham dự IEEE-RIVF 2026 có được xuất hóa đơn VAT không?',
        N'Có. Ban tổ chức hỗ trợ xuất hóa đơn điện tử VAT cho các đơn hàng cá nhân và tổ chức. Vui lòng gửi mã đơn hàng cùng thông tin mã số thuế trong vòng 48 giờ sau khi thanh toán.',
        CAST('2026-12-06T03:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.EventFaqs WHERE Id = CAST('dddd0007-0002-4000-8000-000000000017' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0007-0000-4000-8000-000000000007' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.EventFaqs (Id, EventId, Category, Question, Answer, UpdatedAt)
    VALUES (
        CAST('dddd0007-0002-4000-8000-000000000017' AS UNIQUEIDENTIFIER),
        CAST('bbbb0007-0000-4000-8000-000000000007' AS UNIQUEIDENTIFIER),
        N'General',
        N'Vé tham dự có bao gồm quyền truy cập kỷ yếu hội nghị và chứng nhận tham gia không?',
        N'Cả hạng vé Standard và VIP đều bao gồm quyền tải toàn bộ kỷ yếu điện tử (Proceedings) và giấy chứng nhận tham dự hội nghị quốc tế IEEE-RIVF 2026.',
        CAST('2026-12-06T03:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.EventFaqs WHERE Id = CAST('dddd0007-0003-4000-8000-000000000018' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0007-0000-4000-8000-000000000007' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.EventFaqs (Id, EventId, Category, Question, Answer, UpdatedAt)
    VALUES (
        CAST('dddd0007-0003-4000-8000-000000000018' AS UNIQUEIDENTIFIER),
        CAST('bbbb0007-0000-4000-8000-000000000007' AS UNIQUEIDENTIFIER),
        N'CheckIn',
        N'Khách tham dự bên ngoài di chuyển vào khuôn viên VinUniversity có cần đăng ký biển số xe trước không?',
        N'Bạn chỉ cần xuất trình mã QR vé sự kiện tại cổng an ninh VinUni để được hướng dẫn bãi đỗ xe miễn phí dành cho khách hội nghị.',
        CAST('2026-12-06T03:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.EventFaqs WHERE Id = CAST('dddd0008-0001-4000-8000-000000000019' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0008-0000-4000-8000-000000000008' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.EventFaqs (Id, EventId, Category, Question, Answer, UpdatedAt)
    VALUES (
        CAST('dddd0008-0001-4000-8000-000000000019' AS UNIQUEIDENTIFIER),
        CAST('bbbb0008-0000-4000-8000-000000000008' AS UNIQUEIDENTIFIER),
        N'General',
        N'Tôi có cần mang theo laptop khi tham dự Security x AI Meetup on Cloud không?',
        N'Không bắt buộc, nhưng bạn nên mang theo laptop nếu muốn thử nghiệm trực tiếp các kịch bản kiểm thử Prompt Injection và đọc mẫu cấu hình bảo mật Cloud do diễn giả chia sẻ.',
        CAST('2026-12-06T03:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.EventFaqs WHERE Id = CAST('dddd0008-0002-4000-8000-000000000020' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0008-0000-4000-8000-000000000008' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.EventFaqs (Id, EventId, Category, Question, Answer, UpdatedAt)
    VALUES (
        CAST('dddd0008-0002-4000-8000-000000000020' AS UNIQUEIDENTIFIER),
        CAST('bbbb0008-0000-4000-8000-000000000008' AS UNIQUEIDENTIFIER),
        N'CheckIn',
        N'Địa điểm Toong Tràng Thi có chỗ gửi xe máy và ô tô không?',
        N'Khán giả gửi xe máy tại hầm tòa nhà số 8 Tràng Thi hoặc bãi gửi xe đường Quang Trung gần đó. Check-in QR mở từ 13:30 tại quầy lễ tân Toong.',
        CAST('2026-12-06T03:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.EventFaqs WHERE Id = CAST('dddd0009-0001-4000-8000-000000000021' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0009-0000-4000-8000-000000000009' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.EventFaqs (Id, EventId, Category, Question, Answer, UpdatedAt)
    VALUES (
        CAST('dddd0009-0001-4000-8000-000000000021' AS UNIQUEIDENTIFIER),
        CAST('bbbb0009-0000-4000-8000-000000000009' AS UNIQUEIDENTIFIER),
        N'Invoice',
        N'Doanh nghiệp cần hóa đơn VAT và thư mời chính thức cho ICAMSMT-26 & SEMAS-26 thì đăng ký thế nào?',
        N'Sau khi đặt vé thành công, bạn gửi mã đơn hàng qua mục Hỗ trợ để nhận hóa đơn VAT điện tử và thư mời xác nhận (Invitation Letter) trong vòng 24 giờ làm việc.',
        CAST('2026-12-06T03:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.EventFaqs WHERE Id = CAST('dddd0009-0002-4000-8000-000000000022' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0009-0000-4000-8000-000000000009' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.EventFaqs (Id, EventId, Category, Question, Answer, UpdatedAt)
    VALUES (
        CAST('dddd0009-0002-4000-8000-000000000022' AS UNIQUEIDENTIFIER),
        CAST('bbbb0009-0000-4000-8000-000000000009' AS UNIQUEIDENTIFIER),
        N'Refund',
        N'Nếu tôi không thể tham dự trực tiếp tại La Casa Hanoi Hotel thì có được hoàn vé không?',
        N'Bạn có thể yêu cầu hoàn vé trước giờ khai mạc ít nhất 72 giờ với phí xử lý 15%, hoặc đổi sang tham dự trực tuyến theo hướng dẫn của Ban tổ chức.',
        CAST('2026-12-06T03:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.EventFaqs WHERE Id = CAST('dddd0010-0001-4000-8000-000000000023' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0010-0000-4000-8000-000000000010' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.EventFaqs (Id, EventId, Category, Question, Answer, UpdatedAt)
    VALUES (
        CAST('dddd0010-0001-4000-8000-000000000023' AS UNIQUEIDENTIFIER),
        CAST('bbbb0010-0000-4000-8000-000000000010' AS UNIQUEIDENTIFIER),
        N'General',
        N'Sự kiện Hanoi Tech Mixer có phù hợp cho sinh viên công nghệ hoặc người muốn tìm việc AI không?',
        N'Rất phù hợp. Ngoài phần tọa đàm GenAI, sự kiện có khu vực kết nối tuyển dụng trực tiếp giữa ứng viên, kỹ sư và các startup/công ty công nghệ tại Hà Nội.',
        CAST('2026-12-06T03:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.EventFaqs WHERE Id = CAST('dddd0010-0002-4000-8000-000000000024' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0010-0000-4000-8000-000000000010' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.EventFaqs (Id, EventId, Category, Question, Answer, UpdatedAt)
    VALUES (
        CAST('dddd0010-0002-4000-8000-000000000024' AS UNIQUEIDENTIFIER),
        CAST('bbbb0010-0000-4000-8000-000000000010' AS UNIQUEIDENTIFIER),
        N'CheckIn',
        N'Complex 01 Tây Sơn nằm ở ngõ nào và bắt đầu đón khách lúc mấy giờ?',
        N'Complex 01 nằm tại ngách 31 ngõ 167 Tây Sơn (có bãi gửi xe rộng bên trong). Cổng check-in QR mở từ 18:00 tại sảnh tầng 1 khu vực sân khấu chính.',
        CAST('2026-12-06T03:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.EventFaqs WHERE Id = CAST('dddd0010-0003-4000-8000-000000000025' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0010-0000-4000-8000-000000000010' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.EventFaqs (Id, EventId, Category, Question, Answer, UpdatedAt)
    VALUES (
        CAST('dddd0010-0003-4000-8000-000000000025' AS UNIQUEIDENTIFIER),
        CAST('bbbb0010-0000-4000-8000-000000000010' AS UNIQUEIDENTIFIER),
        N'Refund',
        N'Tôi có thể chuyển vé Hanoi Tech Mixer cho đồng nghiệp nếu bận đột xuất không?',
        N'Có. Bạn có thể chuyển tiếp mã QR vé điện tử cho đồng nghiệp check-in tại sự kiện mà không phát sinh thêm chi phí nào.',
        CAST('2026-12-06T03:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.EventFaqs WHERE Id = CAST('dddd0011-0001-4000-8000-000000000026' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0011-0000-4000-8000-000000000011' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.EventFaqs (Id, EventId, Category, Question, Answer, UpdatedAt)
    VALUES (
        CAST('dddd0011-0001-4000-8000-000000000026' AS UNIQUEIDENTIFIER),
        CAST('bbbb0011-0000-4000-8000-000000000011' AS UNIQUEIDENTIFIER),
        N'General',
        N'Người mới chưa từng làm gốm có thể tham gia workshop Viet Clay không?',
        N'Hoàn toàn được. Nghệ nhân tại Viet Clay sẽ hướng dẫn 1-1 từ khâu nhào đất, định tâm trên bàn xoay đến tạo dáng và trang trí màu men phù hợp với người mới bắt đầu.',
        CAST('2026-12-06T03:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.EventFaqs WHERE Id = CAST('dddd0011-0002-4000-8000-000000000027' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0011-0000-4000-8000-000000000011' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.EventFaqs (Id, EventId, Category, Question, Answer, UpdatedAt)
    VALUES (
        CAST('dddd0011-0002-4000-8000-000000000027' AS UNIQUEIDENTIFIER),
        CAST('bbbb0011-0000-4000-8000-000000000011' AS UNIQUEIDENTIFIER),
        N'CheckIn',
        N'Sau khi nặn gốm xong bao lâu thì tôi nhận được thành phẩm đã nung?',
        N'Sản phẩm cần phơi khô tự nhiên, tráng men và nung lò trong khoảng 10–14 ngày. Studio sẽ nhắn tin báo khi hoàn tất để bạn qua nhận tại xưởng hoặc gửi ship (hạng VIP miễn phí ship nội thành).',
        CAST('2026-12-06T03:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.EventFaqs WHERE Id = CAST('dddd0011-0003-4000-8000-000000000028' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0011-0000-4000-8000-000000000011' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.EventFaqs (Id, EventId, Category, Question, Answer, UpdatedAt)
    VALUES (
        CAST('dddd0011-0003-4000-8000-000000000028' AS UNIQUEIDENTIFIER),
        CAST('bbbb0011-0000-4000-8000-000000000011' AS UNIQUEIDENTIFIER),
        N'Refund',
        N'Tôi có thể dời lịch sang tuần sau nếu không đi được buổi đã đặt không?',
        N'Bạn có thể báo dời lịch 01 lần sang buổi cuối tuần kế tiếp miễn phí nếu thông báo trước giờ học ít nhất 48 giờ, hoặc yêu cầu hoàn vé trước 72 giờ theo quy định chung.',
        CAST('2026-12-06T03:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.EventFaqs WHERE Id = CAST('dddd0012-0001-4000-8000-000000000029' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0012-0000-4000-8000-000000000012' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.EventFaqs (Id, EventId, Category, Question, Answer, UpdatedAt)
    VALUES (
        CAST('dddd0012-0001-4000-8000-000000000029' AS UNIQUEIDENTIFIER),
        CAST('bbbb0012-0000-4000-8000-000000000012' AS UNIQUEIDENTIFIER),
        N'General',
        N'Thành phẩm nến thơm tại Lamor Studio có mang về ngay sau buổi học được không?',
        N'Có. Nến sáp đậu nành đông lại sau khoảng 30–40 phút đổ khuôn, vì vậy bạn sẽ được đóng hộp và mang thành phẩm về nhà ngay khi kết thúc workshop.',
        CAST('2026-12-06T03:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.EventFaqs WHERE Id = CAST('dddd0012-0002-4000-8000-000000000030' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0012-0000-4000-8000-000000000012' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.EventFaqs (Id, EventId, Category, Question, Answer, UpdatedAt)
    VALUES (
        CAST('dddd0012-0002-4000-8000-000000000030' AS UNIQUEIDENTIFIER),
        CAST('bbbb0012-0000-4000-8000-000000000012' AS UNIQUEIDENTIFIER),
        N'CheckIn',
        N'Tôi có cần chuẩn bị dụng cụ hay nguyên liệu gì trước khi tới Lamor Studio không?',
        N'Không cần. Toàn bộ sáp thiên nhiên, tinh dầu, cốc thủy tinh, bấc nến và phụ kiện trang trí đã được chuẩn bị đầy đủ tại bàn học của từng học viên.',
        CAST('2026-12-06T03:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.EventFaqs WHERE Id = CAST('dddd0013-0001-4000-8000-000000000031' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0013-0000-4000-8000-000000000013' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.EventFaqs (Id, EventId, Category, Question, Answer, UpdatedAt)
    VALUES (
        CAST('dddd0013-0001-4000-8000-000000000031' AS UNIQUEIDENTIFIER),
        CAST('bbbb0013-0000-4000-8000-000000000013' AS UNIQUEIDENTIFIER),
        N'General',
        N'Tôi không biết vẽ có hoàn thành được bức tranh trong 3 tiếng không?',
        N'Chắc chắn được. Giảng viên Tipsy Art sẽ phác bố cục mẫu và hướng dẫn từng bước pha màu, đi nét nên hầu hết học viên mới đều hoàn thiện bức tranh ưng ý trong vòng 3 giờ.',
        CAST('2026-12-06T03:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.EventFaqs WHERE Id = CAST('dddd0013-0002-4000-8000-000000000032' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0013-0000-4000-8000-000000000013' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.EventFaqs (Id, EventId, Category, Question, Answer, UpdatedAt)
    VALUES (
        CAST('dddd0013-0002-4000-8000-000000000032' AS UNIQUEIDENTIFIER),
        CAST('bbbb0013-0000-4000-8000-000000000013' AS UNIQUEIDENTIFIER),
        N'CheckIn',
        N'Xưởng vẽ Tipsy Art có chuẩn bị tạp dề tránh bẩn quần áo không?',
        N'Có. Mỗi học viên check-in sẽ được phát tạp dề, bộ cọ và bảng pha màu riêng. Màu acrylic khô nhanh trên toan nên bạn có thể cầm tranh về ngay cuối buổi.',
        CAST('2026-12-06T03:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.EventFaqs WHERE Id = CAST('dddd0013-0003-4000-8000-000000000033' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0013-0000-4000-8000-000000000013' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.EventFaqs (Id, EventId, Category, Question, Answer, UpdatedAt)
    VALUES (
        CAST('dddd0013-0003-4000-8000-000000000033' AS UNIQUEIDENTIFIER),
        CAST('bbbb0013-0000-4000-8000-000000000013' AS UNIQUEIDENTIFIER),
        N'Refund',
        N'Nếu nhóm bạn đặt vé VIP nhưng có 1 người bận thì xử lý thế nào?',
        N'Bạn có thể nhờ người khác đi thay bằng mã QR đã mua hoặc yêu cầu hoàn vé trước 72 giờ theo chính sách sàn (phí 15%).',
        CAST('2026-12-06T03:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.EventFaqs WHERE Id = CAST('dddd0014-0001-4000-8000-000000000034' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0014-0000-4000-8000-000000000014' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.EventFaqs (Id, EventId, Category, Question, Answer, UpdatedAt)
    VALUES (
        CAST('dddd0014-0001-4000-8000-000000000034' AS UNIQUEIDENTIFIER),
        CAST('bbbb0014-0000-4000-8000-000000000014' AS UNIQUEIDENTIFIER),
        N'General',
        N'Workshop Specialty Coffee có yêu cầu kinh nghiệm pha chế trước không?',
        N'Không. Buổi học thiết kế dành riêng cho người mới yêu cà phê, bắt đầu từ kiến thức chọn hạt, xay cà phê, chiết xuất Espresso đến kỹ thuật đánh bọt sữa mịn.',
        CAST('2026-12-06T03:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.EventFaqs WHERE Id = CAST('dddd0014-0002-4000-8000-000000000035' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0014-0000-4000-8000-000000000014' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.EventFaqs (Id, EventId, Category, Question, Answer, UpdatedAt)
    VALUES (
        CAST('dddd0014-0002-4000-8000-000000000035' AS UNIQUEIDENTIFIER),
        CAST('bbbb0014-0000-4000-8000-000000000014' AS UNIQUEIDENTIFIER),
        N'CheckIn',
        N'Mỗi học viên có được tự thực hành trên máy pha cà phê riêng không?',
        N'Có. Lớp giới hạn tối đa 35 học viên chia theo nhóm nhỏ đứng trực tiếp tại 4 quầy bar máy Espresso chuyên nghiệp để ai cũng được tự tay đánh sữa và rót hình.',
        CAST('2026-12-06T03:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.EventFaqs WHERE Id = CAST('dddd0015-0001-4000-8000-000000000036' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0015-0000-4000-8000-000000000015' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.EventFaqs (Id, EventId, Category, Question, Answer, UpdatedAt)
    VALUES (
        CAST('dddd0015-0001-4000-8000-000000000036' AS UNIQUEIDENTIFIER),
        CAST('bbbb0015-0000-4000-8000-000000000015' AS UNIQUEIDENTIFIER),
        N'General',
        N'Học viên tham gia workshop AI Agent & RAG cần cài đặt gì trên laptop trước?',
        N'Vui lòng mang laptop có tối thiểu 8GB RAM, cài sẵn Python 3.11+, Git và Docker Desktop. Link tải repo mẫu và hướng dẫn lấy API key thử nghiệm sẽ được gửi qua email trước buổi học 2 ngày.',
        CAST('2026-12-06T03:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.EventFaqs WHERE Id = CAST('dddd0015-0002-4000-8000-000000000037' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0015-0000-4000-8000-000000000015' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.EventFaqs (Id, EventId, Category, Question, Answer, UpdatedAt)
    VALUES (
        CAST('dddd0015-0002-4000-8000-000000000037' AS UNIQUEIDENTIFIER),
        CAST('bbbb0015-0000-4000-8000-000000000015' AS UNIQUEIDENTIFIER),
        N'Invoice',
        N'Công ty tài trợ nhân sự đi học workshop có thể lấy hóa đơn VAT không?',
        N'Có. Chúng tôi xuất hóa đơn VAT điện tử cho cả vé Standard và VIP. Bạn vui lòng gửi mã đơn hàng và thông tin doanh nghiệp trong vòng 48 giờ sau thanh toán.',
        CAST('2026-12-06T03:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.EventFaqs WHERE Id = CAST('dddd0015-0003-4000-8000-000000000038' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0015-0000-4000-8000-000000000015' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.EventFaqs (Id, EventId, Category, Question, Answer, UpdatedAt)
    VALUES (
        CAST('dddd0015-0003-4000-8000-000000000038' AS UNIQUEIDENTIFIER),
        CAST('bbbb0015-0000-4000-8000-000000000015' AS UNIQUEIDENTIFIER),
        N'CheckIn',
        N'Địa điểm UPGen Lương Yên gửi xe ở đâu và có phục vụ bữa trưa không?',
        N'Bạn gửi xe máy/ô tô dưới hầm tòa nhà số 1 Lương Yên rồi lên tầng 8 check-in QR từ 08:30. Vé VIP đã bao gồm bữa trưa networking cùng diễn giả; vé Standard có phục vụ teabreak sáng chiều.',
        CAST('2026-12-06T03:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.EventFaqs WHERE Id = CAST('dddd0016-0001-4000-8000-000000000039' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0016-0000-4000-8000-000000000016' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.EventFaqs (Id, EventId, Category, Question, Answer, UpdatedAt)
    VALUES (
        CAST('dddd0016-0001-4000-8000-000000000039' AS UNIQUEIDENTIFIER),
        CAST('bbbb0016-0000-4000-8000-000000000016' AS UNIQUEIDENTIFIER),
        N'General',
        N'Vận động viên có phải tự chuẩn bị vợt Pickleball khi thi đấu không?',
        N'Có, VĐV tự mang vợt cá nhân đạt chuẩn thi đấu. Ban tổ chức cung cấp bóng thi đấu tiêu chuẩn chính thức, nước uống và y tế trực sân xuyên suốt giải.',
        CAST('2026-12-06T03:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.EventFaqs WHERE Id = CAST('dddd0016-0002-4000-8000-000000000040' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0016-0000-4000-8000-000000000016' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.EventFaqs (Id, EventId, Category, Question, Answer, UpdatedAt)
    VALUES (
        CAST('dddd0016-0002-4000-8000-000000000040' AS UNIQUEIDENTIFIER),
        CAST('bbbb0016-0000-4000-8000-000000000016' AS UNIQUEIDENTIFIER),
        N'CheckIn',
        N'Thời gian check-in VĐV và bốc thăm chia bảng diễn ra khi nào?',
        N'VĐV check-in mã QR và nhận áo giải đấu từ 06:45 đến 07:30 sáng ngày 26/12 tại cổng chính Cụm sân Happyland (139 Đàm Quang Trung). Lịch thi đấu từng bảng sẽ được công bố trước giải 24 giờ.',
        CAST('2026-12-06T03:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.EventFaqs WHERE Id = CAST('dddd0017-0001-4000-8000-000000000041' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0017-0000-4000-8000-000000000017' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.EventFaqs (Id, EventId, Category, Question, Answer, UpdatedAt)
    VALUES (
        CAST('dddd0017-0001-4000-8000-000000000041' AS UNIQUEIDENTIFIER),
        CAST('bbbb0017-0000-4000-8000-000000000017' AS UNIQUEIDENTIFIER),
        N'CheckIn',
        N'Thời gian và địa điểm nhận bộ Racekit (BIB, áo chạy) của giải VIHM 2027 là khi nào?',
        N'VĐV nhận Racekit trực tiếp từ ngày 30/12 đến 31/12/2026 (09:00–19:00) tại khu vực Expo Hồ Thiền Quang. Vui lòng xuất trình mã QR vé và CCCD bản gốc khi nhận BIB.',
        CAST('2026-12-06T03:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.EventFaqs WHERE Id = CAST('dddd0017-0002-4000-8000-000000000042' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0017-0000-4000-8000-000000000017' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.EventFaqs (Id, EventId, Category, Question, Answer, UpdatedAt)
    VALUES (
        CAST('dddd0017-0002-4000-8000-000000000042' AS UNIQUEIDENTIFIER),
        CAST('bbbb0017-0000-4000-8000-000000000017' AS UNIQUEIDENTIFIER),
        N'General',
        N'Giờ xuất phát các cự ly 21KM, 10KM và 5KM sáng 01/01/2027 như thế nào?',
        N'Cự ly 21KM xuất phát lúc 05:00 sáng, cự ly 10KM xuất phát lúc 05:45 và cự ly 5KM xuất phát lúc 06:15 tại đường Trần Nhân Tông (Hồ Thiền Quang). VĐV nên có mặt trước giờ xuất phát tối thiểu 45 phút.',
        CAST('2026-12-06T03:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.EventFaqs WHERE Id = CAST('dddd0017-0003-4000-8000-000000000043' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0017-0000-4000-8000-000000000017' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.EventFaqs (Id, EventId, Category, Question, Answer, UpdatedAt)
    VALUES (
        CAST('dddd0017-0003-4000-8000-000000000043' AS UNIQUEIDENTIFIER),
        CAST('bbbb0017-0000-4000-8000-000000000017' AS UNIQUEIDENTIFIER),
        N'Refund',
        N'Runner bận đột xuất có được đổi cự ly hoặc chuyển nhượng BIB VIHM 2027 không?',
        N'Sau khi chốt danh sách làm chip tính giờ (trước ngày chạy 48 giờ), BIB không hỗ trợ hoàn tiền nhưng có thể làm thủ tục chuyển nhượng thông tin VĐV tại quầy Expo theo quy định giải.',
        CAST('2026-12-06T03:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.EventFaqs WHERE Id = CAST('dddd0018-0001-4000-8000-000000000044' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0018-0000-4000-8000-000000000018' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.EventFaqs (Id, EventId, Category, Question, Answer, UpdatedAt)
    VALUES (
        CAST('dddd0018-0001-4000-8000-000000000044' AS UNIQUEIDENTIFIER),
        CAST('bbbb0018-0000-4000-8000-000000000018' AS UNIQUEIDENTIFIER),
        N'General',
        N'Cách tính trình điểm (rating) khi đăng ký giải Pickleball Hanoi Masters Open Cup là gì?',
        N'Trình điểm của VĐV căn cứ theo bảng điểm xác thực trên SportConnect/VnTournament tại thời điểm chốt danh sách. Các cặp đôi cần bảo đảm tổng điểm không vượt quá giới hạn hạng mục đã chọn.',
        CAST('2026-12-06T03:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.EventFaqs WHERE Id = CAST('dddd0018-0002-4000-8000-000000000045' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0018-0000-4000-8000-000000000018' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.EventFaqs (Id, EventId, Category, Question, Answer, UpdatedAt)
    VALUES (
        CAST('dddd0018-0002-4000-8000-000000000045' AS UNIQUEIDENTIFIER),
        CAST('bbbb0018-0000-4000-8000-000000000018' AS UNIQUEIDENTIFIER),
        N'CheckIn',
        N'Đôi VĐV mua vé thế nào và check-in tại sân Happyland ra sao?',
        N'Mỗi vé tương ứng 01 VĐV; hai người đánh cặp đặt vé cùng hạng mục và điền tên đồng đội khi check-in mã QR lúc 07:15 sáng ngày 02/01 tại sân Happyland Long Biên.',
        CAST('2026-12-06T03:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.EventFaqs WHERE Id = CAST('dddd0019-0001-4000-8000-000000000046' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0019-0000-4000-8000-000000000019' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.EventFaqs (Id, EventId, Category, Question, Answer, UpdatedAt)
    VALUES (
        CAST('dddd0019-0001-4000-8000-000000000046' AS UNIQUEIDENTIFIER),
        CAST('bbbb0019-0000-4000-8000-000000000019' AS UNIQUEIDENTIFIER),
        N'General',
        N'Người mua vé Standard có cần tự mang thảm tập Yoga đến Công viên Thống Nhất không?',
        N'Khán giả mua vé Standard vui lòng tự chuẩn bị thảm tập cá nhân. Hạng vé VIP được Ban tổ chức tặng kèm thảm TPE cao cấp mới tại khu vực check-in.',
        CAST('2026-12-06T03:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.EventFaqs WHERE Id = CAST('dddd0019-0002-4000-8000-000000000047' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0019-0000-4000-8000-000000000019' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.EventFaqs (Id, EventId, Category, Question, Answer, UpdatedAt)
    VALUES (
        CAST('dddd0019-0002-4000-8000-000000000047' AS UNIQUEIDENTIFIER),
        CAST('bbbb0019-0000-4000-8000-000000000019' AS UNIQUEIDENTIFIER),
        N'CheckIn',
        N'Cổng vào Công viên Thống Nhất thuận tiện nhất cho sự kiện Yoga buổi sáng là cổng nào?',
        N'Bạn nên vào bằng cổng chính đường Trần Nhân Tông hoặc cổng đường Lê Duẩn (số 354A), khu vực bãi cỏ trung tâm mở check-in QR từ 06:00 sáng ngày 17/01/2027.',
        CAST('2026-12-06T03:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.EventFaqs WHERE Id = CAST('dddd0019-0003-4000-8000-000000000048' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0019-0000-4000-8000-000000000019' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.EventFaqs (Id, EventId, Category, Question, Answer, UpdatedAt)
    VALUES (
        CAST('dddd0019-0003-4000-8000-000000000048' AS UNIQUEIDENTIFIER),
        CAST('bbbb0019-0000-4000-8000-000000000019' AS UNIQUEIDENTIFIER),
        N'Refund',
        N'Nếu sáng sự kiện trời mưa lớn thì chương trình xử lý thế nào?',
        N'Trong trường hợp thời tiết xấu ảnh hưởng an toàn, Ban tổ chức sẽ dời chương trình vào nhà thi đấu dự phòng gần đó hoặc hoàn 100% giá vé nếu hủy sự kiện.',
        CAST('2026-12-06T03:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.EventFaqs WHERE Id = CAST('dddd0020-0001-4000-8000-000000000049' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0020-0000-4000-8000-000000000020' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.EventFaqs (Id, EventId, Category, Question, Answer, UpdatedAt)
    VALUES (
        CAST('dddd0020-0001-4000-8000-000000000049' AS UNIQUEIDENTIFIER),
        CAST('bbbb0020-0000-4000-8000-000000000020' AS UNIQUEIDENTIFIER),
        N'CheckIn',
        N'Địa điểm nhận Racekit Tây Hồ Half Marathon 2027 ở đâu và có gửi xe qua đêm không?',
        N'Expo phát Racekit đặt tại Phố đi bộ Trịnh Công Sơn vào ngày 09–10/04/2027. Sáng chạy 11/04/2027 khu vực Tây Hồ có các điểm trông giữ xe máy, ô tô từ 03:30 sáng dành riêng cho runner có BIB.',
        CAST('2026-12-06T03:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.EventFaqs WHERE Id = CAST('dddd0020-0002-4000-8000-000000000050' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0020-0000-4000-8000-000000000020' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.EventFaqs (Id, EventId, Category, Question, Answer, UpdatedAt)
    VALUES (
        CAST('dddd0020-0002-4000-8000-000000000050' AS UNIQUEIDENTIFIER),
        CAST('bbbb0020-0000-4000-8000-000000000020' AS UNIQUEIDENTIFIER),
        N'General',
        N'Thời gian giới hạn hoàn thành (Cut-off time) cho cự ly 21.1KM Tây Hồ là bao lâu?',
        N'Cut-off time cho cự ly 21.1KM là 3 giờ 30 phút (xuất phát lúc 05:00 sáng), cự ly 15KM là 2 giờ 30 phút và cự ly 5KM là 1 giờ 15 phút. Trên đường chạy có đầy đủ trạm tiếp nước và hỗ trợ y tế mỗi 2.5km.',
        CAST('2026-12-06T03:00:00' AS DATETIME2)
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.EventFaqs WHERE Id = CAST('dddd0020-0003-4000-8000-000000000051' AS UNIQUEIDENTIFIER)) AND EXISTS (SELECT 1 FROM dbo.Events WHERE Id = CAST('bbbb0020-0000-4000-8000-000000000020' AS UNIQUEIDENTIFIER))
BEGIN
    INSERT INTO dbo.EventFaqs (Id, EventId, Category, Question, Answer, UpdatedAt)
    VALUES (
        CAST('dddd0020-0003-4000-8000-000000000051' AS UNIQUEIDENTIFIER),
        CAST('bbbb0020-0000-4000-8000-000000000020' AS UNIQUEIDENTIFIER),
        N'Invoice',
        N'Câu lạc bộ chạy bộ mua vé nhóm Tây Hồ Half Marathon có được xuất hóa đơn VAT không?',
        N'Có. Các đơn hàng từ 1 vé trở lên đều hỗ trợ xuất hóa đơn VAT điện tử; bạn vui lòng cung cấp mã đơn hàng và thông tin thuế trong vòng 48 giờ sau khi thanh toán thành công.',
        CAST('2026-12-06T03:00:00' AS DATETIME2)
    );
END

COMMIT TRANSACTION;
GO
