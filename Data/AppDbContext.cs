using Microsoft.EntityFrameworkCore;
using quản_lý_sự_kiện.Models.Entities;

namespace quản_lý_sự_kiện.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Event> Events => Set<Event>();
    public DbSet<TicketType> TicketTypes => Set<TicketType>();
    public DbSet<Voucher> Vouchers => Set<Voucher>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<Ticket> Tickets => Set<Ticket>();
    public DbSet<EventFaq> EventFaqs => Set<EventFaq>();
    public DbSet<SupportTicket> SupportTickets => Set<SupportTicket>();
    public DbSet<PaymentTransaction> PaymentTransactions => Set<PaymentTransaction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // 1. Users
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("Users", t =>
            {
                t.HasCheckConstraint("CK_Users_Role", "[Role] IN ('Attendee', 'Organizer', 'Admin')");
            });

            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasDefaultValueSql("NEWID()");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");

            entity.HasIndex(e => e.Email).IsUnique();
        });

        // 2. Events
        modelBuilder.Entity<Event>(entity =>
        {
            entity.ToTable("Events", t =>
            {
                t.HasCheckConstraint("CK_Events_Status", "[Status] IN ('Draft', 'Pending', 'Published', 'Rejected', 'Cancelled')");
                t.HasCheckConstraint("CK_Events_TimeRange", "[EndTime] > [StartTime]");
            });

            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasDefaultValueSql("NEWID()");
            entity.Property(e => e.Status).HasDefaultValue(EventStatuses.Pending);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");

            entity.HasIndex(e => e.Slug).IsUnique();
            entity.HasIndex(e => new { e.Status, e.City, e.StartTime })
                .HasDatabaseName("IX_Events_Status_City_StartTime");

            entity.HasOne(e => e.Organizer)
                .WithMany(u => u.OrganizedEvents)
                .HasForeignKey(e => e.OrganizerId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // 3. TicketTypes
        modelBuilder.Entity<TicketType>(entity =>
        {
            entity.ToTable("TicketTypes", t =>
            {
                t.HasCheckConstraint("CK_TicketTypes_Price", "[Price] >= 0");
                t.HasCheckConstraint("CK_TicketTypes_TotalQuantity", "[TotalQuantity] > 0");
                t.HasCheckConstraint("CK_TicketTypes_SoldQuantity", "[SoldQuantity] >= 0");
                t.HasCheckConstraint("CK_TicketTypes_ReservedQuantity", "[ReservedQuantity] >= 0");
                t.HasCheckConstraint("CK_TicketTypes_Stock", "[SoldQuantity] + [ReservedQuantity] <= [TotalQuantity]");
                t.HasCheckConstraint("CK_TicketTypes_SaleTime", "[SaleEndTime] >= [SaleStartTime]");
            });

            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasDefaultValueSql("NEWID()");
            entity.Property(e => e.Price).HasPrecision(18, 2);
            entity.Property(e => e.SoldQuantity).HasDefaultValue(0);
            entity.Property(e => e.ReservedQuantity).HasDefaultValue(0);

            entity.HasOne(e => e.Event)
                .WithMany(ev => ev.TicketTypes)
                .HasForeignKey(e => e.EventId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // 4. Vouchers
        modelBuilder.Entity<Voucher>(entity =>
        {
            entity.ToTable("Vouchers", t =>
            {
                t.HasCheckConstraint("CK_Vouchers_DiscountType", "[DiscountType] IN ('Percent', 'FixedAmount')");
                t.HasCheckConstraint("CK_Vouchers_DiscountValue", "[DiscountValue] > 0");
                t.HasCheckConstraint("CK_Vouchers_MaxUsage", "[MaxUsage] > 0");
                t.HasCheckConstraint("CK_Vouchers_Usage", "[UsedCount] >= 0 AND [UsedCount] <= [MaxUsage]");
                t.HasCheckConstraint("CK_Vouchers_ValidRange", "[ValidTo] > [ValidFrom]");
                t.HasCheckConstraint("CK_Vouchers_PercentMax", "[DiscountType] <> 'Percent' OR [DiscountValue] <= 100");
            });

            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasDefaultValueSql("NEWID()");
            entity.Property(e => e.DiscountValue).HasPrecision(18, 2);
            entity.Property(e => e.UsedCount).HasDefaultValue(0);
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasIndex(e => e.Code).IsUnique();

            entity.HasOne(e => e.Event)
                .WithMany(ev => ev.Vouchers)
                .HasForeignKey(e => e.EventId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // 5. Orders
        modelBuilder.Entity<Order>(entity =>
        {
            entity.ToTable("Orders", t =>
            {
                t.HasCheckConstraint("CK_Orders_Status", "[Status] IN ('Pending', 'Paid', 'Expired', 'Cancelled', 'Refunded')");
                t.HasCheckConstraint("CK_Orders_Amounts", "[SubTotal] >= 0 AND [DiscountAmount] >= 0 AND [TotalAmount] >= 0");
            });

            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasDefaultValueSql("NEWID()");
            entity.Property(e => e.SubTotal).HasPrecision(18, 2);
            entity.Property(e => e.DiscountAmount).HasPrecision(18, 2).HasDefaultValue(0m);
            entity.Property(e => e.TotalAmount).HasPrecision(18, 2);
            entity.Property(e => e.Status).HasDefaultValue(OrderStatuses.Pending);
            entity.Property(e => e.RowVersion).IsRowVersion();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");

            entity.HasIndex(e => e.OrderCode).IsUnique();
            entity.HasIndex(e => new { e.UserId, e.CreatedAt })
                .IsDescending(false, true)
                .HasDatabaseName("IX_Orders_UserId_CreatedAt");
            entity.HasIndex(e => new { e.Status, e.ExpiresAt })
                .HasDatabaseName("IX_Orders_Status_ExpiresAt");
            entity.HasIndex(e => e.PaymentTransactionId)
                .IsUnique()
                .HasFilter("[PaymentTransactionId] IS NOT NULL")
                .HasDatabaseName("UX_Orders_PaymentTransactionId");

            entity.HasOne(e => e.User)
                .WithMany(u => u.Orders)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Event)
                .WithMany(ev => ev.Orders)
                .HasForeignKey(e => e.EventId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Voucher)
                .WithMany(v => v.Orders)
                .HasForeignKey(e => e.VoucherId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // 6. OrderItems
        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.ToTable("OrderItems", t =>
            {
                t.HasCheckConstraint("CK_OrderItems_Quantity", "[Quantity] > 0");
            });

            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasDefaultValueSql("NEWID()");
            entity.Property(e => e.UnitPrice).HasPrecision(18, 2);

            entity.HasOne(e => e.Order)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(e => e.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.TicketType)
                .WithMany(tt => tt.OrderItems)
                .HasForeignKey(e => e.TicketTypeId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // 7. Tickets
        modelBuilder.Entity<Ticket>(entity =>
        {
            entity.ToTable("Tickets");

            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasDefaultValueSql("NEWID()");
            entity.Property(e => e.IsCheckedIn).HasDefaultValue(false);

            entity.HasIndex(e => e.TicketCode)
                .IsUnique()
                .HasDatabaseName("IX_Tickets_TicketCode");
            entity.HasIndex(e => e.OrderId)
                .HasDatabaseName("IX_Tickets_OrderId");

            entity.HasOne(e => e.Order)
                .WithMany(o => o.Tickets)
                .HasForeignKey(e => e.OrderId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.TicketType)
                .WithMany(tt => tt.Tickets)
                .HasForeignKey(e => e.TicketTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.CheckedInByUser)
                .WithMany(u => u.CheckedInTickets)
                .HasForeignKey(e => e.CheckedInBy)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // 8. EventFaqs
        modelBuilder.Entity<EventFaq>(entity =>
        {
            entity.ToTable("EventFaqs");

            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasDefaultValueSql("NEWID()");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");

            entity.HasOne(e => e.Event)
                .WithMany(ev => ev.Faqs)
                .HasForeignKey(e => e.EventId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // 9. SupportTickets
        modelBuilder.Entity<SupportTicket>(entity =>
        {
            entity.ToTable("SupportTickets", t =>
            {
                t.HasCheckConstraint("CK_SupportTickets_Status", "[Status] IN ('Open', 'InProgress', 'Resolved', 'Closed')");
            });

            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasDefaultValueSql("NEWID()");
            entity.Property(e => e.Status).HasDefaultValue(SupportTicketStatuses.Open);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");

            entity.HasIndex(e => e.TicketNumber).IsUnique();

            entity.HasOne(e => e.User)
                .WithMany(u => u.SupportTickets)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // 10. PaymentTransactions
        modelBuilder.Entity<PaymentTransaction>(entity =>
        {
            entity.ToTable("PaymentTransactions", t =>
            {
                t.HasCheckConstraint("CK_PaymentTransactions_Status", "[Status] IN ('Initiated', 'Success', 'Failed')");
            });

            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasDefaultValueSql("NEWID()");
            entity.Property(e => e.Amount).HasPrecision(18, 2);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");

            entity.HasOne(e => e.Order)
                .WithMany(o => o.PaymentTransactions)
                .HasForeignKey(e => e.OrderId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
