namespace EcomSaaS.Models.Dashboard
{
    public class RecentInvoiceDto
    {
        public int OrderId { get; set; }
        public string CustomerName { get; set; }
        public DateTime CreatedAt { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
