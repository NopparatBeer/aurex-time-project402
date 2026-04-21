using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace _66050180NopparatSawatuea.Models.db;

public partial class Csi402Context : DbContext
{
    public Csi402Context()
    {
    }

    public Csi402Context(DbContextOptions<Csi402Context> options)
        : base(options)
    {
    }

    public virtual DbSet<User> Users { get; set; }
    public virtual DbSet<Product> Products { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Promotion> Promotions { get; set; }
    public DbSet<Cart> Carts { get; set; }
    public DbSet<UserCoupon> UserCoupons { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    public virtual DbSet<Labstudent> Labstudents { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseMySql(
            "server=localhost;port=3306;database=csi402;user=root;password=beer18102546",
            new MySqlServerVersion(new Version(8, 0, 36))
        );

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_general_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId);

            entity.ToTable("user");

            entity.HasIndex(e => e.Username).IsUnique();

            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.Birthdate).HasColumnName("birthdate");

            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .HasColumnName("email");

            entity.Property(e => e.Address)
                .HasMaxLength(255)
                .HasColumnName("address");

            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");

            entity.Property(e => e.Pass)
                .HasMaxLength(255)
                .HasColumnName("pass");

            entity.Property(e => e.Role)
                .HasColumnType("enum('super_admin','admin','user')")
                .HasColumnName("role");

            entity.Property(e => e.Surname)
                .HasMaxLength(50)
                .HasColumnName("surname");

            entity.Property(e => e.Username)
                .HasMaxLength(50)
                .HasColumnName("username");

            entity.Property(e => e.Avatar)
                .HasMaxLength(255)
                .HasColumnName("avatar");
        });

        modelBuilder.Entity<Labstudent>(entity =>
        {
            entity.HasKey(e => e.StdId);

            entity.ToTable("labstudent");

            entity.Property(e => e.StdId)
                .HasMaxLength(10)
                .HasColumnName("StdID");

            entity.Property(e => e.StdPassword)
                .HasMaxLength(30)
                .HasColumnName("StdPASSWORD");

            entity.Property(e => e.StdName)
                .HasMaxLength(50)
                .HasColumnName("StdName");

            entity.Property(e => e.StdLastname)
                .HasMaxLength(100)
                .HasColumnName("StdLastname");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.ProductId);

            entity.ToTable("products");

            entity.Property(e => e.ProductName).HasMaxLength(200);
            entity.Property(e => e.Brand).HasMaxLength(100);
            entity.Property(e => e.Price).HasColumnType("decimal(10,2)");
            entity.Property(e => e.Description).HasColumnType("text");
            entity.Property(e => e.Image).HasMaxLength(255);
            entity.Property(e => e.Status).HasMaxLength(20);

            entity.HasOne(d => d.Category)
                .WithMany(p => p.Products)
                .HasForeignKey(d => d.CategoryId);

            entity.HasOne(d => d.Promotion)
                .WithMany(p => p.Products)
                .HasForeignKey(d => d.PromotionId);
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.CategoryId);

            entity.ToTable("categories");

            entity.Property(e => e.CategoryId)
                .HasColumnName("CategoryId");

            entity.Property(e => e.CategoryName)
                .HasMaxLength(100)
                .HasColumnName("CategoryName");

            entity.Property(e => e.Description)
                .HasColumnType("text")
                .HasColumnName("Description");

            entity.Property(e => e.ImageUrl)
                .HasMaxLength(255)
                .HasColumnName("ImageUrl");

            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasColumnName("Status");

            entity.Property(e => e.CreatedAt)
                .HasColumnType("datetime")
                .HasColumnName("CreatedAt");
        });

        modelBuilder.Entity<Promotion>(entity =>
        {
            entity.HasKey(e => e.PromotionId);

            entity.ToTable("promotions");

            entity.Property(e => e.PromotionName)
                .HasMaxLength(255);

            entity.Property(e => e.DiscountType)
                .HasMaxLength(20);

            entity.Property(e => e.PromoCode)
                .HasMaxLength(50);
        });

        modelBuilder.Entity<Cart>(entity =>
        {
            entity.ToTable("cart");

            entity.HasKey(e => e.CartId);

            entity.Property(e => e.CartId)
                .HasColumnName("CartId");

            entity.Property(e => e.UserId)
                .HasColumnName("user_id");

            entity.Property(e => e.ProductId)
                .HasColumnName("ProductId");

            entity.Property(e => e.Quantity)
                .HasDefaultValue(1);

            entity.Property(e => e.PromotionId)
                .HasColumnName("PromotionId");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(d => d.Product)
                .WithMany(p => p.Carts)
                .HasForeignKey(d => d.ProductId);

            entity.HasOne(d => d.User)
                .WithMany(p => p.Carts)
                .HasForeignKey(d => d.UserId);

            entity.HasOne(d => d.Promotion)
                .WithMany(p => p.Carts)
                .HasForeignKey(d => d.PromotionId);
        });

        modelBuilder.Entity<UserCoupon>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.ToTable("usercoupon");

            entity.Property(e => e.Id)
                .HasColumnName("Id");

            entity.Property(e => e.UserId)
                .HasColumnName("user_id");

            entity.Property(e => e.PromotionId)
                .HasColumnName("PromotionId");

            entity.Property(e => e.IsUsed)
                .HasColumnName("IsUsed");

            entity.Property(e => e.CreatedAt)
                .HasColumnType("datetime")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(d => d.User)
                .WithMany()
                .HasForeignKey(d => d.UserId);

            entity.HasOne(d => d.Promotion)
                .WithMany()
                .HasForeignKey(d => d.PromotionId);
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.OrderId);

            entity.ToTable("orders");

            entity.Property(e => e.OrderId)
                .HasColumnName("OrderId");

            entity.Property(e => e.user_id)
                .HasColumnName("user_id");

            entity.Property(e => e.Total)
                .HasColumnType("decimal(10,2)");

            entity.Property(e => e.PromotionDiscount)
                .HasColumnType("decimal(10,2)")
                .HasDefaultValue(0);

            entity.Property(e => e.CouponDiscount)
                .HasColumnType("decimal(10,2)")
                .HasDefaultValue(0);

            entity.Property(e => e.CustomerName)
                .HasMaxLength(150);

            entity.Property(e => e.Phone)
                .HasMaxLength(20);

            entity.Property(e => e.Address)
                .HasColumnType("text");

            entity.Property(e => e.PaymentMethod)
                .HasMaxLength(50);

            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasDefaultValue("Pending");

            entity.Property(e => e.CreatedAt)
                .HasColumnType("datetime")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(d => d.User)
                .WithMany()
                .HasForeignKey(d => d.user_id);
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.HasKey(e => e.OrderItemId);

            entity.ToTable("order_items");

            entity.Property(e => e.OrderItemId)
                .HasColumnName("OrderItemId");

            entity.Property(e => e.OrderId)
                .HasColumnName("OrderId");

            entity.Property(e => e.ProductId)
                .HasColumnName("ProductId");

            entity.Property(e => e.Price)
                .HasColumnType("decimal(10,2)");

            entity.Property(e => e.Quantity);

            entity.HasOne(d => d.Order)
                .WithMany(p => p.OrderItems)
                .HasForeignKey(d => d.OrderId);

            entity.HasOne(d => d.Product)
                .WithMany()
                .HasForeignKey(d => d.ProductId);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}