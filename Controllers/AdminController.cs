using System.IO;
using ClosedXML.Excel;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using EcomSaaS.Data;
using EcomSaaS.Hubs;
using EcomSaaS.Models;
using EcomSaaS.Models.Dashboard;
using EcomSaaS.Models.ViewModels;
using EcomSaaS.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace EcomSaaS.Controllers
{
    public class AdminController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IWebHostEnvironment _env;
        private readonly EmailService _emailService;
        private readonly AppDbContext _context;
        private readonly IHubContext<NotificationHub> _hub;

        public AdminController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IWebHostEnvironment env,
            EmailService emailService,
            AppDbContext context,
            IHubContext<NotificationHub> hub)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _env = env;
            _emailService = emailService;
            _context = context;
            _hub = hub;
        }

        // ================= PAYMENTS =================
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Payments()
        {
            var payments = await _context.Payments
                .Include(p => p.Order)
                .OrderByDescending(p => p.PaymentDate)
                .ToListAsync();

            return View(payments);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetPayments()
        {
            var payments = await _context.Payments
                .Include(p => p.Order)
                .OrderByDescending(p => p.PaymentDate)
                .Select(p => new
                {
                    id = p.Id,
                    orderId = p.OrderId,
                    customer = p.Order.FirstName + " " + p.Order.LastName,
                    amount = p.Amount,
                    method = p.PaymentMethod,
                    transactionId = p.TransactionId,
                    status = p.PaymentStatus == "Completed" ? "Paid" :
                         p.PaymentStatus == "Pending" ? "Pending" :
                         p.PaymentStatus == "Failed" ? "Failed" :
                         p.PaymentStatus,
                    date = p.PaymentDate.ToString("yyyy-MM-dd HH:mm")
                })
                .ToListAsync();

            return Json(payments);
        }

        [HttpGet]
        public async Task<IActionResult> GetAdminInfo()
        {
            var user = await _userManager.GetUserAsync(User);

            return Json(new
            {
                fullName = $"{user.FirstName} {user.LastName}",
                image = string.IsNullOrEmpty(user.ProfileImage)
                    ? "/images/avatar.png"
                    : user.ProfileImage
            });
        }


        // ---------------- DASHBOARD ----------------

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Dashboard()
        {
            var user = await _userManager.GetUserAsync(User);

            ViewBag.AdminName = user != null
                ? $"{user.FirstName} {user.LastName}"
                : "Admin";

            return View();
        }

        // ---------------- SETTINGS ----------------
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Settings()
        {
            var user = await _userManager.GetUserAsync(User);
            return View(user);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateSettings(string firstName, string lastName, string newEmail, string newPassword, IFormFile? profileImage)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Json(new { success = false, message = "User not found." });

            if (!string.IsNullOrEmpty(firstName)) user.FirstName = firstName;
            if (!string.IsNullOrEmpty(lastName)) user.LastName = lastName;
            if (!string.IsNullOrEmpty(newEmail)) user.Email = newEmail;

            if (profileImage != null)
            {
                var folder = Path.Combine(_env.WebRootPath, "uploads/admins");
                if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);

                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(profileImage.FileName)}";
                var filePath = Path.Combine(folder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                    await profileImage.CopyToAsync(stream);

                user.ProfileImage = "/uploads/admins/" + fileName;
            }

            if (!string.IsNullOrEmpty(newPassword))
            {
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                var passResult = await _userManager.ResetPasswordAsync(user, token, newPassword);
                if (!passResult.Succeeded) return Json(new { success = false, message = "Password update failed." });
            }

            await _userManager.UpdateAsync(user);
            return Json(new { success = true, message = "Settings updated successfully!" });
        }

        // ---------------- LOGOUT ----------------
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        //---------------- GET NOTIFICATIONS -----------------
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> GetNotifications()
        {
            var notificationsFromDb = await _context.AdminNotifications
                .OrderByDescending(n => n.CreatedAt)
                .Take(10)
                .ToListAsync();

            var notifications = notificationsFromDb.Select(n =>
            {
                string customerName = "Customer";

                if (!string.IsNullOrEmpty(n.Message) && n.Message.Contains("by"))
                    customerName = n.Message.Split("by").Last().Trim();

                var customerImage = _context.Users
                    .Where(u => n.Message.Contains(u.Email))
                    .Select(u => u.ProfileImage)
                    .FirstOrDefault();

                return new
                {
                    n.Id,
                    n.Title,
                    n.Message,
                    n.IsRead,
                    n.OrderId,
                    Time = n.CreatedAt.ToString("hh:mm tt"),
                    CustomerName = customerName,
                    ProfileImage = customerImage,
                    FirstLetter = customerName.Substring(0, 1).ToUpper()
                };
            }).ToList();

            var unreadCount = await _context.AdminNotifications.CountAsync(n => !n.IsRead);

            return Json(new { notifications, unreadCount });
        }


        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> MarkNotificationRead(int id)
        {
            var notification = await _context.AdminNotifications.FindAsync(id);
            if (notification == null) return NotFound();

            notification.IsRead = true;
            await _context.SaveChangesAsync();
            return Ok();
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> MarkAllNotificationsRead()
        {
            var unreadNotifications = await _context.AdminNotifications.Where(n => !n.IsRead).ToListAsync();
            unreadNotifications.ForEach(n => n.IsRead = true);
            await _context.SaveChangesAsync();
            return Ok();
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> DeleteAllNotifications()
        {
            var allNotifications = await _context.AdminNotifications.ToListAsync();
            _context.AdminNotifications.RemoveRange(allNotifications);
            await _context.SaveChangesAsync();
            return Ok();
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> ToggleNotificationRead(int id)
        {
            var notification = await _context.AdminNotifications.FindAsync(id);
            if (notification == null) return NotFound();

            notification.IsRead = !notification.IsRead;
            await _context.SaveChangesAsync();
            return Ok(new { isRead = notification.IsRead });
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> DeleteNotification(int id)
        {
            var notification = await _context.AdminNotifications.FindAsync(id);
            if (notification == null) return NotFound();

            _context.AdminNotifications.Remove(notification);
            await _context.SaveChangesAsync();
            return Ok();
        }

        // ---------------- ALL NOTIFICATIONS PAGE ----------------
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Notifications()
        {
            var notifications = await _context.AdminNotifications.OrderByDescending(n => n.CreatedAt).ToListAsync();
            return View(notifications);
        }

        // ---------------- SEND SIGNALR NOTIFICATION ----------------
        public async Task SendNotificationToAllClients()
        {
            await _hub.Clients.All.SendAsync("ReceiveNotification");
        }

        // ================= DASHBOARD STATS =================
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> GetDashboardStats(DateTime? startDate, DateTime? endDate)
        {
            var start = startDate ?? DateTime.MinValue;
            var end = endDate?.AddDays(1) ?? DateTime.MaxValue; // inclusive end

            int invoiceTableCount = await _context.Invoices
                .CountAsync(i => i.CreatedAt >= start && i.CreatedAt < end);

            var coveredNumbers = await _context.Invoices
                .Where(i => i.InvoiceNumber != null && i.InvoiceNumber != "")
                .Select(i => i.InvoiceNumber)
                .ToListAsync();

            var allOrders = await _context.Orders
                .Where(o => o.OrderDate >= start && o.OrderDate < end)
                .ToListAsync();

            int orderCount = allOrders.Count(o => !coveredNumbers.Contains("INV-" + o.OrderId));
            int totalInvoices = invoiceTableCount + orderCount;

            var stats = new DashboardStatsDto
            {
                TotalProducts = await _context.Products.CountAsync(),
                ActiveProducts = await _context.Products.CountAsync(p => p.IsActive),
                LowStockProducts = await _context.Products.CountAsync(p => p.StockQuantity <= 5),
                TotalCustomers = await _context.Orders
                                       .Where(o => o.OrderDate >= start && o.OrderDate < end)
                                       .Select(o => o.Email).Distinct().CountAsync(),
                TotalOrders = totalInvoices,
                TotalRevenue = await _context.Orders
                                   .Where(o => o.OrderDate >= start && o.OrderDate < end)
                                   .SumAsync(o => (decimal?)o.TotalAmount) ?? 0
            };

            return Json(stats);
        }

        // ================= SALES ANALYTICS (date-filtered) =================
        [HttpGet]
        public async Task<IActionResult> GetSalesAnalytics(DateTime? startDate, DateTime? endDate)
        {
            var start = startDate ?? DateTime.MinValue;
            var end = endDate?.AddDays(1) ?? DateTime.MaxValue;

            var totalSales = await _context.Orders
                .Where(o => o.OrderDate >= start && o.OrderDate < end)
                .SumAsync(o => (decimal?)o.TotalAmount) ?? 0;

            return Json(new
            {
                totalSales,
                TotalPurchase = 0,
                TotalExpenses = 0,
                TotalCredits = 0
            });
        }

        // ================= INVOICE STATS (date-filtered) =================
        [HttpGet]
        public async Task<IActionResult> GetInvoiceStats(DateTime? startDate, DateTime? endDate)
        {
            var start = startDate ?? DateTime.MinValue;
            var end = endDate?.AddDays(1) ?? DateTime.MaxValue;

            decimal invoiced = await _context.Orders
                .Where(o => o.OrderDate >= start && o.OrderDate < end)
                .SumAsync(o => (decimal?)o.TotalAmount) ?? 0;

            decimal received = await _context.Payments
                .Where(p => p.PaymentStatus == "Paid"
                         && p.PaymentDate >= start && p.PaymentDate < end)
                .SumAsync(p => (decimal?)p.Amount) ?? 0;

            decimal outstanding = Math.Max(0, invoiced - received);

            var overdueOrders = await _context.Orders
                .Where(o => o.OrderDate >= start && o.OrderDate < end
                         && o.OrderDate <= DateTime.Now.AddDays(-7))
                .ToListAsync();

            decimal overdue = 0;
            foreach (var order in overdueOrders)
            {
                decimal paid = await _context.Payments
                    .Where(p => p.OrderId == order.OrderId && p.PaymentStatus == "Completed")
                    .SumAsync(p => (decimal?)p.Amount) ?? 0;
                decimal due = order.TotalAmount - paid;
                if (due > 0) overdue += due;
            }

            return Json(new { invoiced, received, outstanding, overdue });
        }

        // ================= RECENT INVOICES (date-filtered) =================
        [HttpGet]
        public async Task<IActionResult> GetRecentInvoices(DateTime? startDate, DateTime? endDate)
        {
            var start = startDate ?? DateTime.MinValue;
            var end = endDate?.AddDays(1) ?? DateTime.MaxValue;

            var result = new List<object>();

            var invoices = await _context.Invoices
                .Where(i => i.CreatedAt >= start && i.CreatedAt < end)
                .OrderByDescending(i => i.CreatedAt)
                .Take(10).ToListAsync();

            foreach (var inv in invoices)
            {
                string? customerImage = await _context.Users
                    .Where(u => u.Email == inv.CustomerEmail)
                    .Select(u => u.ProfileImage).FirstOrDefaultAsync();

                result.Add(new
                {
                    orderId = inv.Id,
                    customerName = inv.CustomerName ?? "—",
                    customerImage,
                    createdAt = inv.CreatedAt,
                    totalAmount = inv.TotalAmount,
                    paidAmount = 0m,
                    paymentMode = inv.PaymentMethod ?? "—",
                    dueDate = inv.DueDate ?? inv.CreatedAt.AddDays(7),
                    status = inv.Status ?? "Unpaid"
                });
            }

            var coveredNumbers = new HashSet<string>(
                invoices.Select(i => i.InvoiceNumber ?? "").Where(n => n != ""));

            var orders = await _context.Orders
                .Where(o => o.OrderDate >= start && o.OrderDate < end)
                .OrderByDescending(o => o.OrderDate)
                .Take(10).ToListAsync();

            foreach (var o in orders)
            {
                if (coveredNumbers.Contains("INV-" + o.OrderId)) continue;

                decimal paidAmount = await _context.Payments
                    .Where(p => p.OrderId == o.OrderId && p.PaymentStatus == "Paid")
                    .SumAsync(p => (decimal?)p.Amount) ?? 0;

                string? customerImage = await _context.Users
                    .Where(u => u.Email == o.Email)
                    .Select(u => u.ProfileImage).FirstOrDefaultAsync();

                result.Add(new
                {
                    orderId = o.OrderId,
                    customerName = o.FirstName + " " + o.LastName,
                    customerImage,
                    createdAt = o.OrderDate,
                    totalAmount = o.TotalAmount,
                    paidAmount,
                    paymentMode = o.PaymentMethod ?? "—",
                    dueDate = o.OrderDate.AddDays(7),
                    status = paidAmount >= o.TotalAmount ? "Paid"
                                  : o.OrderDate.AddDays(7) < DateTime.Now ? "Overdue"
                                  : paidAmount > 0 ? "Partially Paid"
                                  : "Unpaid"
                });
            }

            return Json(result.OrderByDescending(x => ((dynamic)x).createdAt).Take(10).ToList());
        }

        // ================= RECENT TRANSACTIONS (date-filtered) =================
        [HttpGet]
        public async Task<IActionResult> GetRecentTransactions(DateTime? startDate, DateTime? endDate)
        {
            var start = startDate ?? DateTime.MinValue;
            var end = endDate?.AddDays(1) ?? DateTime.MaxValue;

            var transactions = await _context.Payments
                .Include(p => p.Order)
                .Where(p => p.PaymentDate >= start && p.PaymentDate < end)
                .OrderByDescending(p => p.PaymentDate)
                .Take(20).ToListAsync();

            var today = DateTime.Today;
            var yesterday = today.AddDays(-1);

            var result = transactions.Select(p => new
            {
                customerName = p.Order.FirstName + " " + p.Order.LastName,
                invoiceId = p.OrderId,
                amount = p.Amount,
                status = p.PaymentStatus,
                date = p.PaymentDate,
                group = p.PaymentDate.Date == today ? "Today"
                              : p.PaymentDate.Date == yesterday ? "Yesterday"
                              : "Older",
                customerImage = _context.Users
                                    .Where(u => u.Email == p.Order.Email)
                                    .Select(u => u.ProfileImage)
                                    .FirstOrDefault()
            }).ToList();

            return Json(result);
        }


        // ================= EXPORT DASHBOARD SUMMARY =================
        [HttpGet]
        public async Task<IActionResult> ExportDashboard(
            string format = "pdf",
            DateTime? startDate = null,
            DateTime? endDate = null)
        {
            var start = startDate ?? DateTime.MinValue;
            var end = endDate?.AddDays(1) ?? DateTime.MaxValue;

            string dateLabel = startDate.HasValue && endDate.HasValue
                ? $"{startDate:dd MMM yyyy} – {endDate:dd MMM yyyy}"
                : "All Time";

            // ── Gather stats ──────────────────────────────────────────────
            decimal totalSales = await _context.Orders
                .Where(o => o.OrderDate >= start && o.OrderDate < end)
                .SumAsync(o => (decimal?)o.TotalAmount) ?? 0;

            int totalInvoices = await _context.Invoices
                .CountAsync(i => i.CreatedAt >= start && i.CreatedAt < end);

            int totalCustomers = await _context.Orders
                .Where(o => o.OrderDate >= start && o.OrderDate < end)
                .Select(o => o.Email).Distinct().CountAsync();

            int activeProducts = await _context.Products.CountAsync(p => p.IsActive);
            int lowStockProducts = await _context.Products.CountAsync(p => p.StockQuantity <= 5);

            decimal received = await _context.Payments
                .Where(p => p.PaymentStatus == "Paid"
                         && p.PaymentDate >= start && p.PaymentDate < end)
                .SumAsync(p => (decimal?)p.Amount) ?? 0;

            decimal outstanding = Math.Max(0, totalSales - received);

            // ── Sections ──────────────────────────────────────────────────
            var sections = new (string Title, (string Label, string Value)[] Rows)[]
            {
        ("Overview", new[]
        {
            ("Total Invoices",  totalInvoices.ToString()),
            ("Total Customers", totalCustomers.ToString()),
            ("Active Products", activeProducts.ToString()),
            ("Low Stock",       lowStockProducts.ToString())
        }),
        ("Sales Analytics", new[]
        {
            ("Total Sales", $"${totalSales:N2}"),
            ("Purchase",    "$0.00"),
            ("Expenses",    "$0.00"),
            ("Credits",     "$0.00")
        }),
        ("Invoice Statistics", new[]
        {
            ("Invoiced",     $"${totalSales:N2}"),
            ("Received",     $"${received:N2}"),
            ("Outstanding",  $"${outstanding:N2}"),
            ("Overdue",      "$0.00")
        })
            };

            // ── EXCEL ─────────────────────────────────────────────────────
            if (format == "excel")
            {
                using var wb = new XLWorkbook();
                var ws = wb.Worksheets.Add("Dashboard Summary");

                // Title
                ws.Cell(1, 1).Value = "Dashboard Summary Report";
                ws.Cell(1, 1).Style.Font.Bold = true;
                ws.Cell(1, 1).Style.Font.FontSize = 16;
                ws.Cell(1, 1).Style.Font.FontColor = XLColor.FromHtml("#4A00E0");
                ws.Range(1, 1, 1, 2).Merge();

                ws.Cell(2, 1).Value = $"Period: {dateLabel}";
                ws.Cell(2, 1).Style.Font.Italic = true;
                ws.Cell(2, 1).Style.Font.FontColor = XLColor.Gray;
                ws.Range(2, 1, 2, 2).Merge();

                int row = 4;
                foreach (var section in sections)
                {
                    // Section header
                    ws.Cell(row, 1).Value = section.Title;
                    ws.Cell(row, 1).Style.Font.Bold = true;
                    ws.Cell(row, 1).Style.Fill.BackgroundColor = XLColor.FromHtml("#4A00E0");
                    ws.Cell(row, 1).Style.Font.FontColor = XLColor.White;
                    ws.Cell(row, 2).Style.Fill.BackgroundColor = XLColor.FromHtml("#4A00E0");
                    ws.Range(row, 1, row, 2).Merge();
                    row++;

                    bool alt = false;
                    foreach (var (label, value) in section.Rows)
                    {
                        ws.Cell(row, 1).Value = label;
                        ws.Cell(row, 2).Value = value;
                        if (alt)
                        {
                            ws.Cell(row, 1).Style.Fill.BackgroundColor = XLColor.FromHtml("#f3f4f6");
                            ws.Cell(row, 2).Style.Fill.BackgroundColor = XLColor.FromHtml("#f3f4f6");
                        }
                        alt = !alt;
                        row++;
                    }
                    row++; // gap between sections
                }

                ws.Columns().AdjustToContents();

                using var ms = new MemoryStream();
                wb.SaveAs(ms);
                ms.Position = 0;
                return File(ms.ToArray(),
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    $"Dashboard_{DateTime.Now:yyyyMMdd}.xlsx");
            }
            else // PDF
            {
                var pdfBytes = QuestPDF.Fluent.Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Size(QuestPDF.Helpers.PageSizes.A4);
                        page.Margin(40);
                        page.DefaultTextStyle(x => x.FontSize(11).FontFamily("Arial"));

                        page.Header().Column(col =>
                        {
                            col.Item().Row(row =>
                            {
                                row.RelativeItem().Column(c =>
                                {
                                    c.Item().Text("Dashboard Summary Report")
                                        .FontSize(22).Bold().FontColor("#4A00E0");
                                    c.Item().Text($"Period: {dateLabel}")
                                        .FontSize(10).FontColor("#6b7280").Italic();
                                    c.Item().Text($"Generated: {DateTime.Now:dd MMM yyyy HH:mm}")
                                        .FontSize(9).FontColor("#9ca3af");
                                });
                            });
                            col.Item().PaddingTop(10).LineHorizontal(1).LineColor("#e5e7eb");
                        });

                        page.Content().PaddingTop(20).Column(col =>
                        {
                            foreach (var section in sections)
                            {
                                col.Item().Background("#4A00E0").Padding(8)
                                    .Text(section.Title).Bold().FontColor("#ffffff").FontSize(13);

                                col.Item().Table(table =>
                                {
                                    table.ColumnsDefinition(cols =>
                                    {
                                        cols.RelativeColumn(3);
                                        cols.RelativeColumn(2);
                                    });

                                    bool alt = false;
                                    foreach (var (label, value) in section.Rows)
                                    {
                                        string bg = alt ? "#f9fafb" : "#ffffff";
                                        alt = !alt;

                                        IContainer Cell(IContainer c) =>
                                            c.Background(bg).Padding(8)
                                             .BorderBottom(1).BorderColor("#e5e7eb");

                                        table.Cell().Element(Cell).Text(label).FontColor("#374151");
                                        table.Cell().Element(Cell).AlignRight()
                                            .Text(value).Bold().FontColor("#111827");
                                    }
                                });

                                col.Item().PaddingBottom(16);
                            }
                        });

                        page.Footer().AlignCenter().Text(x =>
                        {
                            x.Span("Page ").FontSize(8).FontColor("#9ca3af");
                            x.CurrentPageNumber().FontSize(8).FontColor("#9ca3af");
                            x.Span(" of ").FontSize(8).FontColor("#9ca3af");
                            x.TotalPages().FontSize(8).FontColor("#9ca3af");
                        });
                    });
                }).GeneratePdf();

                return File(pdfBytes, "application/pdf",
                    $"Dashboard_{DateTime.Now:yyyyMMdd}.pdf");
            }
        }



        // ================= TOP CUSTOMERS =================
        [HttpGet]
        public async Task<IActionResult> GetTopCustomers()
        {
            var customers = await _context.Orders
                .GroupBy(o => new { o.Email, o.FirstName, o.LastName })
                .Select(g => new
                {
                    name = g.Key.FirstName + " " + g.Key.LastName,
                    email = g.Key.Email,                    // ✅ ADD THIS
                    invoiceCount = g.Count(),
                    outstanding = g.Sum(x => x.TotalAmount),
                    image = _context.Users
                        .Where(u => u.Email == g.Key.Email)
                        .Select(u => u.ProfileImage)
                        .FirstOrDefault()
                })
                .OrderByDescending(x => x.invoiceCount)
                .Take(5)
                .ToListAsync();

            return Json(customers);
        }


        [HttpGet]
        public async Task<IActionResult> GetInvoiceIncomeStats()
        {
            var thisWeek = DateTime.Now.AddDays(-7);
            var lastWeek = DateTime.Now.AddDays(-14);

            var currentIncome = await _context.Orders
                .Where(o => o.OrderDate >= thisWeek)
                .SumAsync(o => (decimal?)o.TotalAmount) ?? 0;

            var previousIncome = await _context.Orders
                .Where(o => o.OrderDate >= lastWeek && o.OrderDate < thisWeek)
                .SumAsync(o => (decimal?)o.TotalAmount) ?? 0;

            decimal growth = 0;

            if (previousIncome > 0)
            {
                growth = ((currentIncome - previousIncome) / previousIncome) * 100;
            }

            return Json(new
            {
                totalIncome = currentIncome,
                growth = Math.Round(growth, 1)
            });
        }


        [HttpGet]
        public async Task<IActionResult> GetTopSellingProducts()
        {
            var products = await _context.OrderItems
                .GroupBy(o => o.ProductName)
                .Select(g => new
                {
                    product = g.Key,
                    totalSold = g.Sum(x => x.Quantity)
                })
                .OrderByDescending(x => x.totalSold)
                .Take(3)
                .ToListAsync();

            return Json(products);
        }
        //======Reports===============
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Reports()
        {
            var orders = await _context.Orders.ToListAsync();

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

        
        public IActionResult Invoices()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetAllInvoices(string? status = null)
        {
            var result = new List<object>();

            // ── 1. Admin-created invoices (Invoices table) ──────────────
            var invoices = await _context.Invoices
                .OrderByDescending(i => i.CreatedAt)
                .ToListAsync();

            foreach (var inv in invoices)
            {
                string invoiceStatus = inv.Status ?? "Unpaid";

                if (!string.IsNullOrEmpty(status) && status != "All")
                    if (!invoiceStatus.Equals(status, StringComparison.OrdinalIgnoreCase))
                        continue;

                result.Add(new
                {
                    orderId = inv.Id,           // use Invoice.Id
                    invoiceSource = "invoice",        // flag for delete
                    customerName = inv.CustomerName ?? "—",
                    customerImage = (string?)null,
                    createdAt = inv.CreatedAt.ToString("dd MMM yyyy"),
                    totalAmount = inv.TotalAmount,
                    paidAmount = 0m,
                    status = invoiceStatus,
                    paymentMode = inv.PaymentMethod ?? "—",
                    dueDate = inv.DueDate?.ToString("dd MMM yyyy") ?? "—"
                });
            }

            // ── 2. Customer orders (Orders table) ───────────────────────
            var orders = await _context.Orders
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            // Collect invoice numbers already covered above to avoid duplicates
            var coveredInvNumbers = new HashSet<string>(
                invoices.Select(i => i.InvoiceNumber ?? "").Where(n => n != "")
            );

            foreach (var o in orders)
            {
                // Skip if this order was already imported as an Invoice record
                string legacyNum = "INV-" + o.OrderId;
                if (coveredInvNumbers.Contains(legacyNum))
                    continue;

                decimal paidAmount = await _context.Payments
                    .Where(p => p.OrderId == o.OrderId && p.PaymentStatus == "Paid")
                    .SumAsync(p => (decimal?)p.Amount) ?? 0;

                var dueDate = o.OrderDate.AddDays(7);
                bool overdue = dueDate < DateTime.Now && paidAmount < o.TotalAmount;

                string invoiceStatus;
                if (paidAmount >= o.TotalAmount) invoiceStatus = "Paid";
                else if (overdue) invoiceStatus = "Overdue";
                else if (paidAmount > 0) invoiceStatus = "Partially Paid";
                else invoiceStatus = "Unpaid";

                if (!string.IsNullOrEmpty(status) && status != "All")
                    if (!invoiceStatus.Equals(status, StringComparison.OrdinalIgnoreCase))
                        continue;

                string? customerImage = await _context.Users
                    .Where(u => u.Email == o.Email)
                    .Select(u => u.ProfileImage)
                    .FirstOrDefaultAsync();

                result.Add(new
                {
                    orderId = o.OrderId,
                    invoiceSource = "order",           // flag for delete
                    customerName = o.FirstName + " " + o.LastName,
                    customerImage,
                    createdAt = o.OrderDate.ToString("dd MMM yyyy"),
                    totalAmount = o.TotalAmount,
                    paidAmount,
                    status = invoiceStatus,
                    paymentMode = o.PaymentMethod ?? "—",
                    dueDate = dueDate.ToString("dd MMM yyyy")
                });
            }

            return Json(result);
        }

        public IActionResult InvoiceForm(int? id, string? customerName = null, string? customerEmail = null)
        {
            ViewBag.IsEdit = id.HasValue;
            ViewBag.InvoiceId = id ?? 0;
            ViewBag.CustomerName = customerName ?? "";      // ✅ ADD
            ViewBag.CustomerEmail = customerEmail ?? "";    // ✅ ADD

            return View();
        }

        // ================= DELETE INVOICE (deletes the Order) =================
        // AFTER — reads token from header, works with $.ajaxSetup
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteInvoice(int id, string? source)
        {
            if (source == "invoice")
            {
                // Admin-created invoice from Invoices table
                var invoice = await _context.Invoices
                    .Include(i => i.Items)
                    .FirstOrDefaultAsync(i => i.Id == id);

                if (invoice == null)
                    return Json(new { success = false, message = "Invoice not found." });

                _context.InvoiceItems.RemoveRange(invoice.Items);
                _context.Invoices.Remove(invoice);
            }
            else
            {
                // Customer order from Orders table
                var order = await _context.Orders
                    .Include(o => o.OrderItems)
                    .FirstOrDefaultAsync(o => o.OrderId == id);

                if (order == null)
                    return Json(new { success = false, message = "Invoice not found." });

                var payments = _context.Payments.Where(p => p.OrderId == id);
                _context.Payments.RemoveRange(payments);
                _context.OrderItems.RemoveRange(order.OrderItems);
                _context.Orders.Remove(order);
            }

            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }
        [HttpGet]
        public async Task<IActionResult> GetInvoiceForEdit(int id)
        {
            // ✅ First try the Invoices table
            var invoice = await _context.Invoices
                .Include(x => x.Items)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (invoice != null)
            {
                return Json(new
                {
                    id = invoice.Id,
                    invoiceNumber = invoice.InvoiceNumber,
                    referenceNumber = invoice.ReferenceNumber,
                    invoiceDate = invoice.InvoiceDate.ToString("yyyy-MM-dd"),
                    dueDate = invoice.DueDate?.ToString("yyyy-MM-dd"),
                    status = invoice.Status,
                    currency = invoice.Currency,
                    paymentMethod = invoice.PaymentMethod,

                    fromCompany = invoice.FromCompany,
                    fromAddress = invoice.FromAddress,
                    fromEmail = invoice.FromEmail,
                    fromPhone = invoice.FromPhone,

                    customerId = invoice.CustomerId,
                    customerName = invoice.CustomerName,
                    customerEmail = invoice.CustomerEmail,
                    customerPhone = invoice.CustomerPhone,
                    customerAddress = invoice.CustomerAddress,

                    notes = invoice.Notes,
                    terms = invoice.Terms,
                    extraDiscount = invoice.ExtraDiscount,
                    enableTax = invoice.EnableTax,

                    items = invoice.Items.Select(i => new
                    {
                        name = i.Name,
                        qty = i.Qty,
                        unit = i.Unit,
                        rate = i.Rate,
                        discount = i.Discount,
                        tax = i.Tax
                    })
                });
            }

            // ✅ Fallback: load from Orders (legacy invoices before Invoices table existed)
            var order = await _context.Orders
                .Include(x => x.OrderItems)
                .FirstOrDefaultAsync(x => x.OrderId == id);

            if (order == null)
                return Json(null);

            var settings = await _context.DefaultSettings.FirstOrDefaultAsync();

            return Json(new
            {
                id = 0,   // ✅ 0 = will create a new Invoice record on save
                invoiceNumber = "INV-" + order.OrderId,
                referenceNumber = "",
                invoiceDate = order.OrderDate.ToString("yyyy-MM-dd"),
                dueDate = order.OrderDate.AddDays(7).ToString("yyyy-MM-dd"),
                status = "Unpaid",
                currency = "PKR",
                paymentMethod = order.PaymentMethod,

                fromCompany = settings?.CompanyName ?? "",
                fromAddress = settings?.Address ?? "",
                fromEmail = settings?.DefaultEmail ?? "",
                fromPhone = settings?.CompanyPhone ?? "",

                customerId = order.OrderId.ToString(),
                customerName = order.FirstName + " " + order.LastName,
                customerEmail = order.Email,
                customerPhone = order.Phone,
                customerAddress = order.Address,

                notes = "",
                terms = "",
                extraDiscount = order.DiscountAmount,
                enableTax = true,

                items = order.OrderItems.Select(i => new
                {
                    name = i.ProductName,
                    qty = (decimal)i.Quantity,
                    unit = "Pcs",
                    rate = i.Price,
                    discount = 0m,
                    tax = 0m
                })
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveInvoice([FromBody] InvoiceFormViewModel vm)
        {
            if (vm == null)
                return Json(new { success = false, message = "Invalid data." });

            Invoice invoice;

            if (vm.Id > 0)
            {
                // ✅ Look up by InvoiceNumber too, since edit loads Order ID not Invoice ID
                invoice = await _context.Invoices
                    .Include(x => x.Items)
                    .FirstOrDefaultAsync(x => x.Id == vm.Id
                        || x.InvoiceNumber == vm.InvoiceNumber);

                if (invoice == null)
                    return Json(new { success = false, message = "Invoice not found." });

                _context.InvoiceItems.RemoveRange(invoice.Items);
            }
            else
            {
                // ✅ Prevent duplicates
                bool exists = await _context.Invoices
                    .AnyAsync(x => x.InvoiceNumber == vm.InvoiceNumber);
                if (exists)
                {
                    invoice = await _context.Invoices
                        .Include(x => x.Items)
                        .FirstAsync(x => x.InvoiceNumber == vm.InvoiceNumber);
                    _context.InvoiceItems.RemoveRange(invoice.Items);
                }
                else
                {
                    invoice = new Invoice();
                    _context.Invoices.Add(invoice);
                }
            }

            // ── Core fields ──────────────────────────────
            invoice.InvoiceNumber = vm.InvoiceNumber;
            invoice.ReferenceNumber = vm.ReferenceNumber;
            invoice.InvoiceDate = DateTime.Parse(vm.InvoiceDate ?? DateTime.Now.ToString("yyyy-MM-dd"));
            invoice.DueDate = string.IsNullOrEmpty(vm.DueDate) ? null : DateTime.Parse(vm.DueDate);
            invoice.Status = vm.Status ?? "Unpaid";
            invoice.Currency = vm.Currency ?? "USD";
            invoice.PaymentMethod = vm.PaymentMethod;
            invoice.Notes = vm.Notes;
            invoice.Terms = vm.Terms;
            invoice.ExtraDiscount = vm.ExtraDiscount;
            invoice.EnableTax = vm.EnableTax;
            invoice.UpdatedAt = DateTime.Now;

            // ── ✅ Company (Bill From) ────────────────────
            invoice.FromCompany = vm.FromCompany;
            invoice.FromAddress = vm.FromAddress;
            invoice.FromEmail = vm.FromEmail;
            invoice.FromPhone = vm.FromPhone;

            // ── Customer (Bill To) ───────────────────────
            invoice.CustomerId = vm.CustomerId;
            invoice.CustomerName = vm.CustomerName;
            invoice.CustomerEmail = vm.CustomerEmail;
            invoice.CustomerPhone = vm.CustomerPhone;
            invoice.CustomerAddress = vm.CustomerAddress;

            // ── Compute totals ───────────────────────────
            decimal subtotal = 0, totalDiscount = 0, totalTax = 0;
            foreach (var it in vm.Items ?? new())
            {
                decimal base_ = it.Qty * it.Rate;
                decimal disc = base_ * (it.Discount / 100m);
                decimal after = base_ - disc;
                decimal tax = vm.EnableTax ? after * (it.Tax / 100m) : 0;
                subtotal += base_;
                totalDiscount += disc;
                totalTax += tax;
            }
            decimal afterItems = subtotal - totalDiscount + totalTax;
            decimal extraDiscAmt = afterItems * (vm.ExtraDiscount / 100m);
            decimal total = afterItems - extraDiscAmt;

            invoice.Subtotal = subtotal;
            invoice.TotalAmount = total;

            // ── Line items ───────────────────────────────
            invoice.Items = (vm.Items ?? new()).Select(x => new InvoiceLineItem
            {
                Name = x.Name,
                Qty = x.Qty,
                Unit = x.Unit,
                Rate = x.Rate,
                Discount = x.Discount,
                Tax = x.Tax
            }).ToList();

            await _context.SaveChangesAsync();

            return Json(new
            {
                success = true,
                message = vm.Id > 0 ? "Invoice updated successfully." : "Invoice created successfully.",
                invoiceId = invoice.Id
            });
        }


        // 👇 PUT METHOD HERE (PRIVATE HELPER)
        private async Task<int> CreateInvoiceFromOrder(Order order)
        {
            var invoice = new Invoice
            {
                InvoiceNumber = "INV-" + order.OrderId,
                ReferenceNumber = "",
                InvoiceDate = DateTime.Now,
                DueDate = DateTime.Now.AddDays(7),
                Status = "Unpaid",
                Currency = "USD",
                PaymentMethod = order.PaymentMethod,

                CustomerName = order.FirstName + " " + order.LastName,
                CustomerEmail = order.Email,
                CustomerPhone = order.Phone,
                CustomerAddress = order.Address + ", " + order.City + ", " + order.Country,

                Subtotal = order.Subtotal,
                ExtraDiscount = order.DiscountAmount,
                EnableTax = true,

                Items = order.OrderItems.Select(i => new InvoiceLineItem
                {
                    Name = i.ProductName,
                    Qty = i.Quantity,
                    Unit = "Pcs",
                    Rate = i.Price,
                    Discount = 0,
                    Tax = 0
                }).ToList()
            };

            _context.Invoices.Add(invoice);
            await _context.SaveChangesAsync();

            return invoice.Id;
        }


        [HttpGet]
        public async Task<IActionResult> SearchProducts(string q)
        {
            var products = await _context.Products
                .Where(p => p.IsActive && (string.IsNullOrEmpty(q) || p.Name.Contains(q)))
                .OrderBy(p => p.Name)
                .Take(10)
                .Select(p => new
                {
                    id = p.Id,
                    name = p.Name,
                    price = p.Price,
                    stock = p.StockQuantity,
                    unit = "Pcs",
                    description = p.Description ?? ""
                })
                .ToListAsync();

            return Json(products);
        }

        [HttpGet]
        public async Task<IActionResult> DownloadInvoicePdf(int id)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.OrderId == id);

            if (order == null) return NotFound();

            decimal paidAmount = await _context.Payments
                .Where(p => p.OrderId == id && p.PaymentStatus == "Paid")
                .SumAsync(p => (decimal?)p.Amount) ?? 0;

            decimal balanceDue = order.TotalAmount - paidAmount;

            var pdfBytes = QuestPDF.Fluent.Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(QuestPDF.Helpers.PageSizes.A4);
                    page.Margin(40);
                    page.DefaultTextStyle(x => x.FontSize(11).FontFamily("Arial"));

                    page.Content().Column(col =>
                    {
                        // ── Header ──────────────────────────────────
                        col.Item().Row(row =>
                        {
                            row.RelativeItem().Column(c =>
                            {
                                c.Item().Text($"Invoice #INV{order.OrderId:D5}")
                                    .FontSize(24).Bold().FontColor("#4A00E0");
                                c.Item().Text($"Date: {order.OrderDate:dd MMM yyyy}").FontSize(10);
                                c.Item().Text($"Due:  {order.OrderDate.AddDays(7):dd MMM yyyy}").FontSize(10);
                            });

                            row.RelativeItem().AlignRight().Column(c =>
                            {
                                // Status badge
                                string statusText = paidAmount >= order.TotalAmount ? "PAID"
                                    : paidAmount > 0 ? "PARTIALLY PAID"
                                    : "UNPAID";
                                string statusColor = paidAmount >= order.TotalAmount ? "#16a34a"
                                    : paidAmount > 0 ? "#2563eb"
                                    : "#dc2626";

                                c.Item().Background(statusColor).Padding(6)
                                    .Text(statusText).FontColor("#FFFFFF").Bold().FontSize(12);
                            });
                        });

                        col.Item().PaddingVertical(10).LineHorizontal(1).LineColor("#e5e7eb");

                        // ── Bill To ──────────────────────────────────
                        col.Item().PaddingBottom(10).Column(c =>
                        {
                            c.Item().Text("Bill To").Bold().FontSize(12);
                            c.Item().Text($"{order.FirstName} {order.LastName}");
                            c.Item().Text(order.Email ?? "");
                            c.Item().Text(order.Phone ?? "");
                            c.Item().Text(order.Address ?? "");
                        });

                        col.Item().PaddingBottom(10).LineHorizontal(1).LineColor("#e5e7eb");

                        // ── Items Table ──────────────────────────────
                        col.Item().Table(table =>
                        {
                            // Columns
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(4); // Product
                                columns.RelativeColumn(1); // Qty
                                columns.RelativeColumn(2); // Unit Price
                                columns.RelativeColumn(2); // Total
                            });

                            // Header row
                            static IContainer HeaderCell(IContainer c) =>
                                c.Background("#f3f4f6").Padding(6).BorderBottom(1).BorderColor("#d1d5db");

                            table.Header(header =>
                            {
                                header.Cell().Element(HeaderCell).Text("Product").Bold();
                                header.Cell().Element(HeaderCell).AlignCenter().Text("Qty").Bold();
                                header.Cell().Element(HeaderCell).AlignRight().Text("Unit Price").Bold();
                                header.Cell().Element(HeaderCell).AlignRight().Text("Total").Bold();
                            });

                            // Data rows
                            bool alt = false;
                            foreach (var item in order.OrderItems)
                            {
                                string rowBg = alt ? "#f9fafb" : "#ffffff";
                                alt = !alt;

                                IContainer Cell(IContainer c) =>
                                    c.Background(rowBg).Padding(6).BorderBottom(1).BorderColor("#e5e7eb");

                                table.Cell().Element(Cell).Text(item.ProductName);
                                table.Cell().Element(Cell).AlignCenter().Text(item.Quantity.ToString());
                                table.Cell().Element(Cell).AlignRight().Text($"${item.Price:F2}");
                                table.Cell().Element(Cell).AlignRight().Text($"${item.Quantity * item.Price:F2}");
                            }
                        });

                        col.Item().PaddingTop(16).AlignRight().Column(summary =>
                        {
                            summary.Item().Row(r =>
                            {
                                r.RelativeItem();
                                r.ConstantItem(200).Column(c =>
                                {
                                    // Subtotal row
                                    c.Item().BorderBottom(1).BorderColor("#e5e7eb").PaddingVertical(4).Row(r2 =>
                                    {
                                        r2.RelativeItem().Text("Subtotal");
                                        r2.ConstantItem(90).AlignRight().Text($"${order.TotalAmount:F2}");
                                    });
                                    // Paid row
                                    c.Item().BorderBottom(1).BorderColor("#e5e7eb").PaddingVertical(4).Row(r2 =>
                                    {
                                        r2.RelativeItem().Text("Paid").FontColor("#16a34a");
                                        r2.ConstantItem(90).AlignRight().Text($"${paidAmount:F2}").FontColor("#16a34a");
                                    });
                                    // Balance Due row
                                    c.Item().Background("#fef2f2").Padding(6).Row(r2 =>
                                    {
                                        r2.RelativeItem().Text("Balance Due").Bold().FontSize(13);
                                        r2.ConstantItem(90).AlignRight().Text($"${balanceDue:F2}").Bold().FontSize(13).FontColor("#dc2626");
                                    });
                                });
                            });
                        });

                        // ── Footer note ──────────────────────────────
                        col.Item().PaddingTop(30).Text("Thank you for your business!")
                            .FontSize(10).FontColor("#6b7280").Italic();
                    });
                });
            }).GeneratePdf();

            return File(pdfBytes, "application/pdf", $"Invoice-INV{order.OrderId:D5}.pdf");
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ExportInvoices(string format = "pdf")
        {
            var orders = await _context.Orders
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            var rows = new List<(string InvNum, string Customer, string Date, string DueDate, decimal Amount, string Status, string PayMode)>();

            foreach (var o in orders)
            {
                decimal paidAmount = await _context.Payments
                    .Where(p => p.OrderId == o.OrderId && p.PaymentStatus == "Paid")
                    .SumAsync(p => (decimal?)p.Amount) ?? 0;

                var dueDate = o.OrderDate.AddDays(7);
                string status;
                if (paidAmount >= o.TotalAmount) status = "Paid";
                else if (dueDate < DateTime.Now && paidAmount < o.TotalAmount) status = "Overdue";
                else if (paidAmount > 0) status = "Partially Paid";
                else status = "Unpaid";

                rows.Add((
                    $"#INV{o.OrderId:D5}",
                    o.FirstName + " " + o.LastName,
                    o.OrderDate.ToString("dd MMM yyyy"),
                    dueDate.ToString("dd MMM yyyy"),
                    o.TotalAmount,
                    status,
                    o.PaymentMethod ?? "—"
                ));
            }

            if (format == "excel")
            {
                using var wb = new XLWorkbook();
                var ws = wb.Worksheets.Add("Invoices");

                // Header row
                var headers = new[] { "Invoice #", "Customer", "Created On", "Due Date", "Amount", "Status", "Payment Mode" };
                for (int c = 0; c < headers.Length; c++)
                {
                    var cell = ws.Cell(1, c + 1);
                    cell.Value = headers[c];
                    cell.Style.Font.Bold = true;
                    cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#4A00E0");
                    cell.Style.Font.FontColor = XLColor.White;
                    cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                }

                // Data rows
                for (int r = 0; r < rows.Count; r++)
                {
                    var row = rows[r];
                    ws.Cell(r + 2, 1).Value = row.InvNum;
                    ws.Cell(r + 2, 2).Value = row.Customer;
                    ws.Cell(r + 2, 3).Value = row.Date;
                    ws.Cell(r + 2, 4).Value = row.DueDate;
                    ws.Cell(r + 2, 5).Value = (double)row.Amount;
                    ws.Cell(r + 2, 5).Style.NumberFormat.Format = "#,##0.00";
                    ws.Cell(r + 2, 6).Value = row.Status;
                    ws.Cell(r + 2, 7).Value = row.PayMode;

                    // Zebra striping
                    if (r % 2 == 1)
                        ws.Row(r + 2).Style.Fill.BackgroundColor = XLColor.FromHtml("#f3f4f6");
                }

                ws.Columns().AdjustToContents();
                ws.Range(1, 1, 1, 7).SetAutoFilter();

                using var ms = new MemoryStream();
                wb.SaveAs(ms);
                ms.Position = 0;
                return File(ms.ToArray(),
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    $"Invoices_{DateTime.Now:yyyyMMdd}.xlsx");
            }
            else // PDF
            {
                var pdfBytes = QuestPDF.Fluent.Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Size(QuestPDF.Helpers.PageSizes.A4.Landscape());
                        page.Margin(30);
                        page.DefaultTextStyle(x => x.FontSize(9).FontFamily("Arial"));

                        page.Header().Column(col =>
                        {
                            col.Item().Row(row =>
                            {
                                row.RelativeItem().Column(c =>
                                {
                                    c.Item().Text("Invoice Report")
                                        .FontSize(20).Bold().FontColor("#4A00E0");
                                    c.Item().Text($"Generated: {DateTime.Now:dd MMM yyyy HH:mm}")
                                        .FontSize(9).FontColor("#6b7280");
                                });
                            });
                            col.Item().PaddingTop(8).LineHorizontal(1).LineColor("#e5e7eb");
                        });

                        page.Content().PaddingTop(12).Table(table =>
                        {
                            table.ColumnsDefinition(cols =>
                            {
                                cols.RelativeColumn(1.2f);
                                cols.RelativeColumn(2f);
                                cols.RelativeColumn(1.3f);
                                cols.RelativeColumn(1.3f);
                                cols.RelativeColumn(1.2f);
                                cols.RelativeColumn(1.2f);
                                cols.RelativeColumn(1.3f);
                            });

                            // Header
                            var headerTitles = new[] { "Invoice #", "Customer", "Created On", "Due Date", "Amount", "Status", "Payment Mode" };
                            table.Header(header =>
                            {
                                foreach (var title in headerTitles)
                                {
                                    header.Cell()
                                        .Background("#4A00E0").Padding(7)
                                        .Text(title).Bold().FontColor("#ffffff").FontSize(9);
                                }
                            });

                            bool alt = false;
                            foreach (var row in rows)
                            {
                                string bg = alt ? "#f9fafb" : "#ffffff";
                                alt = !alt;

                                IContainer Cell(IContainer c) => c.Background(bg).Padding(6).BorderBottom(1).BorderColor("#e5e7eb");

                                // Status color
                                string statusColor = row.Status switch
                                {
                                    "Paid" => "#16a34a",
                                    "Overdue" => "#dc2626",
                                    "Partially Paid" => "#2563eb",
                                    _ => "#d97706"
                                };

                                table.Cell().Element(Cell).Text(row.InvNum).FontColor("#4A00E0");
                                table.Cell().Element(Cell).Text(row.Customer);
                                table.Cell().Element(Cell).Text(row.Date);
                                table.Cell().Element(Cell).Text(row.DueDate);
                                table.Cell().Element(Cell).Text($"${row.Amount:N2}").Bold();
                                table.Cell().Element(Cell).Text(row.Status).FontColor(statusColor).Bold();
                                table.Cell().Element(Cell).Text(row.PayMode);
                            }
                        });

                        page.Footer().AlignCenter()
                            .Text(x =>
                            {
                                x.Span("Page ").FontSize(8).FontColor("#9ca3af");
                                x.CurrentPageNumber().FontSize(8).FontColor("#9ca3af");
                                x.Span(" of ").FontSize(8).FontColor("#9ca3af");
                                x.TotalPages().FontSize(8).FontColor("#9ca3af");
                            });
                    });
                }).GeneratePdf();

                return File(pdfBytes, "application/pdf", $"Invoices_{DateTime.Now:yyyyMMdd}.pdf");
            }
        }
        public IActionResult InvoiceDetails(int id, string? source = null)
        {
            ViewBag.InvoiceId = id;
            ViewBag.InvoiceSource = source ?? "invoice";
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetDraftInvoiceCount()
        {
            int count = await _context.Invoices
                .CountAsync(i => i.Status == "Draft");

            return Json(new { count });
        }

        [HttpGet]
        public async Task<IActionResult> GetInvoiceDetails(int id, string? source = null)
        {
            var settings = await _context.DefaultSettings.FirstOrDefaultAsync();
            string companyLogo = settings?.CompanyLogo ?? "";

            Invoice? invoice = await _context.Invoices
                .Include(x => x.Items)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (invoice != null)
            {
                return Json(new
                {
                    id = invoice.Id,
                    invoiceNumber = invoice.InvoiceNumber,
                    referenceNumber = invoice.ReferenceNumber,
                    invoiceDate = invoice.InvoiceDate.ToString("dd MMM yyyy"),
                    dueDate = invoice.DueDate?.ToString("dd MMM yyyy"),
                    status = invoice.Status,
                    currency = invoice.Currency,
                    paymentMethod = invoice.PaymentMethod,
                    fromCompany = invoice.FromCompany,
                    fromAddress = invoice.FromAddress,
                    fromEmail = invoice.FromEmail,
                    fromPhone = invoice.FromPhone,
                    customerName = invoice.CustomerName,
                    customerEmail = invoice.CustomerEmail,
                    customerPhone = invoice.CustomerPhone,
                    customerAddress = invoice.CustomerAddress,
                    notes = invoice.Notes,
                    terms = invoice.Terms,
                    extraDiscount = invoice.ExtraDiscount,
                    enableTax = invoice.EnableTax,
                    subtotal = invoice.Subtotal,
                    totalAmount = invoice.TotalAmount,
                    companyLogo,                          // ← added
                    items = invoice.Items.Select(i => new {
                        name = i.Name,
                        qty = i.Qty,
                        unit = i.Unit,
                        rate = i.Rate,
                        discount = i.Discount,
                        tax = i.Tax
                    })
                });
            }

            // Fallback: load from Orders
            var order = await _context.Orders
                .Include(x => x.OrderItems)
                .FirstOrDefaultAsync(x => x.OrderId == id);

            if (order == null) return Json(null);

            decimal paidAmount = await _context.Payments
                .Where(p => p.OrderId == id && p.PaymentStatus == "Paid")
                .SumAsync(p => (decimal?)p.Amount) ?? 0;

            string orderStatus;
            if (paidAmount >= order.TotalAmount) orderStatus = "Paid";
            else if (order.OrderDate.AddDays(7) < DateTime.Now && paidAmount < order.TotalAmount) orderStatus = "Overdue";
            else if (paidAmount > 0) orderStatus = "Partially Paid";
            else orderStatus = "Unpaid";

            return Json(new
            {
                id = 0,
                invoiceNumber = "INV-" + order.OrderId.ToString("D5"),
                referenceNumber = "",
                invoiceDate = order.OrderDate.ToString("dd MMM yyyy"),
                dueDate = order.OrderDate.AddDays(7).ToString("dd MMM yyyy"),
                status = orderStatus,                     // ← was hardcoded "paid", now computed
                currency = settings?.Currency ?? "PKR",
                paymentMethod = order.PaymentMethod,
                fromCompany = settings?.CompanyName ?? "",
                fromAddress = settings?.Address ?? "",
                fromEmail = settings?.DefaultEmail ?? "",
                fromPhone = settings?.CompanyPhone ?? "",
                customerName = order.FirstName + " " + order.LastName,
                customerEmail = order.Email,
                customerPhone = order.Phone,
                customerAddress = order.Address + ", " + order.City + ", " + order.Country,
                notes = "",
                terms = "",
                extraDiscount = order.DiscountAmount,
                enableTax = true,
                subtotal = order.Subtotal,
                totalAmount = order.TotalAmount,
                companyLogo,                              // ← added
                items = order.OrderItems.Select(i => new {
                    name = i.ProductName,
                    qty = (decimal)i.Quantity,
                    unit = "Pcs",
                    rate = i.Price,
                    discount = 0m,
                    tax = 0m
                })
            });
        }
    }
}
