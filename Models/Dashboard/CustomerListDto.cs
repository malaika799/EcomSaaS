namespace EcomSaaS.Models.Dashboard
{
    public class CustomerListDto
    {
        public string Name { get; set; }
        public string Initial { get; set; }
        public int InvoiceCount { get; set; }
        public decimal Outstanding { get; set; }
    }
}
