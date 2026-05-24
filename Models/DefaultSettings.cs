using System.ComponentModel.DataAnnotations;

namespace EcomSaaS.Models
{
    public class DefaultSettings
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string CompanyName { get; set; }

        public string? CompanyLogo { get; set; } // store path

        [Required]
        [EmailAddress]
        public string DefaultEmail { get; set; }

        [Required]
        [Phone]
        public string CompanyPhone { get; set; }
        public string? TimeZone { get; set; }
        public string? Currency { get; set; }
        public string? Address { get; set; }
        public string? Footer { get; set; }

        [Required]
        public string DevelopedBy { get; set; }
        public string? FacebookUrl { get; set; } // ✅ optional but useful
        public string? InstagramUrl { get; set; }
        public string? TwitterUrl { get; set; }
        public string? TiktokUrl { get; set; }
        public string? PinterestUrl { get; set; }
        public string? DateFormat { get; set; }

        public DateTime AddedDateTime { get; set; } = DateTime.Now;

        public DateTime? UpdatedDateTime { get; set; }

        //Stripe Settings 
        public string? StripePublishableKey { get; set; }
        public string? StripeSecretKey { get; set; }
        public string? StripeWebhookSecret { get; set; }
        public bool IsStripeEnabled { get; set; }
        public bool IsStripeLive { get; set; }
    }
}