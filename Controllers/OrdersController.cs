using EcomSaaS.Data;
using EcomSaaS.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Net.Mail;
using static NuGet.Packaging.PackagingConstants;

namespace EcomSaaS.Controllers
{
    [Authorize(Roles = "Admin")]
    public class OrdersController : Controller
    {
        private readonly AppDbContext _context;

        public OrdersController(AppDbContext context)
        {
            _context = context;
        }

        // Main Index Page (View Only)
        public IActionResult Index()
        {
            return View();
        }

        // AJAX: Load Orders List
        [HttpGet]
        public async Task<IActionResult> GetOrders()
        {
            var orders = await _context.Orders
                .Include(o => o.OrderItems)
                .Include(o => o.Payment)
                .OrderByDescending(o => o.OrderDate)
                .Select(o => new
                {
                    o.OrderId,
                    Customer = o.FirstName + " " + o.LastName,
                    o.Email,
                    o.Phone,
                    o.PaymentMethod,
                    // ✅ NEW: Payment Status (SAFE NULL HANDLING)
                    PaymentStatus = o.Payment != null ? o.Payment.PaymentStatus : "Pending",

                    o.OrderStatus,
                    Date = o.OrderDate.ToString("yyyy-MM-dd"),
                    Items = o.OrderItems.Count,
                    Total = o.TotalAmount.ToString("N2")
                })
                .ToListAsync();

            return Json(orders);
        }

        // GET: Orders/Details/5
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .Include(o => o.Payment)
                .Include(o => o.Shipping)
                .FirstOrDefaultAsync(o => o.OrderId == id);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        // GET: Orders/Delete/5
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.OrderId == id);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        // ✅ POST: Orders/DeleteConfirmed/5
        [HttpPost, ActionName("DeleteConfirmed")]
        [ValidateAntiForgeryToken] // Ensure anti-forgery token validation
        public async Task<IActionResult> DeleteConfirmed(int id) // <-- parameter name must match form input
        {
            // Fetch order including order items
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.OrderId == id);

            if (order != null)
            {
                // Delete related order items first
                _context.OrderItems.RemoveRange(order.OrderItems);
                // Then delete the order
                _context.Orders.Remove(order);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Order deleted successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "Order not found.";
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Orders/PendingOrders
        public IActionResult PendingOrders()
        {
            return View("Pending");
        }

        // AJAX: Load Pending Orders
        [HttpGet]
        public async Task<IActionResult> GetPendingOrders()
        {
            var orders = await _context.Orders
                .Include(o => o.OrderItems)
                .Where(o => o.OrderStatus == "Pending") // Only pending orders
                .OrderByDescending(o => o.OrderDate)
                .Select(o => new
                {
                    o.OrderId,
                    Customer = o.FirstName + " " + o.LastName,
                    o.Email,
                    o.Phone,
                    o.PaymentMethod,
                    o.OrderStatus,
                    Date = o.OrderDate.ToString("yyyy-MM-dd"),
                    Items = o.OrderItems.Count,
                    Total = o.TotalAmount.ToString("N2")
                })
                .ToListAsync();

            return Json(orders);
        }



        // GET: Orders/CompletedOrders
        public IActionResult CompletedOrders()
        {
            return View("Completed");
        }

        // AJAX: Load Completed Orders
        [HttpGet]
        public async Task<IActionResult> GetCompletedOrders()
        {
            var orders = await _context.Orders
                .Include(o => o.OrderItems)
                .Where(o => o.OrderStatus == "Completed") // Only completed orders
                .OrderByDescending(o => o.OrderDate)
                .Select(o => new
                {
                    o.OrderId,
                    Customer = o.FirstName + " " + o.LastName,
                    o.Email,
                    o.Phone,
                    o.PaymentMethod,
                    o.OrderStatus,
                    Date = o.OrderDate.ToString("yyyy-MM-dd"),
                    Items = o.OrderItems.Count,
                    Total = o.TotalAmount.ToString("N2")
                })
                .ToListAsync();

            return Json(orders);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            var order = await _context.Orders.FindAsync(id);

            if (order == null)
                return NotFound();

            order.OrderStatus = status;
            await _context.SaveChangesAsync();

            return Json(new { success = true, message = "Order status updated successfully!" });
        }

        /*[HttpPost]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            var order = await _context.Orders.FirstOrDefaultAsync(o => o.OrderId == id);

            if (order == null)
                return Json(new { success = false, message = "Order not found." });

            string oldStatus = order.OrderStatus;

            order.OrderStatus = status;
            await _context.SaveChangesAsync();

            // =====================
            // SEND EMAIL TO CUSTOMER
            // =====================
            try
            {
                var smtp = new SmtpClient("smtp.gmail.com")
                {
                    Port = 587,
                    Credentials = new NetworkCredential("YOUR_EMAIL@gmail.com", "YOUR_APP_PASSWORD"),
                    EnableSsl = true
                };

                string subject = $"Your Order #{order.OrderId} Status Updated";
                string body = $@"
            Hello {order.FirstName},<br><br>
            Your order status has changed from <b>{oldStatus}</b> to <b>{status}</b>.<br><br>
            Thank you for shopping with us!<br>
        ";

                var mail = new MailMessage();
                mail.From = new MailAddress("YOUR_EMAIL@gmail.com", "Ecommerce Store");
                mail.To.Add(order.Email);
                mail.Subject = subject;
                mail.Body = body;
                mail.IsBodyHtml = true;

                await smtp.SendMailAsync(mail);
            }
            catch (Exception ex)
            {
                // Email fail but do not stop process
                Console.WriteLine("Email Error: " + ex.Message);
            }

            return Json(new { success = true, message = "Order status updated successfully!" });
        }*/





        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.OrderId == id);

            if (order == null)
                return NotFound();

            return View(order);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Order model)
        {
            if (!ModelState.IsValid)
            {
                model.OrderItems = await _context.OrderItems
                    .Where(x => x.OrderId == model.OrderId)
                    .ToListAsync();

                return View(model);
            }

            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.OrderId == model.OrderId);

            if (order == null)
                return NotFound();

            // Update order info
            order.FirstName = model.FirstName;
            order.LastName = model.LastName;
            order.Email = model.Email;
            order.Phone = model.Phone;
            order.Address = model.Address;
            order.City = model.City;
            order.Country = model.Country;
            order.PaymentMethod = model.PaymentMethod;
            order.OrderStatus = model.OrderStatus;

            // Update quantities ONLY
            foreach (var postedItem in model.OrderItems)
            {
                var dbItem = order.OrderItems
                    .FirstOrDefault(x => x.OrderItemId == postedItem.OrderItemId);

                if (dbItem != null)
                {
                    dbItem.Quantity = postedItem.Quantity;
                }
            }

            // Recalculate totals
            order.Subtotal = order.OrderItems.Sum(x => x.Price * x.Quantity);
            order.TotalAmount = order.Subtotal - order.DiscountAmount;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Order updated successfully!";
            return RedirectToAction(nameof(Index));
        }


        [HttpPost]
        public async Task<IActionResult> CreateShipping(int orderId, string carrier, string trackingNumber)
        {
            var order = await _context.Orders.FindAsync(orderId);

            if (order == null)
                return NotFound();

            var shipping = new Shipping
            {
                OrderId = orderId,
                Carrier = carrier,
                TrackingNumber = trackingNumber,
                ShippedDate = DateTime.Now,
                ShippingStatus = "Shipped"
            };

            _context.Shippings.Add(shipping);

            // Optional: update order status
            order.OrderStatus = "Shipped";

            await _context.SaveChangesAsync();

            return Json(new { success = true });
        }

    }
}
