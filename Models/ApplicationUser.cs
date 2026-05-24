using Microsoft.AspNetCore.Identity;

namespace EcomSaaS.Models
{
    // This class extends IdentityUser so it can be used for authentication
    public class ApplicationUser : IdentityUser
    {
        // 👤 Basic Profile Info
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? ProfileImage { get; set; }

        // 📞 Optional extra contact info
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? Country { get; set; }

        // 🔗 Optional link to Customer table (for extra details / orders)
        public int? CustomerId { get; set; }
        public Customer? Customer { get; set; }

        // 🕒 Audit fields (optional but useful)
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true;
    }
}
