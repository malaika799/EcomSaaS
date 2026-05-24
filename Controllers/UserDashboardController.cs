using EcomSaaS.Data;
using EcomSaaS.Models;
using EcomSaaS.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Rotativa.AspNetCore;

namespace EcomSaaS.Controllers
{
    [Authorize]
    public class UserDashboardController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public UserDashboardController(
            UserManager<ApplicationUser> userManager,
            AppDbContext context,
            IWebHostEnvironment env)
        {
            _userManager = userManager;
            _context = context;
            _env = env;
        }
        //=====Dashboard====//
        public async Task<IActionResult> Dashboard()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Account");

            var now = DateTime.Now;
            string greeting;

            if (now.Hour < 12)
                greeting = "Good Morning";
            else if (now.Hour < 14)
                greeting = "Good Noon";
            else if (now.Hour < 17)
                greeting = "Good Afternoon";
            else if (now.Hour < 20)
                greeting = "Good Evening";
            else
                greeting = "Good Night";

            ViewBag.Greeting = greeting;
            ViewBag.CurrentTime = now.ToString("hh:mm tt");
            ViewBag.CurrentDate = now.ToString("dddd, dd MMMM yyyy");

            var orders = await _context.Orders
                .Where(o => o.Email == user.Email)
                .ToListAsync();

            // ===== NEW CODE (Last 7 Days Revenue Calculation) =====
            var last7Days = Enumerable.Range(0, 7)
                .Select(i => DateTime.Today.AddDays(-6 + i))
                .ToList();

            var receivedRevenue = new List<decimal>();
            var outstandingRevenue = new List<decimal>();

            foreach (var day in last7Days)
            {
                receivedRevenue.Add(
                    orders.Where(o =>
                        o.OrderDate.Date == day &&
                        o.OrderStatus == "Completed")
                    .Sum(o => o.TotalAmount)
                );

                outstandingRevenue.Add(
                    orders.Where(o =>
                        o.OrderDate.Date == day &&
                        o.OrderStatus == "Pending")
                    .Sum(o => o.TotalAmount)
                );
            }
            // ===== END NEW CODE =====

            var model = new DashboardViewModel
            {
                User = user,
                TotalOrders = orders.Count,
                TotalAmount = orders.Sum(o => o.TotalAmount),
                PendingOrders = orders.Count(o => o.OrderStatus == "Pending"),
                CompletedOrders = orders.Count(o => o.OrderStatus == "Completed"),

                // ===== NEW CODE (Bind Chart Data) =====
                Days = last7Days.Select(d => d.ToString("ddd")).ToList(),
                ReceivedRevenue = receivedRevenue,
                OutstandingRevenue = outstandingRevenue
            };

            return View(model);
        }



        // User Settings Page
        public async Task<IActionResult> Settings()
        {
            var user = await _userManager.GetUserAsync(User);
            return View(user);
        }

        // Save Settings
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateSettings(
            string firstName,
            string lastName,
            string newEmail,
            string phoneNumber,
            string address,
            string city,
            string country,
            string newPassword,
            IFormFile? profileImage)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Json(new { success = false, message = "User not found" });

            // -------------------
            // Update ApplicationUser
            // -------------------
            user.FirstName = firstName;
            user.LastName = lastName;
            user.Email = newEmail;
            user.UserName = newEmail;
            user.PhoneNumber = phoneNumber;
            user.Address = address;
            user.City = city;
            user.Country = country;

            // Upload profile image
            if (profileImage != null && profileImage.Length > 0)
            {
                var folder = Path.Combine(_env.WebRootPath, "uploads/users");
                Directory.CreateDirectory(folder);

                var fileName = Guid.NewGuid() + Path.GetExtension(profileImage.FileName);
                var path = Path.Combine(folder, fileName);

                using var stream = new FileStream(path, FileMode.Create);
                await profileImage.CopyToAsync(stream);

                user.ProfileImage = "/uploads/users/" + fileName;
            }

            // Update password if provided
            if (!string.IsNullOrWhiteSpace(newPassword))
            {
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                var result = await _userManager.ResetPasswordAsync(user, token, newPassword);
                if (!result.Succeeded)
                {
                    return Json(new
                    {
                        success = false,
                        message = result.Errors.First().Description
                    });
                }
            }

            await _userManager.UpdateAsync(user);

            // -------------------
            // Update or Create Customer
            // -------------------
            Customer customer;
            if (user.CustomerId.HasValue)
            {
                customer = await _context.Customers
                    .FirstOrDefaultAsync(c => c.Id == user.CustomerId.Value);
            }
            else
            {
                customer = new Customer
                {
                    AddedDateTime = DateTime.Now,
                    OpeningBalance = 0
                };
                _context.Customers.Add(customer);
            }

            customer.Name = $"{firstName} {lastName}";
            customer.Email = newEmail;
            customer.PhoneNumber = phoneNumber;
            customer.Address = address;
            customer.City = city;
            customer.Country = country;
            customer.UpdatedDateTime = DateTime.Now;

            await _context.SaveChangesAsync();

            // Link customer to user if not linked
            if (!user.CustomerId.HasValue)
            {
                user.CustomerId = customer.Id;
                await _userManager.UpdateAsync(user);
            }

            return Json(new
            {
                success = true,
                message = "Profile updated successfully",
                redirectUrl = Url.Action("Dashboard", "UserDashboard")
            });
        }



        // ===============================
        // USER ORDERS PAGE
        // ===============================
        [Authorize]
        public async Task<IActionResult> Orders()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Account");

            // Match orders by logged-in user's email
            var orders = await _context.Orders
                .Include(o => o.OrderItems)
                .Where(o => o.Email == user.Email)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return View(orders);
        }


        // 🟢 TRACK ORDER
        public async Task<IActionResult> TrackOrder(int id)
        {
            var order = await _context.Orders
                .Include(o => o.Shipping)
                .FirstOrDefaultAsync(o => o.OrderId == id);

            if (order == null)
                return NotFound();

            return View(order);
        }

        [Authorize]
        public async Task<IActionResult> OrderDetails(int id)
        {
            var user = await _userManager.GetUserAsync(User);

            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.OrderId == id && o.Email == user.Email);

            if (order == null)
                return NotFound();

            return View(order);
        }


        [Authorize]
        public async Task<IActionResult> Invoice(int id)
        {
            var user = await _userManager.GetUserAsync(User);

            var order = await _context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o => o.OrderId == id && o.Email == user.Email);

            if (order == null)
                return NotFound();

            // Generate PDF
            return new ViewAsPdf("Invoice", order)
            {
                FileName = $"Invoice_Order_{order.OrderId}.pdf",
                PageSize = Rotativa.AspNetCore.Options.Size.A4,
                PageMargins = new Rotativa.AspNetCore.Options.Margins(20, 10, 20, 10),
                PageOrientation = Rotativa.AspNetCore.Options.Orientation.Portrait
            };
        }



        //======Reports==========
        [Authorize]
        public async Task<IActionResult> Reports()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Account");

            var orders = await _context.Orders
                .Where(o => o.Email == user.Email)
                .ToListAsync();

            var model = new ReportViewModel
            {
                TotalOrders = orders.Count,
                TotalAmount = orders.Sum(o => o.TotalAmount),
                PendingOrders = orders.Count(o => o.OrderStatus == "Pending"),
                CompletedOrders = orders.Count(o => o.OrderStatus == "Completed"),
                MonthlyReports = orders
                    .GroupBy(o => o.OrderDate.ToString("MMM yyyy"))
                    .Select(g => new MonthlyReport
                    {
                        Month = g.Key,
                        Total = g.Sum(x => x.TotalAmount)
                    })
                    .ToList()
            };

            return View(model);
        }




    }
}