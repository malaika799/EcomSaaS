using System;
using System.ComponentModel.DataAnnotations;

namespace EcomSaaS.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; } // Primary Key for the product (auto-incremented in most DBs)

        [Required, StringLength(50)]
        public string Code { get; set; } // A unique code for the product 

        [Required, StringLength(200)]
        public string Name { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        [Required]
        [Range(0, double.MaxValue)]
        public decimal Price { get; set; }

        [Range(0, int.MaxValue)]
        public int StockQuantity { get; set; } = 0;

        public bool IsActive { get; set; } = true; // Product status (active or inactive)

        // Foreign Key for Category
        public int CategoryId { get; set; } // Category ID 
        public Category? Category { get; set; }

        // Foreign Key for Brand
        public int BrandId { get; set; } // Brand ID 
        public Brand? Brand { get; set; }

        // Media (Image, video, etc.)
        public string? ImageUrl { get; set; } // URL for the product's image (Optional)

        // SEO fields
        [StringLength(200)]
        public string? Slug { get; set; } // SEO-friendly slug (Optional, for URL optimization)

        // Audit fields (Created/Updated timestamp)
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

    }
}
