using SV22T1020606.Models.Partner;

namespace SV22T1020606.DataLayers.Interfaces
{
    /// <summary>
    /// Định nghĩa các phép xử lý dữ liệu liên quan đến nhà cung cấp (Supplier)
    /// </summary>
    public interface ISupplierRepository : IGenericRepository<Supplier>
    {
        Task<bool> ValidateEmailAsync(string email, int id = 0);
    }
}