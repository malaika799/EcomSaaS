namespace EcomSaaS.Models.Dashboard
{
    public class InvoiceStatsDto
    {
        public decimal Invoiced { get; set; }
        public decimal Received { get; set; }
        public decimal Outstanding { get; set; }
        public decimal Overdue { get; set; }
    }
}
