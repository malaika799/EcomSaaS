using System;
using System.ComponentModel.DataAnnotations;

namespace EcomSaaS.Models
{
    public class Customer
    {
        [Key]
        public int Id { get; set; }  // Primary key for Customer

        [Display(Name = "Name")]
        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; }

        [Display(Name = "Email")]
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string? Email { get; set; }

        [Display(Name = "Phone Number")]
        [Required(ErrorMessage = "Phone Number is required")]
        [Phone(ErrorMessage = "Invalid Phone Number")]
        public string PhoneNumber { get; set; }

        [Display(Name = "Opening Balance")]
        [Required(ErrorMessage = "Opening Balance is required")]
        public decimal OpeningBalance { get; set; } = 0;

        [Display(Name = "Date of Birth")]
        [DataType(DataType.Date)]
        public DateTime? DOB { get; set; }

        [Display(Name = "Country")]
        public string? Country { get; set; }

        [Display(Name = "City")]
        public string? City { get; set; }

        [Display(Name = "Address")]
        public string? Address { get; set; }

        [Display(Name = "Added Date")]
        public DateTime AddedDateTime { get; set; } = DateTime.Now;

        [Display(Name = "Updated Date Time")]
        public DateTime? UpdatedDateTime { get; set; }

        // Navigation property for Cart
        public ICollection<Cart>? Carts { get; set; } // A customer can have multiple carts
    }
}
