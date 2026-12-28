using System.Data.Entity;

namespace BaocaoASPX.Models
{
    public class SageTechDbContext : DbContext
    {
        public SageTechDbContext()
            : base("name=SageTech")
        {
        }

        public virtual DbSet<AuditLogs> AuditLogs { get; set; }
        public virtual DbSet<Brands> Brands { get; set; }
        public virtual DbSet<Categories> Categories { get; set; }
        public virtual DbSet<InventoryTransactions> InventoryTransactions { get; set; }
        public virtual DbSet<OrderDetails> OrderDetails { get; set; }
        public virtual DbSet<Orders> Orders { get; set; }
        public virtual DbSet<Products> Products { get; set; }
        public virtual DbSet<ProductVariants> ProductVariants { get; set; }
        public virtual DbSet<Users> Users { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // Tắt cascade delete để bảo toàn chứng từ kế toán và lịch sử đơn hàng
            modelBuilder.Entity<Brands>()
                .HasMany(e => e.Products)
                .WithRequired(e => e.Brands)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Categories>()
                .HasMany(e => e.Products)
                .WithRequired(e => e.Categories)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Products>()
                .HasMany(e => e.ProductVariants)
                .WithRequired(e => e.Products)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ProductVariants>()
                .HasMany(e => e.InventoryTransactions)
                .WithRequired(e => e.ProductVariants)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ProductVariants>()
                .HasMany(e => e.OrderDetails)
                .WithRequired(e => e.ProductVariants)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Users>()
                .HasMany(e => e.AuditLogs)
                .WithRequired(e => e.Users)
                .HasForeignKey(e => e.AdminUserId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Users>()
                .HasMany(e => e.InventoryTransactions)
                .WithRequired(e => e.Users)
                .HasForeignKey(e => e.CreatedByAdminId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Orders>()
                .HasMany(e => e.OrderDetails)
                .WithRequired(e => e.Orders)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Users>()
                .HasMany(e => e.Orders)
                .WithRequired(e => e.Users)
                .WillCascadeOnDelete(false);

            // Cấu hình độ chính xác decimal cho thuế suất và tiền tệ
            modelBuilder.Entity<Products>()
                .Property(e => e.VatRate)
                .HasPrecision(5, 2);

            modelBuilder.Entity<OrderDetails>()
                .Property(e => e.VatRateAtSale)
                .HasPrecision(5, 2);

            modelBuilder.Entity<OrderDetails>()
                .Property(e => e.UnitPriceInclVatAtSale)
                .HasPrecision(18, 2);

            modelBuilder.Entity<OrderDetails>()
                .Property(e => e.CostPriceAtSale)
                .HasPrecision(18, 2);

            modelBuilder.Entity<ProductVariants>()
                .Property(e => e.CostPrice)
                .HasPrecision(18, 2);

            modelBuilder.Entity<ProductVariants>()
                .Property(e => e.SalePriceInclVat)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Orders>()
                .Property(e => e.TotalBeforeVat)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Orders>()
                .Property(e => e.TotalVat)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Orders>()
                .Property(e => e.DiscountAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Orders>()
                .Property(e => e.GrandTotal)
                .HasPrecision(18, 2);

            modelBuilder.Entity<InventoryTransactions>()
                .Property(e => e.UnitCost)
                .HasPrecision(18, 2);
        }
    }
}
