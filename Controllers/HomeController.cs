using EcomSaaS.Data;
using EcomSaaS.Helpers;
using EcomSaaS.Hubs;
using EcomSaaS.Models;
using EcomSaaS.Models.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace EcomSaaS.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly AppDbContext _context;
        private readonly IHubContext<NotificationHub> _hub; // ✅ SignalR Hub

        public HomeController(ILogger<HomeController> logger, AppDbContext context, IHubContext<NotificationHub> hub)
        {
            _logger = logger;
            _context = context;
            _hub = hub; // assign hub
        }
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }


        [HttpGet]
        public async Task<IActionResult> GetCategories()
        {
            var categories = await _context.Categories
                .Where(c => c.IsActive)
                .Select(c => new
                {
                    c.Id,
                    c.Name,
                    c.ImageUrl
                })
                .ToListAsync();

            return Json(categories); // Return categories as JSON
        }
        [HttpGet]
        public async Task<IActionResult> ShopByCategory()
        {
            // Suppose you used EF Core
            var categories = await _context.Categories.ToListAsync();

            return View(categories);
        }


        [HttpGet]
        public async Task<IActionResult> GetProducts(int skip = 0, int take = 8)
        {
            var products = await _context.Products
                .Where(p => p.IsActive)
                .OrderBy(p => p.Id)
                .Skip(skip)
                .Take(take)
                .Select(p => new
                {
                    p.Id,
                    p.Name,
                    p.Price,
                    p.ImageUrl
                })
                .ToListAsync();

            return Json(products);
        }


        [HttpGet]
        public async Task<IActionResult> GetShopGram()
        {
            var shopGramProducts = await _context.Products
                .Where(p => p.IsActive)
                .OrderByDescending(p => p.CreatedAt)
                .Take(8)
                .Select(p => new
                {
                    p.Id,
                    p.Name,
                    p.ImageUrl,
                    p.Price
                })
                .ToListAsync();

            return Json(shopGramProducts);
        }

        [HttpGet]
        public async Task<IActionResult> GetOffers()
        {
            var offers = await _context.Offers
                .Where(o => o.IsActive && (o.EndDate == null || o.EndDate > DateTime.Now))
                .OrderByDescending(o => o.StartDate)
                .Select(o => new
                {
                    o.Id,
                    o.Title
                })
                .ToListAsync();

            return Json(offers);
        }



        // Action to return brands 
        [HttpGet]
        public async Task<IActionResult> GetBrands()
        {
            var brands = await _context.Brands
                .Where(b => b.IsActive) // Ensure the brand is active
                .Select(b => new
                {
                    b.Id,
                    b.Name,
                    b.Description,
                    b.IsActive,
                    b.ImageUrl
                })
                .ToListAsync();

            return Json(brands); // Return brands as JSON
        }


        // Men's clothing page
        public async Task<IActionResult> MenClothing(string sortOrder, int page = 1, int pageSize = 8)
        {
            var query = _context.Products
                .Include(p => p.Category)
                .Where(p => p.Category.Name == "Men Clothing" && p.IsActive);

            // Sorting logic
            query = sortOrder switch
            {
                "price_asc" => query.OrderBy(p => p.Price),
                "price_desc" => query.OrderByDescending(p => p.Price),
                "name_asc" => query.OrderBy(p => p.Name),
                "name_desc" => query.OrderByDescending(p => p.Name),
                _ => query.OrderBy(p => p.Id)
            };

            var totalItems = await query.CountAsync();
            var products = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                // Return JSON for AJAX
                return Json(new
                {
                    products = products.Select(p => new
                    {
                        p.Id,
                        p.Name,
                        p.Price,
                        p.ImageUrl
                    }),
                    pagination = new
                    {
                        currentPage = page,
                        totalPages = (int)Math.Ceiling(totalItems / (double)pageSize)
                    }
                });
            }

            // ✅ Return full page view for normal (non-AJAX) requests
            return View(products);
        }

        // Women's clothing page
        public async Task<IActionResult> WomenClothing(string sortOrder, int page = 1, int pageSize = 8)
        {
            var query = _context.Products
                .Include(p => p.Category)
                .Where(p => p.Category.Name == "Women Clothing" && p.IsActive);

            // Sorting logic
            query = sortOrder switch
            {
                "price_asc" => query.OrderBy(p => p.Price),
                "price_desc" => query.OrderByDescending(p => p.Price),
                "name_asc" => query.OrderBy(p => p.Name),
                "name_desc" => query.OrderByDescending(p => p.Name),
                _ => query.OrderBy(p => p.Id)
            };

            var totalItems = await query.CountAsync();
            var products = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                // Return JSON for AJAX
                return Json(new
                {
                    products = products.Select(p => new
                    {
                        p.Id,
                        p.Name,
                        p.Price,
                        p.ImageUrl
                    }),
                    pagination = new
                    {
                        currentPage = page,
                        totalPages = (int)Math.Ceiling(totalItems / (double)pageSize)
                    }
                });
            }

            // ✅ Return full page view for normal (non-AJAX) requests
            return View(products);
        }



        // 👜 Accessories page (full + AJAX pagination + sorting)
        [HttpGet]
        public async Task<IActionResult> Accessories(string sortOrder, int page = 1, int pageSize = 8)
        {
            var query = _context.Products
                .Include(p => p.Category)
                .Where(p => p.Category != null && p.Category.Name == "Accessories" && p.IsActive);

            // 🔢 Sorting logic
            query = sortOrder switch
            {
                "price_asc" => query.OrderBy(p => p.Price),
                "price_desc" => query.OrderByDescending(p => p.Price),
                "name_asc" => query.OrderBy(p => p.Name),
                "name_desc" => query.OrderByDescending(p => p.Name),
                _ => query.OrderBy(p => p.Id)
            };

            var totalItems = await query.CountAsync();
            var products = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

            // ⚙️ AJAX request returns JSON
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return Json(new
                {
                    products = products.Select(p => new
                    {
                        p.Id,
                        p.Name,
                        p.Price,
                        p.ImageUrl
                    }),
                    pagination = new
                    {
                        currentPage = page,
                        totalPages = (int)Math.Ceiling(totalItems / (double)pageSize)
                    }
                });
            }

            // 🌐 Normal request returns full view
            return View(products);
        }

        [HttpGet]
        public async Task<IActionResult> ProductDetail(int id)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .FirstOrDefaultAsync(p => p.Id == id && p.IsActive);

            if (product == null)
                return NotFound();

            // Return view with product model (only used to pass ID & breadcrumb)
            return View(product);
        }

        [HttpGet]
        public async Task<IActionResult> GetProductById(int id)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .FirstOrDefaultAsync(p => p.Id == id && p.IsActive);

            if (product == null)
                return NotFound();

            return Json(new
            {
                id = product.Id,
                name = product.Name,
                description = product.Description,
                price = product.Price,
                imageUrl = product.ImageUrl,
                categoryName = product.Category != null ? product.Category.Name : null,
                brandName = product.Brand != null ? product.Brand.Name : null,
                stockQuantity = product.StockQuantity
            });
        }
        // 🧩 Display Wishlist page
        public async Task<IActionResult> Wishlist()
        {
            int? customerId = HttpContext.Session.GetInt32("CustomerId");
            List<Product> wishlistItems = new();

            if (customerId != null)
            {
                // Logged-in user's wishlist (DB)
                wishlistItems = await _context.Wishlists
                    .Include(w => w.Product)
                    .Where(w => w.CustomerId == customerId)
                    .Select(w => w.Product)
                    .ToListAsync();
            }
            else
            {
                // Guest user's wishlist (Session)
                var guestWishlist = HttpContext.Session.GetObjectFromJson<List<int>>("GuestWishlist") ?? new List<int>();

                if (guestWishlist.Any())
                {
                    wishlistItems = await _context.Products
                        .Where(p => guestWishlist.Contains(p.Id) && p.IsActive)
                        .ToListAsync();
                }
            }

            ViewBag.IsGuest = customerId == null;
            return View(wishlistItems);
        }

        // ❤️ Add to Wishlist
        [HttpPost]
        public async Task<IActionResult> AddToWishlist(int productId)
        {
            int? customerId = HttpContext.Session.GetInt32("CustomerId");

            // Logged-in user: store in database
            if (customerId != null)
            {
                var existing = await _context.Wishlists
                    .FirstOrDefaultAsync(w => w.ProductId == productId && w.CustomerId == customerId);

                if (existing != null)
                    return Json(new { success = false, message = "Already in wishlist" });

                _context.Wishlists.Add(new Wishlist
                {
                    CustomerId = customerId.Value,
                    ProductId = productId,
                    CreatedAt = DateTime.UtcNow
                });

                await _context.SaveChangesAsync();

                var count = await _context.Wishlists.CountAsync(w => w.CustomerId == customerId);
                return Json(new { success = true, message = "Added to wishlist", count });
            }

            // Guest user: store in session
            var wishlist = HttpContext.Session.GetObjectFromJson<List<int>>("GuestWishlist") ?? new List<int>();

            if (wishlist.Contains(productId))
                return Json(new { success = false, message = "Already in wishlist" });

            wishlist.Add(productId);
            HttpContext.Session.SetObjectAsJson("GuestWishlist", wishlist);

            return Json(new { success = true, message = "Added to wishlist", count = wishlist.Count });
        }

        // ❌ Remove from Wishlist
        [HttpPost]
        public async Task<IActionResult> RemoveFromWishlist(int productId)
        {
            int? customerId = HttpContext.Session.GetInt32("CustomerId");

            if (customerId != null)
            {
                var item = await _context.Wishlists
                    .FirstOrDefaultAsync(w => w.ProductId == productId && w.CustomerId == customerId);

                if (item != null)
                {
                    _context.Wishlists.Remove(item);
                    await _context.SaveChangesAsync();
                }

                var count = await _context.Wishlists.CountAsync(w => w.CustomerId == customerId);
                return Json(new { success = true, count });
            }
            else
            {
                var wishlist = HttpContext.Session.GetObjectFromJson<List<int>>("GuestWishlist") ?? new List<int>();
                wishlist.Remove(productId);
                HttpContext.Session.SetObjectAsJson("GuestWishlist", wishlist);

                return Json(new { success = true, count = wishlist.Count });
            }
        }

        // 🔢 Wishlist count (for navbar badge)
        [HttpGet]
        public IActionResult GetWishlistCount()
        {
            int? customerId = HttpContext.Session.GetInt32("CustomerId");

            if (customerId != null)
            {
                var count = _context.Wishlists.Count(w => w.CustomerId == customerId);
                return Json(new { count });
            }
            else
            {
                var wishlist = HttpContext.Session.GetObjectFromJson<List<int>>("GuestWishlist") ?? new List<int>();
                return Json(new { count = wishlist.Count });
            }
        }



        // ✅ Add to Cart
        [HttpPost]
        public IActionResult AddToCart(int productId)
        {
            // List of product IDs
            List<int> cart = HttpContext.Session.GetObjectFromJson<List<int>>("Cart") ?? new List<int>();

            // Dictionary: productId => quantity
            Dictionary<int, int> cartWithQuantity = HttpContext.Session.GetObjectFromJson<Dictionary<int, int>>("CartWithQuantity")
                                                                      ?? new Dictionary<int, int>();

            if (!cart.Contains(productId))
            {
                cart.Add(productId);
                cartWithQuantity[productId] = 1; // default quantity 1
            }
            else
            {
                // Optional: increment quantity if already in cart
                cartWithQuantity[productId]++;
            }

            HttpContext.Session.SetObjectAsJson("Cart", cart);
            HttpContext.Session.SetObjectAsJson("CartWithQuantity", cartWithQuantity);

            return Json(new { success = true, message = "Added to cart", count = cart.Count });
        }

        // ✅ Get Cart Count (for navbar badge)
        [HttpGet]
        public IActionResult GetCartCount()
        {
            List<int> cart = HttpContext.Session.GetObjectFromJson<List<int>>("Cart") ?? new List<int>();
            return Json(new { count = cart.Count });
        }



        // ✅ View Cart
        public IActionResult ViewCart()
        {
            // Get cart from session
            List<int> cart = HttpContext.Session.GetObjectFromJson<List<int>>("Cart") ?? new List<int>();

            // Fetch products from DB based on IDs
            var products = _context.Products
                            .Where(p => cart.Contains(p.Id))
                            .ToList();

            return View(products);
        }

        // ✅ Remove from Cart
        [HttpPost]
        public IActionResult RemoveFromCart(int productId)
        {
            List<int> cart = HttpContext.Session.GetObjectFromJson<List<int>>("Cart") ?? new List<int>();

            if (cart.Contains(productId))
            {
                cart.Remove(productId);
                HttpContext.Session.SetObjectAsJson("Cart", cart);
                return Json(new { success = true, message = "Product removed from cart" });
            }

            return Json(new { success = false, message = "Product not found in cart" });
        }

        // ✅ Optional: Update Quantity (if you want quantity to persist in session)
        [HttpPost]
        public IActionResult UpdateQuantity(int productId, int quantity)
        {
            // Assume you store cart as a dictionary: productId -> quantity
            Dictionary<int, int> cart = HttpContext.Session.GetObjectFromJson<Dictionary<int, int>>("CartWithQuantity")
                                         ?? new Dictionary<int, int>();

            if (cart.ContainsKey(productId))
            {
                cart[productId] = quantity;
            }
            else
            {
                cart.Add(productId, quantity);
            }

            HttpContext.Session.SetObjectAsJson("CartWithQuantity", cart);

            return Json(new { success = true });
        }


        [HttpGet]
        public IActionResult GetCartItems()
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<int>>("Cart") ?? new List<int>();

            var products = _context.Products
                .Where(p => cart.Contains(p.Id))
                .Select(p => new
                {
                    p.Id,
                    p.Name,
                    p.Price,
                    p.ImageUrl
                })
                .ToList();

            return Json(products);
        }

        [HttpGet]
        public async Task<IActionResult> GetRecommendedProducts(int take = 4)
        {
            // Example: get random active products
            var recommendedProducts = await _context.Products
                .Where(p => p.IsActive)
                .OrderBy(r => Guid.NewGuid()) // random order
                .Take(take)
                .Select(p => new
                {
                    p.Id,
                    p.Name,
                    p.Price,
                    p.ImageUrl
                })
                .ToListAsync();

            return Json(recommendedProducts);
        }


        [HttpGet]
        public IActionResult GetCartItemsForCheckout()
        {
            var cartWithQuantity = HttpContext.Session.GetObjectFromJson<Dictionary<int, int>>("CartWithQuantity")
                                   ?? new Dictionary<int, int>();

            var productIds = cartWithQuantity.Keys.ToList();

            // Fetch products first
            var productsFromDb = _context.Products
                .Where(p => productIds.Contains(p.Id))
                .ToList(); // materialize here

            // Map to include quantity from session
            var products = productsFromDb.Select(p => new
            {
                p.Id,
                p.Name,
                p.Price,
                p.ImageUrl,
                Quantity = cartWithQuantity[p.Id] // now safe
            }).ToList();

            return Json(products);
        }


        // -------------------------
        // GET: /Home/Checkout
        // -------------------------
        [HttpGet]
        public IActionResult Checkout()
        {
            // Get cart with quantities from session
            var cartWithQuantity = HttpContext.Session.GetObjectFromJson<Dictionary<int, int>>("CartWithQuantity")
                                   ?? new Dictionary<int, int>();

            var productIds = cartWithQuantity.Keys.ToList();

            var products = _context.Products
                .Where(p => productIds.Contains(p.Id))
                .ToList();

            var cartItems = products.Select(p => new CartItem
            {
                ProductId = p.Id,
                ProductName = p.Name,
                Quantity = cartWithQuantity[p.Id],
                Price = p.Price
            }).ToList();

            var subtotal = cartItems.Sum(ci => ci.Quantity * ci.Price);

            var model = new CheckoutViewModel
            {
                CartItems = cartItems,
                Subtotal = subtotal,
                TotalAmount = subtotal, // apply discount later if needed
                DiscountAmount = 0
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Checkout(CheckoutViewModel model)
        {
            ModelState.Remove("CartItems");
            ModelState.Remove("DiscountCode");
            ModelState.Remove("DiscountAmount");

            // =============================
            // CHECK MODELSTATE
            // =============================
            if (!ModelState.IsValid)
            {
                var cartWithQuantity = HttpContext.Session.GetObjectFromJson<Dictionary<int, int>>("CartWithQuantity")
                                         ?? new Dictionary<int, int>();

                var productIds = cartWithQuantity.Keys.ToList();

                var products = _context.Products
                    .Where(p => productIds.Contains(p.Id))
                    .ToList();

                model.CartItems = products.Select(p => new CartItem
                {
                    ProductId = p.Id,
                    ProductName = p.Name,
                    Quantity = cartWithQuantity[p.Id],
                    Price = p.Price
                }).ToList();

                model.Subtotal = model.CartItems.Sum(x => x.Price * x.Quantity);
                model.TotalAmount = model.Subtotal - model.DiscountAmount;

                return View(model);
            }

            // =============================
            // VALID CART FROM SESSION
            // =============================
            var sessionCart = HttpContext.Session.GetObjectFromJson<Dictionary<int, int>>("CartWithQuantity")
                               ?? new Dictionary<int, int>();

            if (sessionCart.Count == 0)
                return RedirectToAction("ViewCart");

            var productIds2 = sessionCart.Keys.ToList();

            var products2 = _context.Products
                .Where(p => productIds2.Contains(p.Id))
                .ToList();

            // Rebuild items
            var cartItems = products2.Select(p => new CartItem
            {
                ProductId = p.Id,
                ProductName = p.Name,
                Quantity = sessionCart[p.Id],
                Price = p.Price
            }).ToList();

            var subtotal2 = cartItems.Sum(x => x.Price * x.Quantity);
            decimal discountApplied = model.DiscountAmount;
            decimal finalTotal = subtotal2 - discountApplied;

            // =============================
            // CREATE ORDER
            // =============================
            Order order = new Order
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                Email = model.Email,
                Phone = model.Phone,
                Address = model.Address,
                City = model.City,
                Country = model.Country,
                Note = model.Note,
                PaymentMethod = model.PaymentMethod,

                OrderDate = DateTime.Now,
                Subtotal = subtotal2,
                DiscountAmount = discountApplied,
                TotalAmount = finalTotal
                // Add a PaymentStatus property to your Order model if you have one
                // PaymentStatus = (model.PaymentMethod == "Stripe") ? "Pending" : "COD"
            };

            _context.Orders.Add(order);
            _context.SaveChanges();

            // =============================
            // ✅ NEW: CREATE PAYMENT RECORD FOR NON-STRIPE METHODS
            // =============================
            if (model.PaymentMethod != "Stripe")
            {
                var payment = new Payment
                {
                    OrderId = order.OrderId,
                    Amount = order.TotalAmount,
                    PaymentMethod = model.PaymentMethod, // COD / Bank
                    PaymentStatus = model.PaymentMethod == "COD" ? "Pending" : "Pending",

                    // ✅ NEW: TransactionId for manual methods
                    TransactionId = $"MANUAL-{Guid.NewGuid()}",

                    PaymentDate = DateTime.Now
                };

                _context.Payments.Add(payment);
                _context.SaveChanges();
            }
            // =============================
            // ADD ORDER ITEMS
            // =============================
            foreach (var item in cartItems)
            {
                _context.OrderItems.Add(new OrderItem
                {
                    OrderId = order.OrderId,
                    ProductId = item.ProductId,
                    ProductName = item.ProductName,
                    Quantity = item.Quantity,
                    Price = item.Price
                });
            }

            _context.SaveChanges();
            // =============================
            // STRIPE REDIRECT LOGIC
            // =============================
            if (model.PaymentMethod == "Stripe")
            {
                // Don't clear cart yet! Only clear after successful payment.
                // Redirect to Stripe Controller
                return RedirectToAction("CreateCheckoutSession", "Payment", new
                {
                    amount = (long)finalTotal,
                    orderId = order.OrderId
                });
            }

            // =============================
            // CREATE ADMIN NOTIFICATION
            // =============================
            var adminNotification = new AdminNotification
            {
                Title = "New Order Placed",
                Message = $"New order #{order.OrderId} placed by {order.FirstName} {order.LastName}",
                OrderId = order.OrderId,
                IsRead = false,
                CreatedAt = DateTime.Now
            };

            _context.AdminNotifications.Add(adminNotification);
            _context.SaveChanges(); // save notification first

            // =============================
            // SEND SIGNALR TO ADMIN
            // =============================
            _hub.Clients.All.SendAsync("ReceiveNotification"); // <-- SEND HERE

            // =============================
            // CLEAR CART
            // =============================
            HttpContext.Session.Remove("Cart");
            HttpContext.Session.Remove("CartWithQuantity");

            return RedirectToAction("ThankYou", "Home", new { id = order.OrderId });
        }


        [HttpPost]
        public async Task<IActionResult> ApplyDiscount(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
                return Json(new { success = false, message = "Enter a discount code." });

            var discount = await _context.DiscountCodes
                .Where(d => d.Code == code && d.IsActive &&
                    (d.ExpiryDate == null || d.ExpiryDate > DateTime.Now))
                .FirstOrDefaultAsync();

            if (discount == null)
            {
                return Json(new
                {
                    success = false,
                    message = "Invalid or expired discount code."
                });
            }

            return Json(new
            {
                success = true,
                discountAmount = discount.DiscountAmount,
                discountPercent = discount.DiscountPercent
            });
        }


        public IActionResult TermAndConditions()
        {
            return View();
        }
        public IActionResult PrivacyPolicy()
        {
            return View();
        }

        // GET: Thankyou page
        public IActionResult ThankYou(int id)
        {
            // Load order + items + product info
            var order = _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(i => i.Product)
                .FirstOrDefault(o => o.OrderId == id);

            // If order not found, show an error page or redirect
            if (order == null)
            {
                return View("OrderNotFound");
                // OR: return RedirectToAction("Index", "Home");
            }

            // Pass the order to the view
            return View(order);
        }

        [HttpPost]
        public async Task<IActionResult> SaveInvoiceFromOrder(int orderId)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.OrderId == orderId);

            if (order == null)
                return Json(new { success = false, message = "Order not found." });

            // Avoid duplicate invoices
            bool exists = await _context.Invoices
                .AnyAsync(i => i.InvoiceNumber == "INV-" + orderId);

            if (!exists)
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
                    TotalAmount = order.TotalAmount,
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
            }

            return Json(new { success = true });
        }



        //========================
        // GET: Sliders
        [HttpGet]
        public async Task<IActionResult> GetSliders()
        {
            var sliders = await _context.Sliders
                .Where(s => s.IsActive)
                .OrderBy(s => s.SortOrder)
                .Select(s => new
                {
                    s.Id,
                    s.ImageUrl,
                    s.Heading,
                    s.Subtitle,
                    s.ButtonText,
                    s.ButtonLink
                })
                .ToListAsync();

            return Json(sliders);
        }

        // GET: Lookbooks
        [HttpGet]
        public async Task<IActionResult> GetLookbooks()
        {
            var lookbooks = await _context.Lookbooks
                .Where(l => l.IsActive)
                .Include(l => l.PinnedProduct1)
                .Include(l => l.PinnedProduct2)
                .Select(l => new
                {
                    l.Id,
                    l.ImageUrl,
                    l.CssClass,
                    l.PinPosition1,
                    l.PinPosition2,
                    pin1 = l.PinnedProduct1 == null ? null : new
                    {
                        id = l.PinnedProduct1.Id,
                        name = l.PinnedProduct1.Name,
                        price = l.PinnedProduct1.Price,
                        imageUrl = l.PinnedProduct1.ImageUrl
                    },
                    pin2 = l.PinnedProduct2 == null ? null : new
                    {
                        id = l.PinnedProduct2.Id,
                        name = l.PinnedProduct2.Name,
                        price = l.PinnedProduct2.Price,
                        imageUrl = l.PinnedProduct2.ImageUrl
                    }
                })
                .ToListAsync();

            return Json(lookbooks);
        }

        // GET: Testimonials
        [HttpGet]
        public async Task<IActionResult> GetTestimonials()
        {
            var testimonials = await _context.Testimonials
                .Where(t => t.IsActive)
                .Include(t => t.Product)
                .Select(t => new
                {
                    t.Id,
                    t.Heading,
                    t.ReviewText,
                    t.Rating,
                    t.AuthorName,
                    t.AuthorLocation,
                    product = t.Product == null ? null : new
                    {
                        id = t.Product.Id,
                        name = t.Product.Name,
                        price = t.Product.Price,
                        imageUrl = t.Product.ImageUrl
                    }
                })
                .ToListAsync();

            return Json(testimonials);
        }

        // GET: SiteFeatures (Icon Box)
        [HttpGet]
        public async Task<IActionResult> GetSiteFeatures()
        {
            var features = await _context.SiteFeatures
                .Where(f => f.IsActive)
                .OrderBy(f => f.SortOrder)
                .Select(f => new
                {
                    f.Id,
                    f.IconClass,
                    f.IconFsClass,
                    f.Title,
                    f.Description
                })
                .ToListAsync();

            return Json(features);
        }
        [HttpPost]
        public IActionResult Subscribe([FromBody] string email)
        {
            if (string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
                return Json(new { success = false, message = "Please enter a valid email address." });

            // Check for duplicate
            bool alreadySubscribed = _context.NewsletterSubscribers
                .Any(s => s.Email.ToLower() == email.ToLower() && s.IsActive);

            if (alreadySubscribed)
                return Json(new { success = false, message = "This email is already subscribed!" });

            _context.NewsletterSubscribers.Add(new NewsletterSubscriber
            {
                Email = email.Trim().ToLower(),
                SubscribedAt = DateTime.Now,
                IsActive = true
            });
            _context.SaveChanges();

            return Json(new { success = true, message = "Thank you for subscribing!" });
        }




        [HttpPost]
        public IActionResult SetCurrency(string currency)
        {
            Response.Cookies.Append("SelectedCurrency", currency, new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddYears(1),
                IsEssential = true
            });
            return Ok();
        }

        [HttpPost]
        public IActionResult SetLanguage(string language)
        {
            Response.Cookies.Append("SelectedLanguage", language, new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddYears(1),
                IsEssential = true
            });
            return Ok();
        }


        [HttpGet]
        public async Task<IActionResult> CategoryProducts(int id, string sortOrder, int page = 1, int pageSize = 8)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null) return NotFound();

            var query = _context.Products
                .Include(p => p.Category)
                .Where(p => p.CategoryId == id && p.IsActive);

            query = sortOrder switch
            {
                "price_asc" => query.OrderBy(p => p.Price),
                "price_desc" => query.OrderByDescending(p => p.Price),
                "name_asc" => query.OrderBy(p => p.Name),
                "name_desc" => query.OrderByDescending(p => p.Name),
                _ => query.OrderBy(p => p.Id)
            };

            var totalItems = await query.CountAsync();
            var products = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return Json(new
                {
                    products = products.Select(p => new { p.Id, p.Name, p.Price, p.ImageUrl }),
                    pagination = new
                    {
                        currentPage = page,
                        totalPages = (int)Math.Ceiling(totalItems / (double)pageSize)
                    }
                });
            }

            ViewBag.CategoryName = category.Name;
            ViewBag.CategoryId = category.Id;
            return View(products);
        }


        [HttpGet]
        public async Task<IActionResult> Search(string q)
        {
            if (string.IsNullOrWhiteSpace(q))
                return Json(new { products = new List<object>(), categories = new List<object>() });

            q = q.ToLower().Trim();

            var products = await _context.Products
                .Where(p => p.IsActive && (
                    p.Name.ToLower().Contains(q) ||
                    p.Description.ToLower().Contains(q)))
                .Take(6)
                .Select(p => new { p.Id, p.Name, p.Price, p.ImageUrl })
                .ToListAsync();

            var categories = await _context.Categories
                .Where(c => c.IsActive && c.Name.ToLower().Contains(q))
                .Take(4)
                .Select(c => new { c.Id, c.Name, c.ImageUrl })
                .ToListAsync();

            return Json(new { products, categories });
        }
    }
}
