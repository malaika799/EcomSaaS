namespace EcomSaaS.Models
{
    public class DiscountCode
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public decimal DiscountAmount { get; set; }    // fixed discount
        public decimal DiscountPercent { get; set; }   // % discount
        public bool IsActive { get; set; }
        public DateTime? ExpiryDate { get; set; }
    }

}
