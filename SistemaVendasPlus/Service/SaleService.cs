using Microsoft.EntityFrameworkCore;
using SistemaVendasPlus.Data;
using SistemaVendasPlus.Models;

namespace SistemaVendasPlus.Service
{
    public class SaleService
    {
        private readonly ApplicationDbContext context;

        public SaleService(ApplicationDbContext context)
        {
            this.context = context;
        }

        public async Task<Sale> CreateSaleAsync(CreateSaleRequest request, CancellationToken cancellationToken = default)
        {
            if (!request.Items.Any())
            {
                throw new InvalidOperationException("The sale must contain at least one product.");
            }

            await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

            var sale = new Sale
            {
                SaleDate = DateTime.Now,
                Quantity = request.Items.Sum(item => item.Quantity),
                TotalPurchaseValue = request.Items.Sum(item => item.Quantity * item.UnitPrice)
            };

            foreach (var itemRequest in request.Items)
            {
                var productExists = await context.Products
                    .AnyAsync(product => product.Id == itemRequest.ProductId, cancellationToken);

                if (!productExists)
                {
                    throw new InvalidOperationException($"Product {itemRequest.ProductId} was not found.");
                }

                var batchQuantity = itemRequest.Batches.Sum(batch => batch.Quantity);

                if (batchQuantity != itemRequest.Quantity)
                {
                    throw new InvalidOperationException($"The batch quantity for product {itemRequest.ProductId} must match the sold quantity.");
                }

                var saleItem = new SaleItem
                {
                    ProductId = itemRequest.ProductId,
                    Quantity = itemRequest.Quantity
                };

                foreach (var batchRequest in itemRequest.Batches)
                {
                    var batch = await context.Batches
                        .FirstOrDefaultAsync(batch =>
                            batch.Name == batchRequest.BatchName &&
                            batch.ProductId == itemRequest.ProductId,
                            cancellationToken);

                    if (batch is null)
                    {
                        throw new InvalidOperationException($"Batch {batchRequest.BatchName} was not found for product {itemRequest.ProductId}.");
                    }

                    if (batch.Quantity < batchRequest.Quantity)
                    {
                        throw new InvalidOperationException($"Batch {batch.Name} does not have enough quantity available.");
                    }

                    batch.Quantity -= batchRequest.Quantity;

                    saleItem.SoldBatches.Add(new SaleItemBatch
                    {
                        BatchName = batch.Name,
                        Quantity = batchRequest.Quantity
                    });
                }

                sale.SoldProducts.Add(saleItem);
            }

            context.Sales.Add(sale);
            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return sale;
        }
    }
}
