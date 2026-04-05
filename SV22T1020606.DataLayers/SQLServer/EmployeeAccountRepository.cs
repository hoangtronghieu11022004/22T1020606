using Dapper;
using Microsoft.Data.SqlClient;
using SV22T1020606.DataLayers.Interfaces;
using SV22T1020606.Models.Security;
using System.Threading.Tasks;

namespace SV22T1020606.DataLayers.SQLServer 
{
    public class EmployeeAccountRepository : BaseRepository, IUserAccountRepository
    {
        public EmployeeAccountRepository(string connectionString) : base(connectionString)
        {
        }

        public async Task<UserAccount?> AuthorizeAsync(string userName, string password)
        {
            using (var connection = GetConnection()) // Dùng GetConnection() từ BaseRepository
            {
                var sql = @"SELECT CAST(EmployeeID AS nvarchar(20)) AS UserId,
                                   Email        AS UserName,
                                   FullName     AS DisplayName,
                                   Email,
                                   ISNULL(Photo, N'') AS Photo,
                                   ISNULL(RoleNames, N'') AS RoleNames
                            FROM   Employees
                            WHERE  Email     = @userName
                              AND  Password  = @password
                              AND  IsWorking = 1";

                return await connection.QueryFirstOrDefaultAsync<UserAccount>(sql, new { userName, password });
            }
        }

        public async Task<bool> ChangePasswordAsync(string userName, string oldPassword, string newPassword)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string sql;
                object parameters;

                if (string.IsNullOrEmpty(oldPassword))
                {
                    // Dành cho Admin đổi mật khẩu nhân viên (Không cần pass cũ)
                    sql = "UPDATE Employees SET Password = @newPassword WHERE Email = @userName";
                    parameters = new { userName, newPassword };
                }
                else
                {
                    // Dành cho Cá nhân tự đổi (Bắt buộc khớp pass cũ)
                    sql = "UPDATE Employees SET Password = @newPassword WHERE Email = @userName AND Password = @oldPassword";
                    parameters = new { userName, oldPassword, newPassword };
                }

                return await connection.ExecuteAsync(sql, parameters) > 0;
            }
        }
    }
}