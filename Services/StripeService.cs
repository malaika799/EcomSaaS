using Stripe;
using EcomSaaS.Data;

namespace EcomSaaS.Services
{
    public class StripeService
    {
        private readonly AppDbContext _context;

        public StripeService(AppDbContext context)
        {
            _context = context;
        }

        public void ConfigureStripe()
        {
            var settings = _context.DefaultSettings.FirstOrDefault();

            if (settings == null || string.IsNullOrEmpty(settings.StripeSecretKey))
                throw new Exception("Stripe settings not configured");

            StripeConfiguration.ApiKey = settings.StripeSecretKey;
        }
    }
}