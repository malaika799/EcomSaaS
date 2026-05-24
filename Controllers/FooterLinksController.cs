// Controllers/FooterLinksController.cs
using EcomSaaS.Data;
using EcomSaaS.Models;
using Microsoft.AspNetCore.Mvc;

namespace EcomSaaS.Controllers
{
    public class FooterLinksController : Controller
    {
        private readonly AppDbContext _context;

        public FooterLinksController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var links = _context.FooterLinks
                .OrderBy(f => f.Column)
                .ThenBy(f => f.SortOrder)
                .ToList();
            return View(links);
        }

        public IActionResult Create() => View();

        [HttpPost]
        public IActionResult Create(FooterLink model)
        {
            if (!ModelState.IsValid) return View(model);
            _context.FooterLinks.Add(model);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var link = _context.FooterLinks.Find(id);
            if (link == null) return NotFound();
            return View(link);
        }

        [HttpPost]
        public IActionResult Edit(FooterLink model)
        {
            if (!ModelState.IsValid) return View(model);
            _context.FooterLinks.Update(model);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var link = _context.FooterLinks.Find(id);
            if (link != null)
            {
                _context.FooterLinks.Remove(link);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}