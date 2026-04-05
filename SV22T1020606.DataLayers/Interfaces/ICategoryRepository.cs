using SV22T1020606.Models.Catalog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SV22T1020606.DataLayers.Interfaces
{
    /// <summary>
    /// Định nghĩa các phép xử lý dữ liệu liên quan đến loại hàng
    /// </summary>
    public interface ICategoryRepository : IGenericRepository<Category>
    {
        // Kế thừa tất cả các hàm CRUD từ IGenericRepository
    }
}
