using EcomSaaS.Data;
using EcomSaaS.Models;
using EcomSaaS.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace EcomSaaS.Controllers
{
    [Route("[controller]/[action]")]
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly EmailService _emailService;
        private readonly AppDbContext _context; 

        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            EmailService emailService,
            AppDbContext context) 
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _emailService = emailService;
            _context = context; 
        }

        // -------------------------------
        // REGISTER
        // -------------------------------
        [HttpGet]
        public IActionResult Register()
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(
            string firstName,
            string lastName,
            string email,
            string password,
            string phoneNumber = "")
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
                return Json(new { success = false, message = "Email and password are required." });

            var existingUser = await _userManager.FindByEmailAsync(email);
            if (existingUser != null)
                return Json(new { success = false, message = "Email is already registered." });

            // 1️⃣ Create ApplicationUser
            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                FirstName = firstName,
                LastName = lastName,
                PhoneNumber = phoneNumber,
                IsActive = true
            };

            var result = await _userManager.CreateAsync(user, password);

            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return Json(new { success = false, message = errors });
            }

            // 2️⃣ Create Customer
            var customer = new Customer
            {
                Name = $"{firstName} {lastName}",
                Email = email,
                PhoneNumber = phoneNumber ?? "",
                Address = user.Address,
                City = user.City,
                Country = user.Country,
                OpeningBalance = 0,
                AddedDateTime = DateTime.Now
            };

            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();

            // 3️⃣ Link Customer → User
            user.CustomerId = customer.Id;
            await _userManager.UpdateAsync(user);

            // 4️⃣ Assign Role
            await _userManager.AddToRoleAsync(user, "Customer");

            // 5️⃣ Sign in
            await _signInManager.SignInAsync(user, isPersistent: false);

            // 6️⃣ Session
            HttpContext.Session.SetString("ApplicationUserId", user.Id);

            return Json(new
            {
                success = true,
                redirectUrl = Url.Action("Index", "Home")
            });
        }

        // -------------------------------
        // LOGIN
        // -------------------------------
        [HttpGet]
        public IActionResult Login()
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string email, string password)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
                return Json(new { success = false, message = "Invalid email or password." });

            if (!user.IsActive)
                return Json(new { success = false, message = "Your account is deactivated." });

            var result = await _signInManager.PasswordSignInAsync(
                user.UserName,
                password,
                false,
                false);

            if (result.Succeeded)
            {
                HttpContext.Session.SetString("ApplicationUserId", user.Id);

                // 🔴 ADMIN
                if (await _userManager.IsInRoleAsync(user, "Admin"))
                {
                    return Json(new
                    {
                        success = true,
                        redirectUrl = Url.Action("Dashboard", "Admin")
                    });
                }

                // 🟢 CUSTOMER / USER
                if (await _userManager.IsInRoleAsync(user, "Customer"))
                {
                    return Json(new
                    {
                        success = true,
                        redirectUrl = Url.Action("Dashboard", "UserDashboard")
                    });
                }

                // 🔵 fallback (optional)
                return Json(new
                {
                    success = true,
                    redirectUrl = Url.Action("Index", "Home")
                });
            }


            return Json(new { success = false, message = "Invalid email or password." });
        }

        // -------------------------------
        // FORGOT PASSWORD
        // -------------------------------
        [HttpPost]
        public async Task<IActionResult> ForgotPassword(string email)
        {
            if (string.IsNullOrEmpty(email))
                return Json(new { success = false, message = "Email is required." });

            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
                return Json(new { success = false, message = "No account found with this email." });

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);

            var resetLink = Url.Action(
                "ResetPassword",
                "Account",
                new { token, email = user.Email },
                Request.Scheme);

            var subject = "Reset Your Password - EcomSaaS";
            var body = $@"
                <p>Hello {user.FirstName ?? "User"},</p>
                <p>Click the link below to reset your password:</p>
                <p><a href='{resetLink}'>Reset Password</a></p>";

            await _emailService.SendAsync(user.Email, subject, body);

            return Json(new { success = true, message = "Password reset link sent." });
        }

        // -------------------------------
        // RESET PASSWORD
        // -------------------------------
        [HttpGet]
        public IActionResult ResetPassword(string token, string email)
        {
            ViewData["Token"] = token;
            ViewData["Email"] = email;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ResetPassword(string email, string token, string newPassword)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
                return Json(new { success = false, message = "User not found." });

            var result = await _userManager.ResetPasswordAsync(user, token, newPassword);

            if (result.Succeeded)
                return Json(new { success = true, message = "Password reset successful." });

            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            return Json(new { success = false, message = errors });
        }

        // -------------------------------
        // LOGOUT
        // -------------------------------
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }
}
