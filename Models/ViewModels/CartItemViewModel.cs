
namespace EcomSaaS.Models.ViewModels
{
    public class CartItemViewModel
    {
        public int ProductId { get; set; }
        public string Name { get; set; }
        public string ImageUrl { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; } = 1;

        public decimal SubTotal => Price * Quantity;
    }
}
