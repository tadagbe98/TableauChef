using System;
using System.Collections.Generic;

namespace TableauChef.Models
{
    public class DashboardMetrics
    {
        public double TotalRevenue { get; set; }
        public int TotalClients { get; set; }
        public int TotalOrders { get; set; }
        public double NetMargin { get; set; }
        public List<TopProduct> TopSellingProducts { get; set; } = new List<TopProduct>();
    }

    public class TopProduct
    {
        public string Name { get; set; }
        public int SoldQuantity { get; set; }
    }
}
