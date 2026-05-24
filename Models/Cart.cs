using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace EcomSaaS.Models
{
    public class Cart
    {
        [Key] // Marking the Id as the primary key
        public int Id { get; set; }

        [Required(ErrorMessage = "Customer ID is required.")] 
        public int CustomerId { get; set; }  // Foreign key for the Customer 

        [Required] 
        public Customer Customer { get; set; }

        [Required(ErrorMessage = "At least one cart item is required.")]
        public ICollection<CartItem> CartItems { get; set; }

        [Required] 
        [Display(Name = "Created At")]
        public DateTime CreatedAt { get; set; }

        // Calculate the total value of the cart based on the CartItems
        [Display(Name = "Total Amount")]
        [Range(0, double.MaxValue, ErrorMessage = "Total amount must be greater than or equal to zero.")]
        public decimal TotalAmount
        {
            get
            {
                return CartItems?.Sum(ci => ci.Quantity * ci.Price) ?? 0;
            }
        }
    }
}
