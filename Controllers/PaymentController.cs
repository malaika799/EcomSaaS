using EcomSaaS.Data;
using EcomSaaS.Helpers;
using EcomSaaS.Hubs;
using EcomSaaS.Models;
using EcomSaaS.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Stripe;
using Stripe.Checkout;

namespace EcomSaaS.Controllers
{
    public class PaymentController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IHubContext<NotificationHub> _hub;
        private readonly StripeService _stripeService;

        public PaymentController( AppDbContext context, IHubContext<NotificationHub> hub, StripeService stripeService)
        {

            _context = context;
            _hub = hub;
            _stripeService = stripeService;
        }

        [HttpGet]
        public IActionResult CreateCheckoutSession(long amount, int orderId)
        {
            _stripeService.ConfigureStripe();

            var options = new SessionCreateOptions
            {
                PaymentMethodTypes = new List<string> { "card" },
                LineItems = new List<SessionLineItemOptions>
                {
                    new SessionLineItemOptions
                    {
                        PriceData = new SessionLineItemPriceDataOptions
                        {
                            UnitAmount = amount,
                            Currency = "usd",
                            ProductData = new SessionLineItemPriceDataProductDataOptions
                            {
                                Name = "EcomSaaS Order #" + orderId,
                            },
                        },
                        Quantity = 1,
                    },
                },
                Mode = "payment",

                // ✅ NEW: pass session_id back from Stripe
                SuccessUrl = Url.Action("PaymentSuccess", "Payment", new { id = orderId }, Request.Scheme)
                    + "?session_id={CHECKOUT_SESSION_ID}",

                CancelUrl = Url.Action("Checkout", "Home", null, Request.Scheme),
            };

            var service = new SessionService();
            Session session = service.Create(options);

            return Redirect(session.Url);
        }

        public async Task<IActionResult> PaymentSuccess(int id, string session_id)
        {
            var order = await _context.Orders.FirstOrDefaultAsync(o => o.OrderId == id);

            if (order != null)
            {
                var service = new SessionService();

                // ✅ NEW: get session_id from query string
                var sessionId = Request.Query["session_id"].ToString();

                // ✅ NEW: retrieve Stripe session
                var session = service.Get(sessionId);

                // Update order
                order.OrderStatus = "Processing";

                var existingPayment = await _context.Payments
                    .FirstOrDefaultAsync(p => p.OrderId == order.OrderId && p.PaymentMethod == "Stripe");

                    if (existingPayment == null)
                    {
                        var payment = new Payment
                        {
                            OrderId = order.OrderId,
                            TransactionId = session.PaymentIntentId,
                            Amount = order.TotalAmount,
                            PaymentMethod = "Stripe",
                            PaymentStatus = "Paid",
                            PaymentDate = DateTime.Now,
                        };

                        _context.Payments.Add(payment);
                    }

                await _context.SaveChangesAsync();

                // Admin Notification
                var adminNotification = new AdminNotification
                {
                    Title = "New Paid Order",
                    Message = $"Stripe Order #{order.OrderId} placed by {order.FirstName} {order.LastName}",
                    OrderId = order.OrderId,
                    IsRead = false,
                    CreatedAt = DateTime.Now
                };

                _context.AdminNotifications.Add(adminNotification);
                await _context.SaveChangesAsync();

                // SignalR Notification
                await _hub.Clients.All.SendAsync("ReceiveNotification");

                // Clear Cart
                HttpContext.Session.Remove("Cart");
                HttpContext.Session.Remove("CartWithQuantity");

                return RedirectToAction("ThankYou", "Home", new { id = order.OrderId });
            }

            return RedirectToAction("Index", "Home");
        }
    }
}