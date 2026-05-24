using EcomSaaS.Data;
using EcomSaaS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EcomSaaS.Controllers
{
    public class DefaultSettingsController : Controller
    {
        private readonly AppDbContext _context;

        public DefaultSettingsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Admin/Settings
        public async Task<IActionResult> Index()
        {
            var settings = await _context.DefaultSettings.FirstOrDefaultAsync();
            return View(settings);
        }

        // POST: Save Settings
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(DefaultSettings model, IFormFile? LogoFile)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var settings = await _context.DefaultSettings.FirstOrDefaultAsync();

            if (settings == null)
            {
                settings = new DefaultSettings();
                _context.DefaultSettings.Add(settings);
            }

            // Update fields
            settings.CompanyName = model.CompanyName;
            settings.DefaultEmail = model.DefaultEmail;
            settings.CompanyPhone = model.CompanyPhone;
            settings.Address = model.Address;
            settings.Footer = model.Footer;
            settings.DevelopedBy = model.DevelopedBy;
            settings.Currency = model.Currency;
            settings.TimeZone = model.TimeZone;
            settings.DateFormat = model.DateFormat;
            settings.FacebookUrl = model.FacebookUrl;
            settings.InstagramUrl = model.InstagramUrl;
            settings.TwitterUrl = model.TwitterUrl;
            settings.TiktokUrl = model.TiktokUrl;
            settings.PinterestUrl = model.PinterestUrl;
            settings.UpdatedDateTime = DateTime.Now;

            // Handle Logo Upload (optional)
            if (LogoFile != null && LogoFile.Length > 0)
            {
                var fileName = Guid.NewGuid() + Path.GetExtension(LogoFile.FileName);
                var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/logo", fileName);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    await LogoFile.CopyToAsync(stream);
                }

                settings.CompanyLogo = "/images/logo/" + fileName;
            }

            await _context.SaveChangesAsync();

            TempData["success"] = "Settings updated successfully!";
            return RedirectToAction(nameof(Index));
        }
    }
}