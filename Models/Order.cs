using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EcomSaaS.Models
{
    public class Order
    {
        public int OrderId { get; set; }

        // 🟩 Required Customer Info
        [Required]
        public string FirstName { get; set; }

        [Required]
        public string LastName { get; set; }

        [Required]
        public string Country { get; set; }

        [Required]
        public string City { get; set; }

        [Required]
        public string Address { get; set; }

        [Required]
        [Phone]
        public string Phone { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        // 🟨 Optional
        [ValidateNever]
        public string Note { get; set; }

        // 🟦 Payment
        [Required]
        public string PaymentMethod { get; set; } // "Bank", "COD"

        // 🟥 Order Amounts
        [Required]
        public decimal Subtotal { get; set; }

        public decimal DiscountAmount { get; set; } = 0;
        public decimal TotalAmount { get; set; }

        // 🟧 Order Status
        public string OrderStatus { get; set; } = "Pending";

        // 🟦 Date
        public DateTime OrderDate { get; set; } = DateTime.Now;

        // 🟪 Relationship: Order Items
        public List<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
        // ✅ ADD THIS (Payment Navigation)
        public Payment Payment { get; set; }
        public Shipping Shipping { get; set; }

    }
}
