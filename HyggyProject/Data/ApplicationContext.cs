using HyggyProject.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HyggyProject.Data
{
    public class ApplicationContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationContext(DbContextOptions<ApplicationContext> options) : base(options) { }

        public DbSet<Product> Products => Set<Product>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<ProductCharacteristic> ProductCharacteristics => Set<ProductCharacteristic>();
        public DbSet<ProductImage> ProductImages => Set<ProductImage>();
        public DbSet<Favorite> Favorites => Set<Favorite>();
        public DbSet<Review> Reviews => Set<Review>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();
        public DbSet<Warehouse> Warehouses => Set<Warehouse>();
        public DbSet<StoreLocation> Stores => Set<StoreLocation>();
        public DbSet<Employee> Employees => Set<Employee>();
        public DbSet<BlogPost> BlogPosts => Set<BlogPost>();
        public DbSet<BlogKeyword> BlogKeywords => Set<BlogKeyword>();
        public DbSet<BlogContentBlock> BlogContentBlocks => Set<BlogContentBlock>();
        public DbSet<BlogContentImage> BlogContentImages => Set<BlogContentImage>();
        public DbSet<StockItem> StockItems => Set<StockItem>();
        public DbSet<SupplyRecord> Supplies => Set<SupplyRecord>();
        public DbSet<SupplyItem> SupplyItems => Set<SupplyItem>();
        public DbSet<TransferRecord> Transfers => Set<TransferRecord>();
        public DbSet<TransferItem> TransferItems => Set<TransferItem>();
        public DbSet<WriteOffRecord> WriteOffs => Set<WriteOffRecord>();
        public DbSet<WriteOffItem> WriteOffItems => Set<WriteOffItem>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Product>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.Price).HasPrecision(18, 2);
                entity.Property(x => x.OldPrice).HasPrecision(18, 2);

                entity.HasIndex(x => x.Article).IsUnique();
                entity.HasIndex(x => x.Slug).IsUnique();

                entity.HasOne(x => x.Category)
                    .WithMany(x => x.Products)
                    .HasForeignKey(x => x.CategoryId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(x => x.Characteristics)
                    .WithOne(x => x.Product)
                    .HasForeignKey(x => x.ProductId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(x => x.Images)
                    .WithOne(x => x.Product)
                    .HasForeignKey(x => x.ProductId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(x => x.Reviews)
                    .WithOne(x => x.Product)
                    .HasForeignKey(x => x.ProductId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<ProductCharacteristic>()
                .HasIndex(x => new { x.ProductId, x.SortOrder });

            builder.Entity<ProductImage>()
                .HasIndex(x => new { x.ProductId, x.SortOrder });

            builder.Entity<Review>()
                .HasIndex(x => new { x.ProductId, x.CreatedAt });

            builder.Entity<Category>()
                .HasIndex(x => x.Slug)
                .IsUnique();

            builder.Entity<Favorite>(entity =>
            {
                entity.HasKey(x => new { x.UserId, x.ProductId });

                entity.HasOne(x => x.User)
                    .WithMany(x => x.Favorites)
                    .HasForeignKey(x => x.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(x => x.Product)
                    .WithMany(x => x.Favorites)
                    .HasForeignKey(x => x.ProductId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<Order>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.TotalAmount).HasPrecision(18, 2);
                entity.Property(x => x.Status).HasMaxLength(64);

                entity.OwnsOne(x => x.Details, details =>
                {
                    details.OwnsOne(x => x.Address);
                    details.OwnsOne(x => x.Delivery);
                    details.OwnsOne(x => x.Payment);
                });

                entity.HasOne(x => x.User)
                    .WithMany(x => x.Orders)
                    .HasForeignKey(x => x.UserId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasMany(x => x.Items)
                    .WithOne(x => x.Order)
                    .HasForeignKey(x => x.OrderId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<Order>()
                .HasIndex(x => x.CreatedAt);

            builder.Entity<OrderItem>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.ProductName).HasMaxLength(256);
                entity.Property(x => x.Brand).HasMaxLength(128);
                entity.Property(x => x.Category).HasMaxLength(128);
                entity.Property(x => x.Warehouse).HasMaxLength(256);
                entity.Property(x => x.UnitPrice).HasPrecision(18, 2);
                entity.Property(x => x.LineAmount).HasPrecision(18, 2);
                entity.Property(x => x.CostPrice).HasPrecision(18, 2);

                entity.HasOne(x => x.Product)
                    .WithMany()
                    .HasForeignKey(x => x.ProductId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            builder.Entity<OrderItem>()
                .HasIndex(x => x.OrderId);

            builder.Entity<Warehouse>(entity =>
            {
                entity.HasKey(x => x.Id);
                entity.Property(x => x.Name).HasMaxLength(256);
                entity.Property(x => x.Address).HasMaxLength(512);
                entity.HasIndex(x => x.Name).IsUnique();
            });

            builder.Entity<StoreLocation>(entity =>
            {
                entity.HasKey(x => x.Id);
                entity.Property(x => x.Name).HasMaxLength(256);
                entity.Property(x => x.City).HasMaxLength(128);
                entity.Property(x => x.Address).HasMaxLength(512);
                entity.Property(x => x.Warehouse).HasMaxLength(256);
                entity.Property(x => x.Image).HasMaxLength(1024);

                entity.OwnsOne(x => x.Schedule, schedule =>
                {
                    schedule.OwnsOne(x => x.Mon);
                    schedule.OwnsOne(x => x.Tue);
                    schedule.OwnsOne(x => x.Wed);
                    schedule.OwnsOne(x => x.Thu);
                    schedule.OwnsOne(x => x.Fri);
                    schedule.OwnsOne(x => x.Sat);
                    schedule.OwnsOne(x => x.Sun);
                });
            });

            builder.Entity<Employee>(entity =>
            {
                entity.HasKey(x => x.Id);
                entity.Property(x => x.Name).HasMaxLength(256);
                entity.Property(x => x.Login).HasMaxLength(256);
                entity.Property(x => x.Pin).HasMaxLength(64);
                entity.Property(x => x.Position).HasMaxLength(128);
                entity.Property(x => x.Store).HasMaxLength(256);
                entity.Property(x => x.Phone).HasMaxLength(64);
                entity.Property(x => x.LastLogin).HasMaxLength(128);
                entity.HasIndex(x => x.Login).IsUnique();
            });

            builder.Entity<BlogPost>(entity =>
            {
                entity.HasKey(x => x.Id);
                entity.Property(x => x.Title).HasMaxLength(512);
                entity.Property(x => x.MainCategory).HasMaxLength(128);
                entity.Property(x => x.CoverImage).HasMaxLength(2048);

                entity.HasMany(x => x.Keywords)
                    .WithOne(x => x.BlogPost)
                    .HasForeignKey(x => x.BlogPostId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(x => x.Content)
                    .WithOne(x => x.BlogPost)
                    .HasForeignKey(x => x.BlogPostId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<BlogKeyword>(entity =>
            {
                entity.HasKey(x => x.Id);
                entity.Property(x => x.Value).HasMaxLength(256);
                entity.HasIndex(x => new { x.BlogPostId, x.SortOrder });
            });

            builder.Entity<BlogContentBlock>(entity =>
            {
                entity.HasKey(x => x.Id);
                entity.Property(x => x.Type).HasMaxLength(64);
                entity.Property(x => x.Value).HasColumnType("nvarchar(max)");
                entity.HasIndex(x => new { x.BlogPostId, x.SortOrder });

                entity.HasMany(x => x.Images)
                    .WithOne(x => x.BlogContentBlock)
                    .HasForeignKey(x => x.BlogContentBlockId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<BlogContentImage>(entity =>
            {
                entity.HasKey(x => x.Id);
                entity.Property(x => x.Url).HasColumnType("nvarchar(max)");
                entity.HasIndex(x => new { x.BlogContentBlockId, x.SortOrder });
            });

            builder.Entity<StockItem>(entity =>
            {
                entity.HasKey(x => x.Id);
                entity.Property(x => x.Name).HasMaxLength(256);
                entity.Property(x => x.Category).HasMaxLength(128);
                entity.Property(x => x.Warehouse).HasMaxLength(256);
                entity.Property(x => x.Quantity).HasPrecision(18, 2);
                entity.Property(x => x.CostPrice).HasPrecision(18, 2);
                entity.Property(x => x.MinimumLimit).HasPrecision(18, 2);
                entity.HasIndex(x => new { x.ProductId, x.Warehouse });

                entity.HasOne(x => x.Product)
                    .WithMany()
                    .HasForeignKey(x => x.ProductId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            builder.Entity<SupplyRecord>(entity =>
            {
                entity.HasKey(x => x.Id);
                entity.Property(x => x.Supplier).HasMaxLength(256);
                entity.Property(x => x.Warehouse).HasMaxLength(256);
                entity.Property(x => x.Comment).HasColumnType("nvarchar(max)");
                entity.Property(x => x.Status).HasMaxLength(128);
                entity.Property(x => x.Amount).HasPrecision(18, 2);
                entity.Property(x => x.ProductName).HasColumnType("nvarchar(max)");

                entity.HasMany(x => x.Items)
                    .WithOne(x => x.SupplyRecord)
                    .HasForeignKey(x => x.SupplyRecordId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<SupplyItem>(entity =>
            {
                entity.HasKey(x => x.Id);
                entity.Property(x => x.ProductName).HasMaxLength(256);
                entity.Property(x => x.Packaging).HasMaxLength(64);
                entity.Property(x => x.Quantity).HasPrecision(18, 2);
                entity.Property(x => x.UnitPrice).HasPrecision(18, 2);
                entity.Property(x => x.AmountWithoutTax).HasPrecision(18, 2);
                entity.Property(x => x.Tax).HasPrecision(18, 2);
                entity.Property(x => x.TotalAmount).HasPrecision(18, 2);

                entity.HasOne(x => x.Product)
                    .WithMany()
                    .HasForeignKey(x => x.ProductId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            builder.Entity<TransferRecord>(entity =>
            {
                entity.HasKey(x => x.Id);
                entity.Property(x => x.WarehouseFrom).HasMaxLength(256);
                entity.Property(x => x.WarehouseTo).HasMaxLength(256);
                entity.Property(x => x.Comment).HasColumnType("nvarchar(max)");
                entity.Property(x => x.Employee).HasMaxLength(256);
                entity.Property(x => x.Amount).HasPrecision(18, 2);
                entity.Property(x => x.ProductName).HasColumnType("nvarchar(max)");

                entity.HasMany(x => x.Items)
                    .WithOne(x => x.TransferRecord)
                    .HasForeignKey(x => x.TransferRecordId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<TransferItem>(entity =>
            {
                entity.HasKey(x => x.Id);
                entity.Property(x => x.ProductName).HasMaxLength(256);
                entity.Property(x => x.Packing).HasMaxLength(64);
                entity.Property(x => x.Quantity).HasPrecision(18, 2);
                entity.Property(x => x.UnitPrice).HasPrecision(18, 2);
                entity.Property(x => x.LineAmount).HasPrecision(18, 2);

                entity.HasOne(x => x.Product)
                    .WithMany()
                    .HasForeignKey(x => x.ProductId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            builder.Entity<WriteOffRecord>(entity =>
            {
                entity.HasKey(x => x.Id);
                entity.Property(x => x.Warehouse).HasMaxLength(256);
                entity.Property(x => x.Reason).HasMaxLength(128);
                entity.Property(x => x.Comment).HasColumnType("nvarchar(max)");
                entity.Property(x => x.Employee).HasMaxLength(256);
                entity.Property(x => x.Amount).HasPrecision(18, 2);
                entity.Property(x => x.ProductName).HasColumnType("nvarchar(max)");

                entity.HasMany(x => x.Items)
                    .WithOne(x => x.WriteOffRecord)
                    .HasForeignKey(x => x.WriteOffRecordId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<WriteOffItem>(entity =>
            {
                entity.HasKey(x => x.Id);
                entity.Property(x => x.ProductName).HasMaxLength(256);
                entity.Property(x => x.Packing).HasMaxLength(64);
                entity.Property(x => x.Quantity).HasPrecision(18, 2);
                entity.Property(x => x.Details).HasColumnType("nvarchar(max)");
                entity.Property(x => x.UnitPrice).HasPrecision(18, 2);
                entity.Property(x => x.LineAmount).HasPrecision(18, 2);

                entity.HasOne(x => x.Product)
                    .WithMany()
                    .HasForeignKey(x => x.ProductId)
                    .OnDelete(DeleteBehavior.SetNull);
            });
        }
    }
}
