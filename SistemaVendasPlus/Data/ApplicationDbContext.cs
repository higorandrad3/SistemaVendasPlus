using Microsoft.EntityFrameworkCore;
using SistemaVendasPlus.Models;

namespace SistemaVendasPlus.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }

        public DbSet<Batch> Batches { get; set; }

        public DbSet<Sale> Sales { get; set; }

        public DbSet<SaleItem> SaleItems { get; set; }

        public DbSet<SaleItemBatch> SaleItemBatches { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(product => product.Id);
                entity.Property(product => product.Name)
                    .IsRequired()
                    .HasMaxLength(100);
                entity.Property(product => product.Description)
                    .HasMaxLength(500);
            });

            modelBuilder.Entity<Batch>(entity =>
            {
                entity.HasKey(batch => batch.Name);
                entity.Property(batch => batch.Name)
                    .HasMaxLength(100);
                entity.Property(batch => batch.ExpirationDate)
                    .IsRequired();
                entity.HasOne(batch => batch.Product)
                    .WithMany(product => product.Batches)
                    .HasForeignKey(batch => batch.ProductId);
            });

            modelBuilder.Entity<Sale>(entity =>
            {
                entity.HasKey(sale => sale.Id);
                entity.Property(sale => sale.TotalPurchaseValue)
                    .HasColumnType("decimal(18,2)");
            });

            modelBuilder.Entity<SaleItem>(entity =>
            {
                entity.HasKey(saleItem => saleItem.Id);
                entity.HasOne(saleItem => saleItem.Sale)
                    .WithMany(sale => sale.SoldProducts)
                    .HasForeignKey(saleItem => saleItem.SaleId);
                entity.HasOne(saleItem => saleItem.Product)
                    .WithMany(product => product.SaleItems)
                    .HasForeignKey(saleItem => saleItem.ProductId);
            });

            modelBuilder.Entity<SaleItemBatch>(entity =>
            {
                entity.HasKey(saleItemBatch => new { saleItemBatch.SaleItemId, saleItemBatch.BatchName });
                entity.Property(saleItemBatch => saleItemBatch.BatchName)
                    .HasMaxLength(100);
                entity.HasOne(saleItemBatch => saleItemBatch.SaleItem)
                    .WithMany(saleItem => saleItem.SoldBatches)
                    .HasForeignKey(saleItemBatch => saleItemBatch.SaleItemId);
                entity.HasOne(saleItemBatch => saleItemBatch.Batch)
                    .WithMany(batch => batch.SaleItemBatches)
                    .HasForeignKey(saleItemBatch => saleItemBatch.BatchName);
            });
        }
    }
}
