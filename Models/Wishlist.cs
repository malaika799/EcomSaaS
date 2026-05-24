using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EcomSaaS.Models
{
    public class Wishlist
    {
        [Key]
        public int Id { get; set; }

        // 🔗 Link to the logged-in ApplicationUser (Identity)
        [Required]
        public string ApplicationUserId { get; set; }

        [ForeignKey(nameof(ApplicationUserId))]
        public ApplicationUser ApplicationUser { get; set; }

        // 🔗 Optional link to Customer (if you want to connect to your Customer table)
        public int? CustomerId { get; set; }

        [ForeignKey(nameof(CustomerId))]
        public Customer? Customer { get; set; }

        // 🛒 Product being wishlisted
        [Required]
        public int ProductId { get; set; }

        [ForeignKey(nameof(ProductId))]
        public Product Product { get; set; }

        // 🕒 Metadata
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
