using System.ComponentModel.DataAnnotations;

namespace EcomSaaS.Models
{
    public class CartItem
    {
        public int CartItemId { get; set; }   // primary key
        public int CartId { get; set; }       // foreign key to Cart
        public int ProductId { get; set; }

        [Required]
        public string ProductName { get; set; }  // ✅ Add this

        [Required]
        public int Quantity { get; set; }

        [Required]
        public decimal Price { get; set; }

        // Optional navigation property
        public Product Product { get; set; }
    }
}
