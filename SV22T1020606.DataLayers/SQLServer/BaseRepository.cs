using Dapper;
using Microsoft.Data.SqlClient;
using SV22T1020606.Models.Security;

namespace SV22T1020606.DataLayers.SQLServer
{
    /// <summary>
    /// Lớp cơ sở cho các lớp cài đặt các phép xử lý dữ liệu
    /// trên CSDL SQL Server
    /// </summary>
    public abstract class BaseRepository
    {
        protected string _connectionString;
        /// <summary>
        /// Ctor
        /// </summary>
        /// <param name="connectionString"></param>
        public BaseRepository(string connectionString)
        {
            _connectionString  = connectionString;
        }
        public async Task<UserAccount?> Authorize(string userName, string password)
        {
            using var connection = GetConnection();
            return await connection.QueryFirstOrDefaultAsync<UserAccount>(
                "SELECT * FROM Customers WHERE Email=@userName AND Password=@password",
                new { userName, password });
        }

        /// <summary>
        /// Lấy đối tượng kết nối đến CSDLss
        /// </summary>
        /// <returns></returns>
        protected SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }
    }
}
