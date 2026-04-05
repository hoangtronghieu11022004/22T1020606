using SV22T1020606.Models.Catalog;
using SV22T1020606.Models.Common;

namespace SV22T1020606.DataLayers.Interfaces
{
    /// <summary>
    /// Định nghĩa các phép xử lý dữ liệu cho mặt hàng
    /// </summary>
    public interface IProductRepository
    {
        /// <summary>
        /// Tìm kiếm và lấy danh sách mặt hàng dưới dạng phân trang
        /// </summary>
        Task<PagedResult<Product>> ListAsync(ProductSearchInput input);

        /// <summary>
        /// Lấy thông tin 1 mặt hàng
        /// </summary>
        Task<Product?> GetAsync(int productID);

        /// <summary>
        /// Bổ sung mặt hàng
        /// </summary>
        Task<int> AddAsync(Product data);

        /// <summary>
        /// Cập nhật mặt hàng
        /// </summary>
        Task<bool> UpdateAsync(Product data);

        /// <summary>
        /// Xóa mặt hàng
        /// </summary>
        Task<bool> DeleteAsync(int productID);

        /// <summary>
        /// Kiểm tra mặt hàng có dữ liệu liên quan không (Dùng tên này để đồng nhất)
        /// </summary>
        Task<bool> IsUsedAsync(int productID);

        // --- QUẢN LÝ THUỘC TÍNH ---

        Task<List<ProductAttribute>> ListAttributesAsync(int productID);
        Task<ProductAttribute?> GetAttributeAsync(long attributeID);
        Task<long> AddAttributeAsync(ProductAttribute data);
        Task<bool> UpdateAttributeAsync(ProductAttribute data);
        Task<bool> DeleteAttributeAsync(long attributeID);

        // --- QUẢN LÝ ẢNH ---

        Task<List<ProductPhoto>> ListPhotosAsync(int productID); // Đổi ListPhoto thành ListPhotos cho đúng số nhiều
        Task<ProductPhoto?> GetPhotoAsync(long photoID);
        Task<long> AddPhotoAsync(ProductPhoto data);
        Task<bool> UpdatePhotoAsync(ProductPhoto data);
        Task<bool> DeletePhotoAsync(long photoID);
    }
}