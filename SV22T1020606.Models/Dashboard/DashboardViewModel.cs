using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SV22T1020606.Models.Dashboard
{
    // Class gom dữ liệu hiển thị ra trang chủ
    public class DashboardViewModel
    {
        public decimal TodayRevenue { get; set; } = 0;
        public int TotalOrders { get; set; } = 0;
        public int TotalCustomers { get; set; } = 0;
        public int TotalProducts { get; set; } = 0;

        public List<string> ChartLabels { get; set; } = new List<string>();
        public List<decimal> ChartData { get; set; } = new List<decimal>();

        public List<TopProduct> TopProducts { get; set; } = new List<TopProduct>();
        public List<PendingOrder> PendingOrders { get; set; } = new List<PendingOrder>();
    }

    public class TopProduct
    {
        public string ProductName { get; set; } = "";
        public int SellCount { get; set; } = 0;
    }

    public class PendingOrder
    {
        public int OrderID { get; set; }
        public string CustomerName { get; set; } = "";
        public DateTime OrderTime { get; set; }
        public decimal TotalAmount { get; set; }
        public int Status { get; set; }
    }
}