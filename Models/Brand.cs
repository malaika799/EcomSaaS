using System.ComponentModel.DataAnnotations;

namespace EcomSaaS.Models
{
    public class Brand
    {
        [Key]
        public int Id { get; set; }
        [StringLength(500)]
        public string? ImageUrl { get; set; }

        [Required, StringLength(200)]
        public string Name { get; set; } = string.Empty; // Non-nullable, must be set

        [StringLength(500)]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        public ICollection<Product>? Products { get; set; }
    }
}
