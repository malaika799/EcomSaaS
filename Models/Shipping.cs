using System;
using System.ComponentModel.DataAnnotations;

namespace EcomSaaS.Models
{
    public class Shipping
    {
        [Key]
        public int Id { get; set; }  // Primary Key for Shipping

        [Required]  
        public int OrderId { get; set; }  // Foreign Key linking this shipping record to an Order

        [Required]  // Carrier name is required (e.g., UPS, FedEx)
        [StringLength(100, ErrorMessage = "Carrier name can't exceed 100 characters.")]
        public string Carrier { get; set; }  // The carrier responsible for shipping the order

        [Required]  // Tracking number is required for tracking the shipment
        [StringLength(50, ErrorMessage = "Tracking number can't exceed 50 characters.")]
        public string TrackingNumber { get; set; }  // The tracking number for the shipment

        [Required]  // The date when the order was shipped
        [DataType(DataType.Date)]
        public DateTime ShippedDate { get; set; }  // The date when the item was shipped

        [Required]  
        [StringLength(50, ErrorMessage = "Shipping status can't exceed 50 characters.")]
        public string ShippingStatus { get; set; }  // The status of the shipment (e.g., "Shipped", "In Transit", "Delivered")

        // Navigation property to the Order associated with this shipping record
        public Order Order { get; set; }

    }
}
