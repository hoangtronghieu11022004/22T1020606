using Dapper;
using SV22T1020606.DataLayers.Interfaces;
using SV22T1020606.Models.DataDictionary;

namespace SV22T1020606.DataLayers.SQLServer
{
    // SỬA TẠI ĐÂY: Thêm IProvinceRepository vào danh sách kế thừa
    public class ProvinceRepository : BaseRepository, IProvinceRepository
    {
        public ProvinceRepository(string connectionString) : base(connectionString) { }

        public async Task<List<Province>> ListAsync()
        {
            using var connection = GetConnection();
            var sql = "SELECT * FROM Provinces ORDER BY ProvinceName";
            return (await connection.QueryAsync<Province>(sql)).ToList();
        }

        // Nếu IProvinceRepository hoặc IDataDictionaryRepository yêu cầu thêm các hàm khác 
        // (Add, Update, Get, Delete...), bạn phải bổ sung chúng vào đây để không bị lỗi Build.
    }
}