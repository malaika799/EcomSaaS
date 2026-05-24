using EcomSaaS.Data;
using EcomSaaS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EcomSaaS.Controllers
{
    public class TestimonialController : Controller
    {
        private readonly AppDbContext _context;

        public TestimonialController(AppDbContext context)
        {
            _context = context;
        }

        // ✅ LIST
        public async Task<IActionResult> Index()
        {
            var testimonials = await _context.Testimonials
                .Include(t => t.Product)
                .ToListAsync();

            return View(testimonials);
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
        public async Task<IActionResult> Create(Testimonial model)
        {
            ModelState.Remove("Product");

            if (!ModelState.IsValid)
            {
                await PopulateProductDropdown();
                return View(model);
            }

            _context.Testimonials.Add(model);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Testimonial created successfully!";
            return RedirectToAction("Index");
        }

        // ✅ EDIT - GET
        public async Task<IActionResult> Edit(int id)
        {
            var testimonial = await _context.Testimonials.FindAsync(id);
            if (testimonial == null) return NotFound();

            await PopulateProductDropdown(testimonial.ProductId);
            return View(testimonial);
        }

        // ✅ EDIT - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Testimonial model)
        {
            ModelState.Remove("Product");

            var testimonial = await _context.Testimonials.FindAsync(id);
            if (testimonial == null) return NotFound();

            if (!ModelState.IsValid)
            {
                await PopulateProductDropdown(model.ProductId);
                return View(model);
            }

            testimonial.Heading = model.Heading;
            testimonial.ReviewText = model.ReviewText;
            testimonial.Rating = model.Rating;
            testimonial.AuthorName = model.AuthorName;
            testimonial.AuthorLocation = model.AuthorLocation;
            testimonial.ProductId = model.ProductId;
            testimonial.IsActive = model.IsActive;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Testimonial updated successfully!";
            return RedirectToAction("Index");
        }

        // ✅ TOGGLE ACTIVE
        [HttpPost]
        public async Task<IActionResult> ToggleActive(int id)
        {
            var testimonial = await _context.Testimonials.FindAsync(id);
            if (testimonial == null) return NotFound();

            testimonial.IsActive = !testimonial.IsActive;
            await _context.SaveChangesAsync();

            return Json(new { success = true, isActive = testimonial.IsActive });
        }

        // ✅ DELETE
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var testimonial = await _context.Testimonials.FindAsync(id);
            if (testimonial == null) return NotFound();

            _context.Testimonials.Remove(testimonial);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Testimonial deleted successfully!";
            return RedirectToAction("Index");
        }

        // ✅ HELPER - Product Dropdown
        private async Task PopulateProductDropdown(int? selectedId = null)
        {
            var products = await _context.Products
                .Where(p => p.IsActive)
                .OrderBy(p => p.Name)
                .Select(p => new { p.Id, p.Name })
                .ToListAsync();

            ViewBag.Products = new SelectList(products, "Id", "Name", selectedId);
        }
    }
}