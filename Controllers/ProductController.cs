using EcomSaaS.Data;
using EcomSaaS.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace EcomSaaS.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ProductController : Controller
    {
        private readonly AppDbContext _context;

        public ProductController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Product
        public async Task<IActionResult> Index()
        {
            var products = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .ToListAsync();
            return View(products);
        }

        // GET: Product/Create
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product, IFormFile ProductImage)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    if (ProductImage != null && ProductImage.Length > 0)
                    {
                        var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
                        if (!Directory.Exists(uploadsFolder))
                            Directory.CreateDirectory(uploadsFolder);

                        var fileName = Guid.NewGuid().ToString() + Path.GetExtension(ProductImage.FileName);
                        var filePath = Path.Combine(uploadsFolder, fileName);

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await ProductImage.CopyToAsync(stream);
                        }

                        product.ImageUrl = "/uploads/" + fileName;
                    }

                    // ✅ Ensure CategoryId and BrandId are valid
                    if (product.CategoryId == 0 || product.BrandId == 0)
                    {
                        ModelState.AddModelError("", "Please select a Category and Brand.");
                        return View(product);
                    }

                    product.CreatedAt = DateTime.UtcNow;
                    _context.Products.Add(product);
                    await _context.SaveChangesAsync();

                    TempData["Success"] = "✅ Product created successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    TempData["Error"] = "❌ Error: " + ex.Message;
                }
            }
            else
            {
                TempData["Error"] = "❌ Validation failed. Please check required fields.";
            }

            return View(product);
        }


        // GET: Product/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (product == null) return NotFound();

            return View(product);
        }

        [HttpGet]
        public JsonResult GetCategories(string term)
        {
            var categories = _context.Categories
                .Where(c => string.IsNullOrEmpty(term) || c.Name.Contains(term))
                .Select(c => new { id = c.Id, text = c.Name })
                .ToList();

            return Json(categories);
        }

        [HttpGet]
        public JsonResult GetBrands(string term)
        {
            var brands = _context.Brands
                .Where(b => string.IsNullOrEmpty(term) || b.Name.Contains(term))
                .Select(b => new { id = b.Id, text = b.Name })
                .ToList();

            return Json(brands);
        }

        // GET: Product/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null) return NotFound();

            ViewData["SelectedCategory"] = product.Category?.Name;
            ViewData["SelectedBrand"] = product.Brand?.Name;

            return View(product);
        }

        // POST: Product/Edit/5
        [HttpPost]   // 👈 ensures no ambiguity
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Product product, IFormFile? ProductImage)
        {
            if (id != product.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    var existingProduct = await _context.Products.FindAsync(id);
                    if (existingProduct == null) return NotFound();

                    // Update fields
                    existingProduct.Name = product.Name;
                    existingProduct.Code = product.Code;
                    existingProduct.Price = product.Price;
                    existingProduct.StockQuantity = product.StockQuantity;
                    existingProduct.Description = product.Description;
                    existingProduct.IsActive = product.IsActive;
                    existingProduct.CategoryId = product.CategoryId;
                    existingProduct.BrandId = product.BrandId;
                    existingProduct.UpdatedAt = DateTime.UtcNow;

                    // ✅ Handle new image upload (optional)
                    if (ProductImage != null && ProductImage.Length > 0)
                    {
                        var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
                        if (!Directory.Exists(uploadsFolder))
                            Directory.CreateDirectory(uploadsFolder);

                        var fileName = Guid.NewGuid().ToString() + Path.GetExtension(ProductImage.FileName);
                        var filePath = Path.Combine(uploadsFolder, fileName);

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await ProductImage.CopyToAsync(stream);
                        }

                        existingProduct.ImageUrl = "/uploads/" + fileName;
                    }

                    _context.Update(existingProduct);
                    await _context.SaveChangesAsync();

                    TempData["Success"] = "✅ Product updated successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Products.Any(e => e.Id == product.Id))
                        return NotFound();
                    else
                        throw;
                }
            }

            TempData["Error"] = "❌ Failed to update product.";
            return View(product);
        }


        // GET: Product/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (product == null) return NotFound();

            return View(product);
        }

        // POST: Product/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();

                TempData["Success"] = "✅ Product deleted successfully!";
            }
            else
            {
                TempData["Error"] = "❌ Product not found!";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
