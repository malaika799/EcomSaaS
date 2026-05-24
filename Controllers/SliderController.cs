using EcomSaaS.Data;
using EcomSaaS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EcomSaaS.Controllers
{
    public class SliderController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public SliderController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // ✅ LIST
        public async Task<IActionResult> Index()
        {
            var sliders = await _context.Sliders
                .OrderBy(s => s.SortOrder)
                .ToListAsync();
            return View(sliders);
        }

        // ✅ CREATE - GET
        public IActionResult Create()
        {
            return View();
        }

        // ✅ CREATE - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Slider model, IFormFile ImageFile)
        {
            ModelState.Remove("ImageUrl");
            ModelState.Remove("ImageFile");

            if (ImageFile != null && ImageFile.Length > 0)
            {
                var uploads = Path.Combine(_env.WebRootPath, "images/sliders");
                Directory.CreateDirectory(uploads);
                var fileName = Guid.NewGuid() + Path.GetExtension(ImageFile.FileName);
                var filePath = Path.Combine(uploads, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                    await ImageFile.CopyToAsync(stream);

                model.ImageUrl = "/images/sliders/" + fileName;
            }

            if (!ModelState.IsValid)
                return View(model);

            _context.Sliders.Add(model);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Slider created successfully!";
            return RedirectToAction("Index");
        }

        // ✅ EDIT - GET
        public async Task<IActionResult> Edit(int id)
        {
            var slider = await _context.Sliders.FindAsync(id);
            if (slider == null) return NotFound();
            return View(slider);
        }

        // ✅ EDIT - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Slider model, IFormFile ImageFile)
        {
            ModelState.Remove("ImageUrl");
            ModelState.Remove("ImageFile");

            var slider = await _context.Sliders.FindAsync(id);
            if (slider == null) return NotFound();

            if (ImageFile != null && ImageFile.Length > 0)
            {
                // Delete old image
                if (!string.IsNullOrEmpty(slider.ImageUrl))
                {
                    var oldPath = Path.Combine(_env.WebRootPath, slider.ImageUrl.TrimStart('/'));
                    if (System.IO.File.Exists(oldPath))
                        System.IO.File.Delete(oldPath);
                }

                var uploads = Path.Combine(_env.WebRootPath, "images/sliders");
                Directory.CreateDirectory(uploads);
                var fileName = Guid.NewGuid() + Path.GetExtension(ImageFile.FileName);
                var filePath = Path.Combine(uploads, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                    await ImageFile.CopyToAsync(stream);

                slider.ImageUrl = "/images/sliders/" + fileName;
            }

            slider.Heading = model.Heading;
            slider.Subtitle = model.Subtitle;
            slider.ButtonText = model.ButtonText;
            slider.ButtonLink = model.ButtonLink;
            slider.SortOrder = model.SortOrder;
            slider.IsActive = model.IsActive;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Slider updated successfully!";
            return RedirectToAction("Index");
        }

        // ✅ TOGGLE ACTIVE
        [HttpPost]
        public async Task<IActionResult> ToggleActive(int id)
        {
            var slider = await _context.Sliders.FindAsync(id);
            if (slider == null) return NotFound();

            slider.IsActive = !slider.IsActive;
            await _context.SaveChangesAsync();

            return Json(new { success = true, isActive = slider.IsActive });
        }

        // ✅ DELETE
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var slider = await _context.Sliders.FindAsync(id);
            if (slider == null) return NotFound();

            // Delete image file
            if (!string.IsNullOrEmpty(slider.ImageUrl))
            {
                var oldPath = Path.Combine(_env.WebRootPath, slider.ImageUrl.TrimStart('/'));
                if (System.IO.File.Exists(oldPath))
                    System.IO.File.Delete(oldPath);
            }

            _context.Sliders.Remove(slider);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Slider deleted successfully!";
            return RedirectToAction("Index");
        }
    }
}