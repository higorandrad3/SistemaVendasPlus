using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaVendasPlus.Data;
using SistemaVendasPlus.Models;
using SistemaVendasPlus.Service;

namespace SistemaVendasPlus.Controllers
{
    public class SalesController : Controller
    {
        private readonly ApplicationDbContext context;
        private readonly SaleService saleService;

        public SalesController(ApplicationDbContext context, SaleService saleService)
        {
            this.context = context;
            this.saleService = saleService;
        }

        public IActionResult PointOfSale()
        {
            return View();
        }

        public async Task<IActionResult> Index(DateTime? startDate, DateTime? endDate, CancellationToken cancellationToken)
        {
            var query = context.Sales
                .Include(sale => sale.SoldProducts)
                    .ThenInclude(saleItem => saleItem.Product)
                .AsQueryable();

            if (startDate.HasValue)
            {
                query = query.Where(sale => sale.SaleDate.Date >= startDate.Value.Date);
            }

            if (endDate.HasValue)
            {
                query = query.Where(sale => sale.SaleDate.Date <= endDate.Value.Date);
            }

            var viewModel = new SalesIndexViewModel
            {
                StartDate = startDate,
                EndDate = endDate,
                Sales = await query
                    .OrderByDescending(sale => sale.SaleDate)
                    .ToListAsync(cancellationToken)
            };

            return View(viewModel);
        }

        [HttpGet("api/sales/{id:int}")]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var sale = await context.Sales
                .Include(sale => sale.SoldProducts)
                    .ThenInclude(saleItem => saleItem.Product)
                .Include(sale => sale.SoldProducts)
                    .ThenInclude(saleItem => saleItem.SoldBatches)
                        .ThenInclude(saleItemBatch => saleItemBatch.Batch)
                .FirstOrDefaultAsync(sale => sale.Id == id, cancellationToken);

            if (sale is null)
            {
                return NotFound();
            }

            return Ok(new
            {
                sale.Id,
                sale.SaleDate,
                sale.Quantity,
                sale.TotalPurchaseValue,
                Items = sale.SoldProducts.Select(saleItem => new
                {
                    saleItem.ProductId,
                    ProductName = saleItem.Product.Name,
                    saleItem.Quantity,
                    Batches = saleItem.SoldBatches.Select(saleItemBatch => new
                    {
                        saleItemBatch.BatchName,
                        saleItemBatch.Quantity
                    })
                })
            });
        }

        [HttpGet("api/sales/products")]
        public async Task<IActionResult> SearchProducts(string? term, CancellationToken cancellationToken)
        {
            var products = await context.Products
                .Where(product => string.IsNullOrWhiteSpace(term) || product.Name.Contains(term))
                .OrderBy(product => product.Name)
                .Take(10)
                .Select(product => new
                {
                    product.Id,
                    product.Name,
                    product.Description
                })
                .ToListAsync(cancellationToken);

            return Ok(products);
        }

        [HttpGet("api/sales/products/{productId:int}/batches")]
        public async Task<IActionResult> GetProductBatches(int productId, CancellationToken cancellationToken)
        {
            var batches = await context.Batches
                .Where(batch => batch.ProductId == productId && batch.Quantity > 0)
                .OrderBy(batch => batch.ExpirationDate)
                .Select(batch => new
                {
                    batch.Name,
                    batch.Quantity,
                    batch.ManufactureDate,
                    batch.ExpirationDate
                })
                .ToListAsync(cancellationToken);

            return Ok(batches);
        }

        [HttpPost("api/sales")]
        public async Task<IActionResult> Create([FromBody] CreateSaleRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var sale = await saleService.CreateSaleAsync(request, cancellationToken);

                return CreatedAtAction(nameof(GetById), new { id = sale.Id }, new
                {
                    sale.Id,
                    sale.SaleDate,
                    sale.Quantity,
                    sale.TotalPurchaseValue
                });
            }
            catch (InvalidOperationException exception)
            {
                return BadRequest(new { message = exception.Message });
            }
        }
    }
}
