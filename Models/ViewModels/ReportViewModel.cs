namespace EcomSaaS.Models.ViewModels
{
    public class ReportViewModel
    {
        public int TotalOrders { get; set; }
        public decimal TotalAmount { get; set; }
        public int PendingOrders { get; set; }
        public int CompletedOrders { get; set; }

        public List<MonthlyReport> MonthlyReports { get; set; } = new();
    }

    public class MonthlyReport
    {
        public string Month { get; set; }
        public decimal Total { get; set; }
    }
}
