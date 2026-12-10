using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using StoreFlow.API.Entities;

namespace StoreFlow.API.Data
{
    public class AppDbContext : IdentityDbContext<IdentityUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        #region DbSets
        public DbSet<CategoryEntity> Categories => Set<CategoryEntity>();
        public DbSet<SubCategoryEntity> SubCategories => Set<SubCategoryEntity>();
        public DbSet<ProductEntity> Products => Set<ProductEntity>();
        public DbSet<CustomerEntity> Customers => Set<CustomerEntity>();
        public DbSet<InventoryEntity> Inventory => Set<InventoryEntity>();
        public DbSet<ShoppingCartEntity> ShoppingCarts => Set<ShoppingCartEntity>();
        public DbSet<ShoppingCartItemEntity> ShoppingCartItems => Set<ShoppingCartItemEntity>();
        public DbSet<DealEntity> Deals => Set<DealEntity>();
        public DbSet<CouponEntity> Coupons => Set<CouponEntity>();
        public DbSet<OrderEntity> Orders => Set<OrderEntity>();
        public DbSet<OrderItemEntity> OrderItems => Set<OrderItemEntity>();
        public DbSet<SaleEntity> Sales => Set<SaleEntity>();
        public DbSet<SaleItemEntity> SaleItems => Set<SaleItemEntity>();
        public DbSet<RefundEntity> Refunds => Set<RefundEntity>();
        public DbSet<RefundItemEntity> RefundItems => Set<RefundItemEntity>();
        #endregion

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<SaleEntity>().HasKey(s => s.SaleId);
            modelBuilder.Entity<SaleItemEntity>().HasKey(s => s.SaleItemId);
            modelBuilder.Entity<RefundEntity>().HasKey(r => r.RefundId);
            modelBuilder.Entity<RefundItemEntity>().HasKey(r => r.RefundItemId);
            modelBuilder.Entity<SaleEntity>().HasIndex(s => s.RequestId).IsUnique();
            modelBuilder.Entity<SaleEntity>().HasIndex(s => s.ReceiptNumber).IsUnique();
            modelBuilder.Entity<SaleItemEntity>().HasOne(s => s.Product).WithMany().HasForeignKey(s => s.ProductId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<RefundItemEntity>().HasOne(r => r.SaleItem).WithMany().HasForeignKey(r => r.SaleItemId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<ProductEntity>().Property(p => p.TaxRate).HasDefaultValue(13m).ValueGeneratedNever();
            modelBuilder.Entity<ProductEntity>().HasIndex(p => p.Barcode).IsUnique().HasFilter("[Barcode] IS NOT NULL");

            // Set universal decimal(18,2) precision across all entities
            foreach (var property in modelBuilder.Model.GetEntityTypes()
                .SelectMany(t => t.GetProperties())
                .Where(p => p.ClrType == typeof(decimal) || p.ClrType == typeof(decimal?)))
            {
                property.SetColumnType("decimal(18,2)");
            }
        }
    }
}

