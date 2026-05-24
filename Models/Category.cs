using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EcomSaaS.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }   // Auto-increment primary key

        [Required, StringLength(150)]
        public string Name { get; set; }  // Non-nullable, must be set

        [StringLength(300)]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;
        public string? ImageUrl { get; set; } 


        // SEO-friendly slug
        [StringLength(200)]
        public string? Slug { get; set; }

        // Navigation: One category -> many products
        public ICollection<Product> Products { get; set; } = new List<Product>();

        // Audit
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}
