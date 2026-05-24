namespace EcomSaaS.Models
{
    public class Testimonial
    {
        public int Id { get; set; }
        public string Heading { get; set; }
        public string ReviewText { get; set; }
        public int Rating { get; set; }  // 1 to 5
        public string AuthorName { get; set; }
        public string AuthorLocation { get; set; }  // e.g. "Customer from USA"

        // Linked product (reuses existing Products table)
        public int? ProductId { get; set; }
        public Product Product { get; set; }

        public bool IsActive { get; set; } = true;
    }
}