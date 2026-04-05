using Dapper;
using SV22T1020606.DataLayers.Interfaces;
using SV22T1020606.Models.Dashboard;

namespace SV22T1020606.DataLayers.SQLServer
{
    public class DashboardRepository : BaseRepository, IDashboardRepository
    {
        // Kế thừa constructor từ BaseRepository giống hệt CustomerRepository
        public DashboardRepository(string connectionString) : base(connectionString) { }

        public async Task<DashboardViewModel> GetDashboardDataAsync()
        {
            var model = new DashboardViewModel();
            using var connection = GetConnection(); // Gọi GetConnection() từ BaseRepository

            // 1. Lấy dữ liệu 4 ô trên cùng
            string sqlTodayRevenue = @"
                SELECT COALESCE(SUM(od.Quantity * od.SalePrice), 0)
                FROM OrderDetails od
                JOIN Orders o ON od.OrderID = o.OrderID
                WHERE CAST(o.OrderTime AS DATE) = CAST(GETDATE() AS DATE) AND o.Status != -1";
            model.TodayRevenue = await connection.ExecuteScalarAsync<decimal>(sqlTodayRevenue);

            model.TotalOrders = await connection.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM Orders");
            model.TotalCustomers = await connection.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM Customers");
            model.TotalProducts = await connection.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM Products");

            // 2. Lấy dữ liệu Top 4 sản phẩm bán chạy nhất
            string sqlTopProducts = @"
                SELECT TOP 4 p.ProductName, SUM(od.Quantity) AS SellCount
                FROM OrderDetails od
                JOIN Products p ON od.ProductID = p.ProductID
                GROUP BY p.ProductName
                ORDER BY SellCount DESC";
            var topProducts = await connection.QueryAsync<TopProduct>(sqlTopProducts);
            model.TopProducts = topProducts.ToList();

            // 3. Lấy dữ liệu 3 đơn hàng cần xử lý
            string sqlPendingOrders = @"
                SELECT TOP 3 o.OrderID, c.CustomerName, o.OrderTime, o.Status,
                       COALESCE((SELECT SUM(Quantity * SalePrice) FROM OrderDetails WHERE OrderID = o.OrderID), 0) AS TotalAmount
                FROM Orders o
                JOIN Customers c ON o.CustomerID = c.CustomerID
                WHERE o.Status IN (1, 2)
                ORDER BY o.OrderTime DESC";
            var pendingOrders = await connection.QueryAsync<PendingOrder>(sqlPendingOrders);
            model.PendingOrders = pendingOrders.ToList();

            // 4. Lấy dữ liệu biểu đồ
            string sqlChart = @"
                SELECT MONTH(o.OrderTime) AS Month, SUM(od.Quantity * od.SalePrice) AS Revenue
                FROM OrderDetails od
                JOIN Orders o ON od.OrderID = o.OrderID
                WHERE YEAR(o.OrderTime) = YEAR(GETDATE()) AND o.Status != -1
                GROUP BY MONTH(o.OrderTime)
                ORDER BY MONTH(o.OrderTime)";
            var chartData = await connection.QueryAsync(sqlChart);

            foreach (var item in chartData)
            {
                model.ChartLabels.Add($"Tháng {item.Month}");
                model.ChartData.Add(Convert.ToDecimal(item.Revenue) / 1000000m);
            }

            return model;
        }
    }
}