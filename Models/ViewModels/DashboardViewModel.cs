using EcomSaaS.Models;
using System.Collections.Generic;

namespace EcomSaaS.Models.ViewModels
{
    public class DashboardViewModel
    {
        public ApplicationUser User { get; set; }

        // Summary Cards
        public int TotalOrders { get; set; }
        public decimal TotalAmount { get; set; }
        public int PendingOrders { get; set; }
        public int CompletedOrders { get; set; }

        // Revenue Chart
        public List<string> Days { get; set; }
        public List<decimal> ReceivedRevenue { get; set; }
        public List<decimal> OutstandingRevenue { get; set; }
    }
}
