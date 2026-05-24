using System.Collections.Generic;
using EcomSaaS.Validators;
using System.ComponentModel.DataAnnotations;

namespace EcomSaaS.Models.ViewModels
{
    public class CheckoutViewModel
    {
        [Required(ErrorMessage = "First Name is required")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Last Name is required")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Country is required")]
        public string Country { get; set; }

        [Required(ErrorMessage = "City is required")]
        public string City { get; set; }

        [Required(ErrorMessage = "Address is required")]
        public string Address { get; set; }

        [Required(ErrorMessage = "Phone number is required")]
        [RegularExpression(@"^\+\d{1,3}\s\d{3}\s\d{7}$", ErrorMessage = "Phone number must be in format +92 300 0000000")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Enter a valid email address")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Payment method is required")]
        public string PaymentMethod { get; set; }

        [MustBeTrue(ErrorMessage = "You must accept terms and conditions")]
        [Display(Name = "Agree to Terms")]
        public bool AgreeToTerms { get; set; }


        public string Note { get; set; }

        // 🔽 Add this missing property
        public string DiscountCode { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal Subtotal { get; set; }
        public decimal TotalAmount { get; set; }

        public List<CartItem> CartItems { get; set; }
    }
}
