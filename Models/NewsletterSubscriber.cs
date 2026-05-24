// Models/NewsletterSubscriber.cs
namespace EcomSaaS.Models
{
    public class NewsletterSubscriber
    {
        public int Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public DateTime SubscribedAt { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;
    }
}