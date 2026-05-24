using EcomSaaS.Models;
using EcomSaaS.Models.ViewModels;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EcomSaaS.Data
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Brand> Brands { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Shipping> Shippings { get; set; }
        public DbSet<Offer> Offers { get; set; }
        public DbSet<Wishlist> Wishlists { get; set; }
        public DbSet<DiscountCode> DiscountCodes { get; set; }
        public DbSet<AdminNotification> AdminNotifications { get; set; }

        public DbSet<DefaultSettings> DefaultSettings { get; set; }

        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<InvoiceLineItem> InvoiceItems { get; set; }
        public DbSet<Slider> Sliders { get; set; }
        public DbSet<Lookbook> Lookbooks { get; set; }
        public DbSet<Testimonial> Testimonials { get; set; }
        public DbSet<SiteFeature> SiteFeatures { get; set; }

        public DbSet<FooterLink> FooterLinks { get; set; }
        public DbSet<NewsletterSubscriber> NewsletterSubscribers { get; set; }
        public DbSet<TopBarSettings> TopBarSettings { get; set; }

        // ✅ ADD THIS METHOD
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);


            builder.Entity<ApplicationUser>()
                .HasOne(u => u.Customer)
                .WithMany()
                .HasForeignKey(u => u.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<DefaultSettings>().HasData(
                new DefaultSettings
                {
                    Id = 1,
                    CompanyName = "Ecomus Store",
                    DefaultEmail = "admin@ecomus.com",
                    CompanyPhone = "0000000000",
                    DevelopedBy = "DynSof",
                    AddedDateTime = DateTime.Now
                }
            );
            builder.Entity<Order>()
            .HasOne(o => o.Shipping)
            .WithOne(s => s.Order)
            .HasForeignKey<Shipping>(s => s.OrderId);


            builder.Entity<Order>()
                .HasOne(o => o.Payment)
                .WithOne(p => p.Order)
                .HasForeignKey<Payment>(p => p.OrderId);

            builder.Entity<Lookbook>()
                .HasOne(l => l.PinnedProduct1)
                .WithMany()
                .HasForeignKey(l => l.PinnedProductId1)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<Lookbook>()
                .HasOne(l => l.PinnedProduct2)
                .WithMany()
                .HasForeignKey(l => l.PinnedProductId2)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<Testimonial>()
                .HasOne(t => t.Product)
                .WithMany()
                .HasForeignKey(t => t.ProductId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
