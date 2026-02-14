using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace EducationDE.Models;

public partial class DAvajnoDbDbDemoconnectionFdbContext : DbContext
{
    public DAvajnoDbDbDemoconnectionFdbContext()
    {
    }

    public DAvajnoDbDbDemoconnectionFdbContext(DbContextOptions<DAvajnoDbDbDemoconnectionFdbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Address> Addresses { get; set; }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<Manufacturer> Manufacturers { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<OrderItem> OrderItems { get; set; }

    public virtual DbSet<OrderStatus> OrderStatuses { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<ProductStock> ProductStocks { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Supplier> Suppliers { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseFirebird("User=sysdba;Password=1;Database=D:\\avajno\\DB\\db\\DEMOCONNECTION.FDB;DataSource=localhost;Port=3050;Dialect=3;Charset=UTF8;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Address>(entity =>
        {
            entity.HasKey(e => e.AddressId).HasName("RDB$PRIMARY55");

            entity.ToTable("ADDRESS");

            entity.HasIndex(e => e.AddressId, "RDB$PRIMARY55").IsUnique();

            entity.Property(e => e.AddressId).HasColumnName("ADDRESS_ID");
            entity.Property(e => e.AddressName)
                .HasMaxLength(255)
                .HasColumnName("ADDRESS_NAME");
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.CategoryId).HasName("RDB$PRIMARY35");

            entity.ToTable("CATEGORY");

            entity.HasIndex(e => e.CategoryName, "RDB$36").IsUnique();

            entity.HasIndex(e => e.CategoryId, "RDB$PRIMARY35").IsUnique();

            entity.Property(e => e.CategoryId).HasColumnName("CATEGORY_ID");
            entity.Property(e => e.CategoryName)
                .HasMaxLength(100)
                .HasColumnName("CATEGORY_NAME");
        });

        modelBuilder.Entity<Manufacturer>(entity =>
        {
            entity.HasKey(e => e.ManufacturerId).HasName("RDB$PRIMARY37");

            entity.ToTable("MANUFACTURER");

            entity.HasIndex(e => e.ManufacturerName, "RDB$38").IsUnique();

            entity.HasIndex(e => e.ManufacturerId, "RDB$PRIMARY37").IsUnique();

            entity.Property(e => e.ManufacturerId).HasColumnName("MANUFACTURER_ID");
            entity.Property(e => e.ManufacturerName)
                .HasMaxLength(100)
                .HasColumnName("MANUFACTURER_NAME");
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.OrderId).HasName("RDB$PRIMARY56");

            entity.ToTable("ORDERS");

            entity.HasIndex(e => e.OrderCode, "RDB$57").IsUnique();

            entity.HasIndex(e => e.UserId, "RDB$FOREIGN58");

            entity.HasIndex(e => e.StatusId, "RDB$FOREIGN59");

            entity.HasIndex(e => e.AddressId, "RDB$FOREIGN60");

            entity.HasIndex(e => e.OrderId, "RDB$PRIMARY56").IsUnique();

            entity.Property(e => e.OrderId).HasColumnName("ORDER_ID");
            entity.Property(e => e.AddressId).HasColumnName("ADDRESS_ID");
            entity.Property(e => e.IssueDate)
                .HasColumnType("DATE")
                .HasColumnName("ISSUE_DATE");
            entity.Property(e => e.OrderCode)
                .HasMaxLength(20)
                .HasColumnName("ORDER_CODE");
            entity.Property(e => e.OrderDate)
                .HasColumnType("DATE")
                .HasColumnName("ORDER_DATE");
            entity.Property(e => e.StatusId).HasColumnName("STATUS_ID");
            entity.Property(e => e.UserId).HasColumnName("USER_ID");

            entity.HasOne(d => d.Address).WithMany(p => p.Orders)
                .HasForeignKey(d => d.AddressId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("INTEG_126");

            entity.HasOne(d => d.Status).WithMany(p => p.Orders)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("INTEG_125");

            entity.HasOne(d => d.User).WithMany(p => p.Orders)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("INTEG_124");
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.HasKey(e => e.OrderItemId).HasName("RDB$PRIMARY61");

            entity.ToTable("ORDER_ITEM");

            entity.HasIndex(e => e.OrderId, "RDB$FOREIGN62");

            entity.HasIndex(e => e.ProductId, "RDB$FOREIGN63");

            entity.HasIndex(e => e.OrderItemId, "RDB$PRIMARY61").IsUnique();

            entity.Property(e => e.OrderItemId).HasColumnName("ORDER_ITEM_ID");
            entity.Property(e => e.OrderId).HasColumnName("ORDER_ID");
            entity.Property(e => e.PriceAtMoment)
                .HasColumnType("DECIMAL(10,2)")
                .HasColumnName("PRICE_AT_MOMENT");
            entity.Property(e => e.ProductId).HasColumnName("PRODUCT_ID");
            entity.Property(e => e.Quantity).HasColumnName("QUANTITY");

            entity.HasOne(d => d.Order).WithMany(p => p.OrderItems)
                .HasForeignKey(d => d.OrderId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("INTEG_133");

            entity.HasOne(d => d.Product).WithMany(p => p.OrderItems)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("INTEG_134");
        });

        modelBuilder.Entity<OrderStatus>(entity =>
        {
            entity.HasKey(e => e.StatusId).HasName("RDB$PRIMARY53");

            entity.ToTable("ORDER_STATUS");

            entity.HasIndex(e => e.StatusName, "RDB$54").IsUnique();

            entity.HasIndex(e => e.StatusId, "RDB$PRIMARY53").IsUnique();

            entity.Property(e => e.StatusId).HasColumnName("STATUS_ID");
            entity.Property(e => e.StatusName)
                .HasMaxLength(50)
                .HasColumnName("STATUS_NAME");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.ProductId).HasName("RDB$PRIMARY41");

            entity.ToTable("PRODUCT");

            entity.HasIndex(e => e.ProductArticle, "RDB$42").IsUnique();

            entity.HasIndex(e => e.CategoryId, "RDB$FOREIGN43");

            entity.HasIndex(e => e.ManufacturerId, "RDB$FOREIGN44");

            entity.HasIndex(e => e.SupplierId, "RDB$FOREIGN45");

            entity.HasIndex(e => e.ProductId, "RDB$PRIMARY41").IsUnique();

            entity.Property(e => e.ProductId).HasColumnName("PRODUCT_ID");
            entity.Property(e => e.CategoryId).HasColumnName("CATEGORY_ID");
            entity.Property(e => e.Description)
                .HasMaxLength(500)
                .HasColumnName("DESCRIPTION");
            entity.Property(e => e.ManufacturerId).HasColumnName("MANUFACTURER_ID");
            entity.Property(e => e.PhotoPath)
                .HasMaxLength(255)
                .HasColumnName("PHOTO_PATH");
            entity.Property(e => e.Price)
                .HasColumnType("DECIMAL(10,2)")
                .HasColumnName("PRICE");
            entity.Property(e => e.ProductArticle)
                .HasMaxLength(20)
                .HasColumnName("PRODUCT_ARTICLE");
            entity.Property(e => e.ProductName)
                .HasMaxLength(150)
                .HasColumnName("PRODUCT_NAME");
            entity.Property(e => e.SupplierId).HasColumnName("SUPPLIER_ID");
            entity.Property(e => e.Unit)
                .HasMaxLength(20)
                .HasColumnName("UNIT");

            entity.HasOne(d => d.Category).WithMany(p => p.Products)
                .HasForeignKey(d => d.CategoryId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("INTEG_94");

            entity.HasOne(d => d.Manufacturer).WithMany(p => p.Products)
                .HasForeignKey(d => d.ManufacturerId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("INTEG_95");

            entity.HasOne(d => d.Supplier).WithMany(p => p.Products)
                .HasForeignKey(d => d.SupplierId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("INTEG_96");
        });

        modelBuilder.Entity<ProductStock>(entity =>
        {
            entity.HasKey(e => e.ProductId).HasName("RDB$PRIMARY46");

            entity.ToTable("PRODUCT_STOCK");

            entity.HasIndex(e => e.ProductId, "RDB$FOREIGN47");

            entity.HasIndex(e => e.ProductId, "RDB$PRIMARY46").IsUnique();

            entity.Property(e => e.ProductId).HasColumnName("PRODUCT_ID");
            entity.Property(e => e.Quantity).HasColumnName("QUANTITY");

            entity.HasOne(d => d.Product).WithOne(p => p.ProductStock)
                .HasForeignKey<ProductStock>(d => d.ProductId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("INTEG_101");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("RDB$PRIMARY48");

            entity.ToTable("ROLE");

            entity.HasIndex(e => e.RoleName, "RDB$49").IsUnique();

            entity.HasIndex(e => e.RoleId, "RDB$PRIMARY48").IsUnique();

            entity.Property(e => e.RoleId).HasColumnName("ROLE_ID");
            entity.Property(e => e.RoleName)
                .HasMaxLength(50)
                .HasColumnName("ROLE_NAME");
        });

        modelBuilder.Entity<Supplier>(entity =>
        {
            entity.HasKey(e => e.SupplierId).HasName("RDB$PRIMARY39");

            entity.ToTable("SUPPLIER");

            entity.HasIndex(e => e.SupplierName, "RDB$40").IsUnique();

            entity.HasIndex(e => e.SupplierId, "RDB$PRIMARY39").IsUnique();

            entity.Property(e => e.SupplierId).HasColumnName("SUPPLIER_ID");
            entity.Property(e => e.SupplierName)
                .HasMaxLength(150)
                .HasColumnName("SUPPLIER_NAME");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("RDB$PRIMARY50");

            entity.ToTable("USERS");

            entity.HasIndex(e => e.Login, "RDB$51").IsUnique();

            entity.HasIndex(e => e.RoleId, "RDB$FOREIGN52");

            entity.HasIndex(e => e.UserId, "RDB$PRIMARY50").IsUnique();

            entity.Property(e => e.UserId).HasColumnName("USER_ID");
            entity.Property(e => e.FirstName)
                .HasMaxLength(100)
                .HasColumnName("FIRST_NAME");
            entity.Property(e => e.LastName)
                .HasMaxLength(100)
                .HasColumnName("LAST_NAME");
            entity.Property(e => e.Login)
                .HasMaxLength(50)
                .HasColumnName("LOGIN");
            entity.Property(e => e.MiddleName)
                .HasMaxLength(100)
                .HasColumnName("MIDDLE_NAME");
            entity.Property(e => e.PasswordHash)
                .HasMaxLength(255)
                .HasColumnName("PASSWORD_HASH");
            entity.Property(e => e.RoleId).HasColumnName("ROLE_ID");

            entity.HasOne(d => d.Role).WithMany(p => p.Users)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("INTEG_112");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
