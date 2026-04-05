using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SV22T1020606.BusinessLayers
{
    public static class Configuration
    {
        /// <summary>
        /// kHOI tao cau hinhf cho business layer(hamf này phải được gọi trước khi chạy ứng dụng)
        /// </summary>
        private static string _connectionString;
        public static void Initalize(string connectionString)
        {
            _connectionString = connectionString;
            
        }
        /// <summary>
        /// Chuỗi tham số kêt nối đến cơ sở dữ liệu
        /// </summary>
        public static string ConnectionString => _connectionString;
    }
}
