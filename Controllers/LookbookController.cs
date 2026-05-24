using EcomSaaS.Data;
using EcomSaaS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EcomSaaS.Controllers
{
    public class LookbookController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public LookbookController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // ✅ LIST
        public async Task<IActionResult> Index()
        {
            var lookbooks = await _context.Lookbooks
                .Include(l => l.PinnedProduct1)
                .Include(l => l.PinnedProduct2)
                .ToListAsync();

            return View(lookbooks);
        }

        // ✅ CREATE - GET
        public async Task<IActionResult> Create()
        {
            await PopulateProductDropdown();
            return View();
        }

        // ✅ CREATE - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Lookbook model, IFormFile ImageFile)
        {
            ModelState.Remove("ImageUrl");
            ModelState.Remove("ImageFile");
            ModelState.Remove("PinnedProduct1");
            ModelState.Remove("PinnedProduct2");

            if (ImageFile != null && ImageFile.Length > 0)
            {
                var uploads = Path.Combine(_env.WebRootPath, "images/lookbooks");
                Directory.CreateDirectory(uploads);
                var fileName = Guid.NewGuid() + Path.GetExtension(ImageFile.FileName);
                var filePath = Path.Combine(uploads, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                    await ImageFile.CopyToAsync(stream);

                model.ImageUrl = "/images/lookbooks/" + fileName;
            }

            if (!ModelState.IsValid)
            {
                await PopulateProductDropdown();
                return View(model);
            }

            _context.Lookbooks.Add(model);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Lookbook created successfully!";
            return RedirectToAction("Index");
        }

        // ✅ EDIT - GET
        public async Task<IActionResult> Edit(int id)
        {
            var lookbook = await _context.Lookbooks.FindAsync(id);
            if (lookbook == null) return NotFound();

            await PopulateProductDropdown();
            return View(lookbook);
        }

        // ✅ EDIT - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Lookbook model, IFormFile ImageFile)
        {
            ModelState.Remove("ImageUrl");
            ModelState.Remove("ImageFile");
            ModelState.Remove("PinnedProduct1");
            ModelState.Remove("PinnedProduct2");

            var lookbook = await _context.Lookbooks.FindAsync(id);
            if (lookbook == null) return NotFound();

            if (ImageFile != null && ImageFile.Length > 0)
            {
                // Delete old image
                if (!string.IsNullOrEmpty(lookbook.ImageUrl))
                {
                    var oldPath = Path.Combine(_env.WebRootPath,
                                  lookbook.ImageUrl.TrimStart('/'));
                    if (System.IO.File.Exists(oldPath))
                        System.IO.File.Delete(oldPath);
                }

                var uploads = Path.Combine(_env.WebRootPath, "images/lookbooks");
                Directory.CreateDirectory(uploads);
                var fileName = Guid.NewGuid() + Path.GetExtension(ImageFile.FileName);
                var filePath = Path.Combine(uploads, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                    await ImageFile.CopyToAsync(stream);

                lookbook.ImageUrl = "/images/lookbooks/" + fileName;
            }

            lookbook.CssClass = model.CssClass;
            lookbook.IsActive = model.IsActive;
            lookbook.PinnedProductId1 = model.PinnedProductId1;
            lookbook.PinPosition1 = model.PinPosition1;
            lookbook.PinnedProductId2 = model.PinnedProductId2;
            lookbook.PinPosition2 = model.PinPosition2;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Lookbook updated successfully!";
            return RedirectToAction("Index");
        }

        // ✅ TOGGLE ACTIVE
        [HttpPost]
        public async Task<IActionResult> ToggleActive(int id)
        {
            var lookbook = await _context.Lookbooks.FindAsync(id);
            if (lookbook == null) return NotFound();

            lookbook.IsActive = !lookbook.IsActive;
            await _context.SaveChangesAsync();

            return Json(new { success = true, isActive = lookbook.IsActive });
        }

        // ✅ DELETE
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var lookbook = await _context.Lookbooks.FindAsync(id);
            if (lookbook == null) return NotFound();

            if (!string.IsNullOrEmpty(lookbook.ImageUrl))
            {
                var oldPath = Path.Combine(_env.WebRootPath,
                              lookbook.ImageUrl.TrimStart('/'));
                if (System.IO.File.Exists(oldPath))
                    System.IO.File.Delete(oldPath);
            }

            _context.Lookbooks.Remove(lookbook);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Lookbook deleted successfully!";
            return RedirectToAction("Index");
        }

        // ✅ HELPER - Product Dropdown
        private async Task PopulateProductDropdown()
        {
            var products = await _context.Products
                .Where(p => p.IsActive)
                .OrderBy(p => p.Name)
                .Select(p => new { p.Id, p.Name })
                .ToListAsync();

            ViewBag.Products = new SelectList(products, "Id", "Name");
        }
    }
}