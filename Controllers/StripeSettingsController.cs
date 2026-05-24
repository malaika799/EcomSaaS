using EcomSaaS.Data;
using EcomSaaS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class StripeSettingsController : Controller
{
    private readonly AppDbContext _context;

    public StripeSettingsController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var settings = await _context.DefaultSettings.FirstOrDefaultAsync();
        return View(settings);
    }

    [HttpPost]
    public async Task<IActionResult> Index(DefaultSettings model)
    {
        var settings = await _context.DefaultSettings.FirstOrDefaultAsync();

        settings.StripePublishableKey = model.StripePublishableKey;
        settings.StripeSecretKey = model.StripeSecretKey;
        settings.StripeWebhookSecret = model.StripeWebhookSecret;
        settings.IsStripeEnabled = model.IsStripeEnabled;
        settings.IsStripeLive = model.IsStripeLive;

        await _context.SaveChangesAsync();

        TempData["success"] = "Stripe Settings Updated!";
        return RedirectToAction("Index");
    }
}