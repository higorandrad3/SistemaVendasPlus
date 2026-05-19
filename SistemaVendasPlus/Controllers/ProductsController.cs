using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaVendasPlus.Data;
using SistemaVendasPlus.Models;

namespace SistemaVendasPlus.Controllers
{
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext context;

        public ProductsController(ApplicationDbContext context)
        {
            this.context = context;
        }

        public IActionResult Index()
        {
            var products = context.Products
                .Include(product => product.Batches)
                .OrderBy(product => product.Name)
                .ToList();

            return View(products);
        }

        public IActionResult Add()
        {
            return View(new Product());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(Product product, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return View(product);
            }

            context.Products.Add(product);
            await context.SaveChangesAsync(cancellationToken);

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var product = context.Products
                .Include(product => product.Batches)
                .FirstOrDefault(product => product.Id == id);

            if (product is null)
            {
                return NotFound();
            }

            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Product product, CancellationToken cancellationToken)
        {
            if (id != product.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(product);
            }

            var existingProduct = context.Products.FirstOrDefault(product => product.Id == id);

            if (existingProduct is null)
            {
                return NotFound();
            }

            existingProduct.Name = product.Name;
            existingProduct.Description = product.Description;

            await context.SaveChangesAsync(cancellationToken);

            return RedirectToAction(nameof(Index));
        }

        public IActionResult CreateBatch(int productId)
        {
            var product = context.Products.FirstOrDefault(product => product.Id == productId);

            if (product is null)
            {
                return NotFound();
            }

            ViewData["ProductName"] = product.Name;

            return View(new CreateBatchRequest
            {
                ProductId = product.Id
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateBatch(CreateBatchRequest request, CancellationToken cancellationToken)
        {
            var product = await context.Products
                .FirstOrDefaultAsync(product => product.Id == request.ProductId, cancellationToken);

            if (product is null)
            {
                return NotFound();
            }

            ViewData["ProductName"] = product.Name;

            if (await context.Batches.AnyAsync(batch => batch.Name == request.Name, cancellationToken))
            {
                ModelState.AddModelError(nameof(request.Name), "A batch with this name already exists.");
            }

            if (!ModelState.IsValid)
            {
                return View(request);
            }

            context.Batches.Add(new Batch
            {
                Name = request.Name,
                ManufactureDate = request.ManufactureDate,
                ExpirationDate = request.ExpirationDate!.Value,
                Quantity = request.Quantity,
                ProductId = request.ProductId
            });

            await context.SaveChangesAsync(cancellationToken);

            return RedirectToAction(nameof(Edit), new { id = request.ProductId });
        }

        public IActionResult Remove(int id)
        {
            var product = context.Products.FirstOrDefault(product => product.Id == id);

            if (product is null)
            {
                return NotFound();
            }

            return View(product);
        }

        [HttpPost]
        [ActionName("Remove")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveConfirmed(int id, CancellationToken cancellationToken)
        {
            var product = context.Products.FirstOrDefault(product => product.Id == id);

            if (product is null)
            {
                return NotFound();
            }

            context.Products.Remove(product);
            await context.SaveChangesAsync(cancellationToken);

            return RedirectToAction(nameof(Index));
        }
    }
}
