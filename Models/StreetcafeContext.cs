using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace RazorPagesMovie.Models;

public partial class StreetcafeContext : DbContext
{
    public StreetcafeContext()
    {
    }

    public StreetcafeContext(DbContextOptions<StreetcafeContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Administrator> Administrators { get; set; }

    public virtual DbSet<Booking> Bookings { get; set; }

    public virtual DbSet<Client> Clients { get; set; }

    public virtual DbSet<Compositionofthedish> Compositionofthedishes { get; set; }

    public virtual DbSet<Cook> Cooks { get; set; }

    public virtual DbSet<Dish> Dishes { get; set; }

    public virtual DbSet<Dishcategory> Dishcategories { get; set; }

    public virtual DbSet<Operationlog> Operationlogs { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<Orderdetail> Orderdetails { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<Table> Tables { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<Waiter> Waiters { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Server=localhost;Database=streetcafe;Username=postgres; Persist Security Info=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Administrator>(entity =>
        {
            entity.HasKey(e => e.AdminId).HasName("pk_4");

            entity.ToTable("administrators");

            entity.HasIndex(e => e.Email, "uq_admin_email").IsUnique();

            entity.HasIndex(e => e.PhoneNumber, "uq_admin_phone").IsUnique();

            entity.Property(e => e.AdminId).HasColumnName("admin_id");
            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .HasColumnName("email");
            entity.Property(e => e.FullName)
                .HasMaxLength(70)
                .HasColumnName("full_name");
            entity.Property(e => e.PhoneNumber)
                .HasMaxLength(15)
                .HasColumnName("phone_number");
        });

        modelBuilder.Entity<Booking>(entity =>
        {
            entity.HasKey(e => e.BookingId).HasName("pk_11");

            entity.ToTable("bookings");

            entity.HasIndex(e => e.ClientId, "idx_bookings_client_id");

            entity.HasIndex(e => e.BookingDatetime, "idx_bookings_datetime");

            entity.HasIndex(e => new { e.TableId, e.BookingDatetime }, "idx_bookings_table_datetime");

            entity.HasIndex(e => new { e.TableId, e.BookingDatetime, e.BookingTime }, "idx_bookings_table_datetime_time");

            entity.HasIndex(e => e.TableId, "idx_bookings_table_id");

            entity.Property(e => e.BookingId).HasColumnName("booking_id");
            entity.Property(e => e.BookingDatetime).HasColumnName("booking_datetime");
            entity.Property(e => e.BookingTime)
                .HasDefaultValueSql("'12:00:00'::time without time zone")
                .HasColumnName("booking_time");
            entity.Property(e => e.ClientId)
                .HasColumnName("client_id");
            entity.Property(e => e.Preferences)
                .HasMaxLength(100)
                .HasColumnName("preferences");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValueSql("'активна'::character varying")
                .HasColumnName("status");
            entity.Property(e => e.TableId)
                .HasColumnName("table_id");

            entity.HasOne(d => d.Client).WithMany(p => p.Bookings)
                .HasForeignKey(d => d.ClientId)
                .HasConstraintName("fk_11");

            entity.HasOne(d => d.Table).WithMany(p => p.Bookings)
                .HasForeignKey(d => d.TableId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_5");
        });

        modelBuilder.Entity<Client>(entity =>
        {
            entity.HasKey(e => e.ClientId).HasName("pk_1");

            entity.ToTable("clients");

            entity.HasIndex(e => e.Email, "uq_client_email").IsUnique();

            entity.HasIndex(e => e.PhoneNumber, "uq_client_phone").IsUnique();

            entity.Property(e => e.ClientId).HasColumnName("client_id");
            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .HasColumnName("email");
            entity.Property(e => e.Name)
                .HasMaxLength(20)
                .HasColumnName("name");
            entity.Property(e => e.PhoneNumber)
                .HasMaxLength(15)
                .HasColumnName("phone_number");
            entity.Property(e => e.RegistrationDate).HasColumnName("registration_date");
        });

        modelBuilder.Entity<Compositionofthedish>(entity =>
        {
            entity.HasKey(e => e.CompositionOfTheDishId).HasName("pk_12");

            entity.ToTable("compositionofthedish");

            entity.HasIndex(e => e.OrderDetailId, "idx_composition_orderdetail_id");

            entity.HasIndex(e => e.ProductId, "idx_composition_product_id");

            entity.Property(e => e.CompositionOfTheDishId).HasColumnName("composition_of_the_dish_id");
            entity.Property(e => e.OrderDetailId).HasColumnName("order_detail_id");
            entity.Property(e => e.ProductId).HasColumnName("product_id");
            entity.Property(e => e.Quantity).HasColumnName("quantity");
            entity.Property(e => e.UnitOfMeasurement)
                .HasMaxLength(25)
                .HasColumnName("unit_of_measurement");

            entity.HasOne(d => d.OrderDetail).WithMany(p => p.Compositionofthedishes)
                .HasForeignKey(d => d.OrderDetailId)
                .HasConstraintName("fk_13");

            entity.HasOne(d => d.Product).WithMany(p => p.Compositionofthedishes)
                .HasForeignKey(d => d.ProductId)
                .HasConstraintName("fk_12");
        });

        modelBuilder.Entity<Cook>(entity =>
        {
            entity.HasKey(e => e.CookId).HasName("pk_3");

            entity.ToTable("cooks");

            entity.HasIndex(e => e.PhoneNumber, "uq_cook_phone").IsUnique();

            entity.Property(e => e.CookId).HasColumnName("cook_id");
            entity.Property(e => e.FullName)
                .HasMaxLength(70)
                .HasColumnName("full_name");
            entity.Property(e => e.PhoneNumber)
                .HasMaxLength(15)
                .HasColumnName("phone_number");
        });

        modelBuilder.Entity<Dish>(entity =>
        {
            entity.HasKey(e => e.DishId).HasName("pk_6");

            entity.ToTable("dishes");

            entity.HasIndex(e => e.IsAvailable, "idx_dishes_available");

            entity.HasIndex(e => e.CategoryId, "idx_dishes_category_id");

            entity.HasIndex(e => e.DishName, "idx_dishes_name");

            entity.HasIndex(e => e.DishName, "uq_dish_name").IsUnique();

            entity.Property(e => e.DishId).HasColumnName("dish_id");
            entity.Property(e => e.CategoryId)
                .HasColumnName("category_id");
            entity.Property(e => e.Composition).HasColumnName("composition");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.DishName)
                .HasMaxLength(30)
                .HasColumnName("dish_name");
            entity.Property(e => e.IsAvailable).HasColumnName("is_available");
            entity.Property(e => e.Price)
                .HasPrecision(8, 2)
                .HasColumnName("price");

            entity.HasOne(d => d.Category).WithMany(p => p.Dishes)
                .HasForeignKey(d => d.CategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_9");
        });

        modelBuilder.Entity<Dishcategory>(entity =>
        {
            entity.HasKey(e => e.CategoryId).HasName("pk_5");

            entity.ToTable("dishcategories");

            entity.HasIndex(e => e.CategoryName, "uq_category_name").IsUnique();

            entity.Property(e => e.CategoryId).HasColumnName("category_id");
            entity.Property(e => e.CategoryName)
                .HasMaxLength(20)
                .HasColumnName("category_name");
            entity.Property(e => e.Type)
                .HasMaxLength(30)
                .HasColumnName("type");
        });

        modelBuilder.Entity<Operationlog>(entity =>
        {
            entity.HasKey(e => e.LogId).HasName("operationlogs_pkey");

            entity.ToTable("operationlogs");

            entity.HasIndex(e => e.PerformedAt, "idx_logs_date");

            entity.HasIndex(e => e.OperationType, "idx_logs_type");

            entity.Property(e => e.LogId).HasColumnName("log_id");
            entity.Property(e => e.NewValue).HasColumnName("new_value");
            entity.Property(e => e.OldValue).HasColumnName("old_value");
            entity.Property(e => e.OperationType)
                .HasMaxLength(50)
                .HasColumnName("operation_type");
            entity.Property(e => e.PerformedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("performed_at");
            entity.Property(e => e.PerformedBy)
                .HasMaxLength(100)
                .HasColumnName("performed_by");
            entity.Property(e => e.RecordId).HasColumnName("record_id");
            entity.Property(e => e.TableName)
                .HasMaxLength(50)
                .HasColumnName("table_name");
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.OrderId).HasName("pk_9");

            entity.ToTable("orders");

            entity.HasIndex(e => e.ClientId, "idx_orders_client_id");

            entity.HasIndex(e => e.CookId, "idx_orders_cook_id");

            entity.HasIndex(e => e.OrderDatetime, "idx_orders_datetime");

            entity.HasIndex(e => e.Status, "idx_orders_status");

            entity.HasIndex(e => new { e.Status, e.OrderDatetime }, "idx_orders_status_datetime");

            entity.HasIndex(e => e.WaiterId, "idx_orders_waiter_id");

            entity.Property(e => e.OrderId).HasColumnName("order_id");
            entity.Property(e => e.ClientId)
                .HasColumnName("client_id");
            entity.Property(e => e.CookId)
                .HasColumnName("cook_id");
            entity.Property(e => e.OrderDatetime).HasColumnName("order_datetime");
            entity.Property(e => e.OrderType)
                .HasMaxLength(20)
                .HasColumnName("order_type");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasColumnName("status");
            entity.Property(e => e.TableId)
                .HasColumnName("table_id");
            entity.Property(e => e.TotalPrice)
                .HasPrecision(8, 2)
                .HasColumnName("total_price");
            entity.Property(e => e.WaiterId)
                .HasColumnName("waiter_id");

            entity.HasOne(d => d.Client).WithMany(p => p.Orders)
                .HasForeignKey(d => d.ClientId)
                .HasConstraintName("fk_6");

            entity.HasOne(d => d.Cook).WithMany(p => p.Orders)
                .HasForeignKey(d => d.CookId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_4");

            entity.HasOne(d => d.Table).WithMany(p => p.Orders)
                .HasForeignKey(d => d.TableId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_8");

            entity.HasOne(d => d.Waiter).WithMany(p => p.Orders)
                .HasForeignKey(d => d.WaiterId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_7");
        });

        modelBuilder.Entity<Orderdetail>(entity =>
        {
            entity.HasKey(e => e.OrderDetailId).HasName("pk_10");

            entity.ToTable("orderdetails");

            entity.HasIndex(e => e.DishId, "idx_orderdetails_dish_id");

            entity.HasIndex(e => e.OrderId, "idx_orderdetails_order_id");

            entity.Property(e => e.OrderDetailId).HasColumnName("order_detail_id");
            entity.Property(e => e.Comment)
                .HasMaxLength(100)
                .HasColumnName("comment");
            entity.Property(e => e.DishId)
                .HasColumnName("dish_id");
            entity.Property(e => e.OrderId)
                .HasColumnName("order_id");
            entity.Property(e => e.Quantity).HasColumnName("quantity");

            entity.HasOne(d => d.Dish).WithMany(p => p.Orderdetails)
                .HasForeignKey(d => d.DishId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_3");

            entity.HasOne(d => d.Order).WithMany(p => p.Orderdetails)
                .HasForeignKey(d => d.OrderId)
                .HasConstraintName("fk_2");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.ProductId).HasName("pk_7");

            entity.ToTable("products");

            entity.HasIndex(e => e.DishId, "idx_products_dish_id");

            entity.Property(e => e.ProductId).HasColumnName("product_id");
            entity.Property(e => e.DishId)
                .HasColumnName("dish_id");
            entity.Property(e => e.ProductName)
                .HasMaxLength(30)
                .HasColumnName("product_name");
            entity.Property(e => e.QuantityAvailable)
                .HasPrecision(6, 2)
                .HasColumnName("quantity_available");
            entity.Property(e => e.QuantityPerDish)
                .HasPrecision(10, 2)
                .HasDefaultValue(100m)
                .HasColumnName("quantity_per_dish");

            entity.HasOne(d => d.Dish).WithMany(p => p.Products)
                .HasForeignKey(d => d.DishId)
                .HasConstraintName("fk_1");
        });

        modelBuilder.Entity<Table>(entity =>
        {
            entity.HasKey(e => e.TableId).HasName("pk_8");

            entity.ToTable("tables");

            entity.Property(e => e.TableId).HasColumnName("table_id");
            entity.Property(e => e.Seats).HasColumnName("seats");
            entity.Property(e => e.Type)
                .HasMaxLength(20)
                .HasColumnName("type");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("pk_users");

            entity.ToTable("users");

            entity.HasIndex(e => e.Login, "users_login_key").IsUnique();

            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.AdminId).HasColumnName("admin_id");
            entity.Property(e => e.ClientId).HasColumnName("client_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.Login)
                .HasMaxLength(50)
                .HasColumnName("login");
            entity.Property(e => e.Password)
                .HasMaxLength(255)
                .HasColumnName("password");
            entity.Property(e => e.Role)
                .HasMaxLength(20)
                .HasColumnName("role");

            entity.HasOne(d => d.Admin).WithMany(p => p.Users)
                .HasForeignKey(d => d.AdminId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_user_admin");

            entity.HasOne(d => d.Client).WithMany(p => p.Users)
                .HasForeignKey(d => d.ClientId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_user_client");
        });

        modelBuilder.Entity<Waiter>(entity =>
        {
            entity.HasKey(e => e.WaiterId).HasName("pk_2");

            entity.ToTable("waiters");

            entity.HasIndex(e => e.PhoneNumber, "uq_waiter_phone").IsUnique();

            entity.Property(e => e.WaiterId).HasColumnName("waiter_id");
            entity.Property(e => e.FullName)
                .HasMaxLength(70)
                .HasColumnName("full_name");
            entity.Property(e => e.PhoneNumber)
                .HasMaxLength(15)
                .HasColumnName("phone_number");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
