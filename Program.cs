using EcomSaaS.Data;
using EcomSaaS.Hubs;
using EcomSaaS.Models;
using EcomSaaS.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Infrastructure;
using Rotativa.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// ------------------------------------------
// 1️⃣ Configure Database
// ------------------------------------------
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ------------------------------------------
// 2️⃣ Configure Identity
// ------------------------------------------
builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "RequestVerificationToken";
});

QuestPDF.Settings.License = LicenseType.Community;

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Admin/AccessDenied";
});

// ------------------------------------------
// 3️⃣ Add Custom Services
// ------------------------------------------
builder.Services.AddScoped<StripeService>();
builder.Services.AddScoped<CartService>();
builder.Services.AddScoped<EmailService>();

// ------------------------------------------
// 4️⃣ Add MVC, Session, CORS, SignalR
// ------------------------------------------
builder.Services.AddControllersWithViews();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });
});

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(60);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddSignalR();

// ------------------------------------------
// Build App
// ------------------------------------------
var app = builder.Build();

// ------------------------------------------
// 5️⃣ Middleware
// ------------------------------------------
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseCors("AllowAll");
app.UseAuthentication();
app.UseSession();
app.UseAuthorization();

// ------------------------------------------
// 6️⃣ Rotativa PDF Configuration
// ------------------------------------------
RotativaConfiguration.Setup(
    app.Environment.ContentRootPath,
    "wwwroot/Rotativa/wkhtmltox"
);

// ------------------------------------------
// 7️⃣ Map Controllers & Hubs
// ------------------------------------------
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapHub<NotificationHub>("/notificationHub");

// ------------------------------------------
// 8️⃣ Seed Roles, Admin User & Footer Links
// ------------------------------------------
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    // Seed Roles
    await SeedRoles(roleManager);

    // Seed Admin User
    string adminEmail = "admin@ecom.com";
    string adminPassword = "Admin@123";

    var adminUser = await userManager.FindByEmailAsync(adminEmail);
    if (adminUser == null)
    {
        var user = new ApplicationUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            FirstName = "Super",
            LastName = "Admin"
        };

        var result = await userManager.CreateAsync(user, adminPassword);
        if (result.Succeeded)
            await userManager.AddToRoleAsync(user, "Admin");
    }

    // Seed Footer Links
    if (!context.FooterLinks.Any())
    {
        context.FooterLinks.AddRange(
            new FooterLink { Title = "Privacy Policy", Url = "/privacy-policy", Column = "Help", SortOrder = 1, IsActive = true },
            new FooterLink { Title = "Returns + Exchanges", Url = "/returns", Column = "Help", SortOrder = 2, IsActive = true },
            new FooterLink { Title = "Shipping", Url = "/shipping", Column = "Help", SortOrder = 3, IsActive = true },
            new FooterLink { Title = "Terms & Conditions", Url = "/terms", Column = "Help", SortOrder = 4, IsActive = true },
            new FooterLink { Title = "FAQ's", Url = "/faq", Column = "Help", SortOrder = 5, IsActive = true },
            new FooterLink { Title = "Our Story", Url = "/about-us", Column = "AboutUs", SortOrder = 1, IsActive = true },
            new FooterLink { Title = "Contact Us", Url = "/contact", Column = "AboutUs", SortOrder = 2, IsActive = true },
            new FooterLink { Title = "Account", Url = "/account", Column = "AboutUs", SortOrder = 3, IsActive = true }
        );
        await context.SaveChangesAsync();
    }
}

// ------------------------------------------
// 9️⃣ Run App
// ------------------------------------------
app.Run();

// ------------------------------------------
// 🔟 Helper Method: Seed Roles
// ------------------------------------------
static async Task SeedRoles(RoleManager<IdentityRole> roleManager)
{
    if (!await roleManager.RoleExistsAsync("Admin"))
        await roleManager.CreateAsync(new IdentityRole("Admin"));

    if (!await roleManager.RoleExistsAsync("Customer"))
        await roleManager.CreateAsync(new IdentityRole("Customer"));
}