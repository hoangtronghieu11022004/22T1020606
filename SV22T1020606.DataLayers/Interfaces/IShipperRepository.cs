using SV22T1020606.Models.Partner;
using SV22T1020606.Models.Common;

namespace SV22T1020606.DataLayers.Interfaces
{
    public interface IShipperRepository : IGenericRepository<Shipper>
    {
        /// <summary>
        /// Kiểm tra xem số điện thoại đã được sử dụng bởi người giao hàng khác chưa
        /// </summary>
        Task<bool> ValidatePhoneAsync(string phone, int id = 0);
    }
}