using Dapper;
using SV22T1020606.DataLayers.Interfaces;
using SV22T1020606.Models.Common;
using SV22T1020606.Models.Sales;
using System.Data;

namespace SV22T1020606.DataLayers.SQLServer
{
    public class OrderRepository : BaseRepository, IOrderRepository
    {
        public OrderRepository(string connectionString) : base(connectionString)
        {
        }
        public async Task<PagedResult<OrderViewInfo>> ListAsync(OrderSearchInput input)
        {
            using var connection = GetConnection();
            var parameters = new DynamicParameters();

            // Chỉ giữ các tham số cần thiết
            parameters.Add("@searchValue", $"%{input.SearchValue ?? ""}%");
            parameters.Add("@status", (int)input.Status);
            parameters.Add("@pageSize", input.PageSize);
            parameters.Add("@offset", input.Offset);
            parameters.Add("@dateFrom", input.DateFrom);
            parameters.Add("@dateTo", input.DateTo);
            // THÊM ĐIỀU KIỆN o.Status <> -5 VÀO ĐÂY
            var sql = @"
        -- 1. Đếm tổng số đơn hàng thỏa điều kiện
        SELECT COUNT(*)
        FROM Orders as o
        LEFT JOIN Customers as c ON o.CustomerID = c.CustomerID
        WHERE (@searchValue = '' OR c.CustomerName LIKE @searchValue OR c.Phone LIKE @searchValue)
            AND o.Status <> -5 
            AND (@status = 0 OR o.Status = @status)
            AND (@dateFrom IS NULL OR CAST(o.OrderTime AS DATE) >= @dateFrom)
            AND (@dateTo IS NULL OR CAST(o.OrderTime AS DATE) <= @dateTo)
        -- 2. Lấy dữ liệu hiển thị
        SELECT o.OrderID, 
               o.OrderTime, 
               o.DeliveryProvince, 
               o.DeliveryAddress, 
               o.Status,
               c.CustomerName,
               c.Phone as CustomerPhone,
               e.FullName as EmployeeName,
               ISNULL((SELECT SUM(Quantity * SalePrice) 
                       FROM OrderDetails 
                       WHERE OrderID = o.OrderID), 0) as SumOfPrice
        FROM Orders as o
        LEFT JOIN Customers as c ON o.CustomerID = c.CustomerID
        LEFT JOIN Employees as e ON o.EmployeeID = e.EmployeeID
        WHERE (@searchValue = '' OR c.CustomerName LIKE @searchValue OR c.Phone LIKE @searchValue)
          AND o.Status <> -5 
          AND (@status = 0 OR o.Status = @status)
        ORDER BY o.OrderID DESC
        OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY;";

            using var multi = await connection.QueryMultipleAsync(sql, parameters);

            int rowCount = await multi.ReadFirstAsync<int>();
            var data = (await multi.ReadAsync<OrderViewInfo>()).ToList();

            return new PagedResult<OrderViewInfo>
            {
                Page = input.Page,
                PageSize = input.PageSize,
                RowCount = rowCount,
                DataItems = data
            };
        }

        // Các hàm khác giữ nguyên cấu trúc đơn giản nhất
        public async Task<OrderViewInfo?> GetAsync(int orderID)
        {
            using var connection = GetConnection();
            // Đảm bảo có o.* để lấy DeliveryAddress, DeliveryProvince...
            var sql = @"SELECT o.*, 
                   c.CustomerName,
                   c.ContactName AS CustomerContactName,
                   c.Email AS CustomerEmail,
                   c.Phone AS CustomerPhone,
                   c.Address AS CustomerAddress,
                   e.FullName AS EmployeeName,
                   s.ShipperName,
                   s.Phone AS ShipperPhone
            FROM Orders o
            LEFT JOIN Customers c ON o.CustomerID = c.CustomerID
            LEFT JOIN Employees e ON o.EmployeeID = e.EmployeeID
            LEFT JOIN Shippers s ON o.ShipperID = s.ShipperID
            WHERE o.OrderID = @orderID";
            return await connection.QueryFirstOrDefaultAsync<OrderViewInfo>(sql, new { orderID });
        }

        //public async Task<int> AddAsync(Order data)
        //{
        //    using var connection = GetConnection();
        //    var sql = @"INSERT INTO Orders(CustomerID, OrderTime, DeliveryProvince, DeliveryAddress, EmployeeID, Status)
        //                VALUES(@CustomerID, GETDATE(), @DeliveryProvince, @DeliveryAddress, @EmployeeID, 1);
        //                SELECT SCOPE_IDENTITY();";
        //    var id = await connection.ExecuteScalarAsync<int>(sql, data);
        //    return id;
        //}
        public async Task<int> AddAsync(Order data)
        {
            using var connection = GetConnection();
            var sql = @"INSERT INTO Orders(CustomerID, OrderTime, DeliveryProvince, DeliveryAddress, EmployeeID, Status)
                VALUES(@CustomerID, GETDATE(), @DeliveryProvince, @DeliveryAddress, @EmployeeID, @Status);
                SELECT SCOPE_IDENTITY();";
            var id = await connection.ExecuteScalarAsync<int>(sql, data);
            return id;
        }

        public async Task<bool> UpdateAsync(Order data)
        {
            using var connection = GetConnection();
            // Bổ sung cập nhật DeliveryProvince, DeliveryAddress và OrderTime
            var sql = @"UPDATE Orders 
                SET Status = @Status, 
                    DeliveryProvince = @DeliveryProvince,
                    DeliveryAddress = @DeliveryAddress,
                    OrderTime = @OrderTime,
                    ShipperID = @ShipperID, 
                    ShippedTime = @ShippedTime 
                WHERE OrderID = @OrderID";

            return await connection.ExecuteAsync(sql, data) > 0;
        }

        public async Task<bool> DeleteAsync(int orderID)
        {
            using var connection = GetConnection();
            var sql = "DELETE FROM Orders WHERE OrderID = @orderID";
            return await connection.ExecuteAsync(sql, new { orderID }) > 0;
        }

        // --- Phần chi tiết đơn hàng (OrderDetails) ---
        public async Task<List<OrderDetailViewInfo>> ListDetailsAsync(int orderID)
        {
            using var connection = GetConnection();
            var sql = @"SELECT d.*, p.ProductName, p.Photo, p.Unit
                        FROM OrderDetails d
                        JOIN Products p ON d.ProductID = p.ProductID
                        WHERE d.OrderID = @orderID";
            var data = await connection.QueryAsync<OrderDetailViewInfo>(sql, new { orderID });
            return data.ToList();
        }

        // --- Phần chi tiết đơn hàng (OrderDetails) ---

        public async Task<OrderDetailViewInfo?> GetDetailAsync(int orderID, int productID)
        {
            using var connection = GetConnection();
            var sql = @"SELECT d.*, p.ProductName, p.Photo, p.Unit
                FROM OrderDetails d
                JOIN Products p ON d.ProductID = p.ProductID
                WHERE d.OrderID = @orderID AND d.ProductID = @productID";
            return await connection.QueryFirstOrDefaultAsync<OrderDetailViewInfo>(sql, new { orderID, productID });
        }

        public async Task<bool> AddDetailAsync(OrderDetail data)
        {
            using var connection = GetConnection();
            var sql = @"INSERT INTO OrderDetails(OrderID, ProductID, Quantity, SalePrice)
                VALUES(@OrderID, @ProductID, @Quantity, @SalePrice)";
            return await connection.ExecuteAsync(sql, data) > 0;
        }

        public async Task<bool> UpdateDetailAsync(OrderDetail data)
        {
            using var connection = GetConnection();
            var sql = @"UPDATE OrderDetails 
                SET Quantity = @Quantity, SalePrice = @SalePrice 
                WHERE OrderID = @OrderID AND ProductID = @ProductID";
            return await connection.ExecuteAsync(sql, data) > 0;
        }

        public async Task<bool> DeleteDetailAsync(int orderID, int productID)
        {
            using var connection = GetConnection();
            var sql = "DELETE FROM OrderDetails WHERE OrderID = @orderID AND ProductID = @productID";
            return await connection.ExecuteAsync(sql, new { orderID, productID }) > 0;
        }
        // Duyệt đơn hàng (Chuyển trạng thái sang 2)
        public async Task<bool> AcceptAsync(int orderID, int employeeID)
        {
            using var connection = GetConnection();
            var sql = @"UPDATE Orders 
                SET Status = 2, 
                    AcceptTime = GETDATE(), 
                    EmployeeID = @employeeID 
                WHERE OrderID = @orderID";

            // PHẢI TRUYỀN CẢ 2 BIẾN NÀY VÀO ĐỐI TƯỢNG MỚI
            return await connection.ExecuteAsync(sql, new { orderID, employeeID }) > 0;
        }

        // Từ chối đơn hàng (Chuyển sang -2)
        public async Task<bool> RejectAsync(int orderID, int employeeID) // Thêm tham số
        {
            using var connection = GetConnection();
            var sql = @"UPDATE Orders 
                SET Status = -2, FinishedTime = GETDATE(), EmployeeID = @employeeID 
                WHERE OrderID = @orderID AND Status = 1";
            return await connection.ExecuteAsync(sql, new { orderID, employeeID }) > 0;
        }

        // Hủy đơn hàng (Chuyển sang -1)
        public async Task<bool> CancelAsync(int orderID)
        {
            using var connection = GetConnection();
            var sql = @"UPDATE Orders 
                SET Status = -1, FinishedTime = GETDATE() 
                WHERE OrderID = @orderID AND Status IN (1, 2, 3)";
            return await connection.ExecuteAsync(sql, new { orderID }) > 0;
        }

        // Chuyển giao hàng (Cập nhật ShipperID và trạng thái 3)
        public async Task<bool> ShipAsync(int orderID, int shipperID, int employeeID) // Thêm tham số
        {
            using var connection = GetConnection();
            var sql = @"UPDATE Orders 
                SET Status = 3, ShipperID = @shipperID, ShippedTime = GETDATE(), EmployeeID = @employeeID 
                WHERE OrderID = @orderID AND Status = 2";
            return await connection.ExecuteAsync(sql, new { orderID, shipperID, employeeID }) > 0;
        }

        // Hoàn tất đơn hàng (Chuyển sang 4)
        public async Task<bool> FinishAsync(int orderID)
        {
            using var connection = GetConnection();
            var sql = @"UPDATE Orders 
                SET Status = 4, FinishedTime = GETDATE() 
                WHERE OrderID = @orderID AND Status = 3";
            return await connection.ExecuteAsync(sql, new { orderID }) > 0;
        }
        public async Task<int> GetCartOrderIDAsync(int customerID)
        {
            using var connection = GetConnection();
            var sql = "SELECT TOP 1 OrderID FROM Orders WHERE CustomerID = @customerID AND Status = -5";
            return await connection.ExecuteScalarAsync<int>(sql, new { customerID });
        }
        public async Task<List<OrderViewInfo>> ListByCustomerAsync(int customerID)
        {
            using var connection = GetConnection();
            // Lấy danh sách đơn hàng của khách, sắp xếp từ mới nhất đến cũ nhất
            var sql = @"
                SELECT o.OrderID, 
                       o.OrderTime, 
                       o.DeliveryProvince, 
                       o.DeliveryAddress, 
                       o.Status,
                       c.CustomerName,
                       c.Phone as CustomerPhone,
                       e.FullName as EmployeeName,
                       ISNULL((SELECT SUM(Quantity * SalePrice) 
                               FROM OrderDetails 
                               WHERE OrderID = o.OrderID), 0) as SumOfPrice
                FROM Orders as o
                LEFT JOIN Customers as c ON o.CustomerID = c.CustomerID
                LEFT JOIN Employees as e ON o.EmployeeID = e.EmployeeID
                WHERE o.CustomerID = @customerID AND o.Status != -5 -- Bỏ qua đơn hàng đang trong giỏ (-5)
                ORDER BY o.OrderTime DESC";

            var data = await connection.QueryAsync<OrderViewInfo>(sql, new { customerID });
            return data.ToList();
        }

    }
}