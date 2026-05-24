using System;
using System.ComponentModel.DataAnnotations;

namespace EcomSaaS.Models
{
    public class Payment
    {
        [Key]
        public int Id { get; set; } // Primary Key for Payment

        [Required]  
        public int OrderId { get; set; } // Foreign Key linking the payment to an Order

        [Required]  
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0.")]
        public decimal Amount { get; set; } // The amount paid for the order

        [Required]  // Payment method is required (PayPal, Credit Card, etc.)
        [StringLength(50, ErrorMessage = "Payment method can't exceed 50 characters.")]
        public string PaymentMethod { get; set; } 

        [Required]  
        [StringLength(50, ErrorMessage = "Payment status can't exceed 50 characters.")]
        public string PaymentStatus { get; set; } // The status of the payment (e.g., "Pending", "Completed", "Failed")

        [Required]
        [StringLength(100)]
        public string TransactionId { get; set; }

        [Required]  
        [DataType(DataType.DateTime)]
        public DateTime PaymentDate { get; set; } 

        // Navigation property to the Order related to this payment
        public Order Order { get; set; }  
    }
}
