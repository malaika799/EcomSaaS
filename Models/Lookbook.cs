namespace EcomSaaS.Models
{
    public class Lookbook
    {
        public int Id { get; set; }
        public string ImageUrl { get; set; }
        public string CssClass { get; set; }  // e.g. "lookbook-1", "lookbook-2"
        public bool IsActive { get; set; } = true;

        // Pinned products (up to 2 pins per lookbook image)
        public int? PinnedProductId1 { get; set; }
        public string? PinPosition1 { get; set; } // e.g. "item-1"

        public int? PinnedProductId2 { get; set; }
        public string? PinPosition2 { get; set; } // e.g. "item-2"

        // Navigation
        public Product PinnedProduct1 { get; set; }
        public Product PinnedProduct2 { get; set; }
    }
}