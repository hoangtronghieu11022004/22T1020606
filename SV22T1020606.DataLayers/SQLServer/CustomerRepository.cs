using Dapper;
using SV22T1020606.DataLayers.Interfaces;
using SV22T1020606.Models.Common;
using SV22T1020606.Models.Partner;

namespace SV22T1020606.DataLayers.SQLServer
{
    public class CustomerRepository : BaseRepository, ICustomerRepository
    {
        public CustomerRepository(string connectionString) : base(connectionString) { }

        public async Task<PagedResult<Customer>> ListAsync(PaginationSearchInput input)
        {
            using var connection = GetConnection();
            var parameters = new DynamicParameters();
            parameters.Add("@searchValue", $"%{input.SearchValue}%");
            parameters.Add("@pageSize", input.PageSize);
            parameters.Add("@offset", input.Offset);

            var sql = @"SELECT COUNT(*) FROM Customers 
                        WHERE CustomerName LIKE @searchValue OR ContactName LIKE @searchValue;

                        SELECT CustomerID, CustomerName, ContactName, Province, Address, Phone, Email, IsLocked
                        FROM Customers
                        WHERE CustomerName LIKE @searchValue OR ContactName LIKE @searchValue
                        ORDER BY CustomerName
                        OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY;";

            using var multi = await connection.QueryMultipleAsync(sql, parameters);
            int rowCount = await multi.ReadFirstAsync<int>();
            var data = (await multi.ReadAsync<Customer>()).ToList();

            return new PagedResult<Customer>
            {
                Page = input.Page,
                PageSize = input.PageSize,
                RowCount = rowCount,
                DataItems = data // Đã đổi thành DataItems theo đúng file PagedResult bạn gửi
            };
        }

        public async Task<Customer?> GetAsync(int id)
        {
            using var connection = GetConnection();
            var sql = "SELECT * FROM Customers WHERE CustomerID = @id";
            return await connection.QueryFirstOrDefaultAsync<Customer>(sql, new { id });
        }

        public async Task<int> AddAsync(Customer data)
        {
            using var connection = GetConnection();
            var sql = @"INSERT INTO Customers (CustomerName, ContactName, Province, Address, Phone, Email, Password, IsLocked)
                        VALUES (@CustomerName, @ContactName, @Province, @Address, @Phone, @Email, '', @IsLocked);
                        SELECT CAST(SCOPE_IDENTITY() AS int);";
            return await connection.ExecuteScalarAsync<int>(sql, data);
        }

        public async Task<bool> UpdateAsync(Customer data)
        {
            using var connection = GetConnection();
            var sql = @"UPDATE Customers SET CustomerName = @CustomerName, ContactName = @ContactName, Province = @Province, 
                        Address = @Address, Phone = @Phone, Email = @Email, IsLocked = @IsLocked
                        WHERE CustomerID = @CustomerID";
            int rows = await connection.ExecuteAsync(sql, data);
            return rows > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var connection = GetConnection();
            var sql = "DELETE FROM Customers WHERE CustomerID = @id";
            int rows = await connection.ExecuteAsync(sql, new { id });
            return rows > 0;
        }

        public async Task<bool> IsUsedAsync(int id)
        {
            using var connection = GetConnection();
            var sql = "SELECT COUNT(*) FROM Orders WHERE CustomerID = @id";
            int count = await connection.ExecuteScalarAsync<int>(sql, new { id });
            return count > 0;
        }

        public async Task<bool> ValidateEmailAsync(string email, int id = 0)
        {
            using var connection = GetConnection();
            var sql = "SELECT COUNT(*) FROM Customers WHERE Email = @email AND CustomerID <> @id";
            int count = await connection.ExecuteScalarAsync<int>(sql, new { email, id });
            return count > 0;
        }
    }
}