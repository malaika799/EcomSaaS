using EcomSaaS.Data;
using EcomSaaS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EcomSaaS.Controllers
{
    public class SiteFeatureController : Controller
    {
        private readonly AppDbContext _context;

        public SiteFeatureController(AppDbContext context)
        {
            _context = context;
        }

        // ✅ LIST
        public async Task<IActionResult> Index()
        {
            var features = await _context.SiteFeatures
                .OrderBy(f => f.SortOrder)
                .ToListAsync();

            return View(features);
        }

        // ✅ CREATE - GET
        public IActionResult Create()
        {
            return View();
        }

        // ✅ CREATE - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SiteFeature model)
        {
            if (!ModelState.IsValid)
                return View(model);

            _context.SiteFeatures.Add(model);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Site feature created successfully!";
            return RedirectToAction("Index");
        }

        // ✅ EDIT - GET
        public async Task<IActionResult> Edit(int id)
        {
            var feature = await _context.SiteFeatures.FindAsync(id);
            if (feature == null) return NotFound();
            return View(feature);
        }

        // ✅ EDIT - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, SiteFeature model)
        {
            var feature = await _context.SiteFeatures.FindAsync(id);
            if (feature == null) return NotFound();

            if (!ModelState.IsValid)
                return View(model);

            feature.IconClass = model.IconClass;
            feature.IconFsClass = model.IconFsClass;
            feature.Title = model.Title;
            feature.Description = model.Description;
            feature.SortOrder = model.SortOrder;
            feature.IsActive = model.IsActive;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Site feature updated successfully!";
            return RedirectToAction("Index");
        }

        // ✅ TOGGLE ACTIVE
        [HttpPost]
        public async Task<IActionResult> ToggleActive(int id)
        {
            var feature = await _context.SiteFeatures.FindAsync(id);
            if (feature == null) return NotFound();

            feature.IsActive = !feature.IsActive;
            await _context.SaveChangesAsync();

            return Json(new { success = true, isActive = feature.IsActive });
        }

        // ✅ DELETE
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var feature = await _context.SiteFeatures.FindAsync(id);
            if (feature == null) return NotFound();

            _context.SiteFeatures.Remove(feature);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Site feature deleted successfully!";
            return RedirectToAction("Index");
        }
    }
}