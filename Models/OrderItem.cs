using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace EcomSaaS.Models
{
    public class OrderItem
    {
        public int OrderItemId { get; set; }

        [Required]
        public int OrderId { get; set; }

        [Required]
        public int ProductId { get; set; }

        [Required]
        public string ProductName { get; set; }

        //public string Variant { get; set; } // Size/Color (optional)

        [Required]
        public int Quantity { get; set; }

        [Required]
        public decimal Price { get; set; }

        // Navigation
        [ValidateNever]
        public Order Order { get; set; }

        // Add this
        [ValidateNever]
        public Product Product { get; set; }
    }
}
