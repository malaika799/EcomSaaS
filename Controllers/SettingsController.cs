using EcomSaaS.Data;
using EcomSaaS.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace EcomSaaS.Controllers
{
    public class SettingsController : Controller
    {
        private readonly AppDbContext _context;

        public SettingsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /Settings/TopBar
        [HttpGet]
        public IActionResult TopBar()
        {
            var topBar = _context.TopBarSettings.FirstOrDefault() ?? new TopBarSettings
            {
                PromoMessagesJson = "[\"Free shipping over $75\",\"Summer sale 70% off\",\"New arrivals every week\"]",
                AvailableCurrenciesJson = "[\"USD\",\"EUR\",\"GBP\",\"PKR\",\"INR\",\"AED\",\"SAR\"]",
                AvailableLanguagesJson = "[\"English\",\"العربية\",\"اردو\",\"简体中文\"]",
                DefaultCurrency = "USD",
                DefaultLanguage = "English"
            };

            return View(topBar);
        }

        // POST: /Settings/TopBar
        [HttpPost]
        public IActionResult TopBar(TopBarSettings model)
        {
            var existing = _context.TopBarSettings.FirstOrDefault();

            if (existing == null)
            {
                _context.TopBarSettings.Add(model);
            }
            else
            {
                existing.PromoMessagesJson = model.PromoMessagesJson;
                existing.AvailableCurrenciesJson = model.AvailableCurrenciesJson;
                existing.AvailableLanguagesJson = model.AvailableLanguagesJson;
                existing.DefaultCurrency = model.DefaultCurrency;
                existing.DefaultLanguage = model.DefaultLanguage;
            }

            _context.SaveChanges();
            TempData["Success"] = "Top bar settings saved!";
            return RedirectToAction("TopBar");
        }
    }
}