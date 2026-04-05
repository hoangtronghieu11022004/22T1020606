using SV22T1020606.Models.Common;

namespace SV22T1020606.DataLayers.Interfaces
{
    /// <summary>
    /// Định nghĩa các phép xử lý dữ liệu đơn giản trên một
    /// kiểu dữ liệu T nào đó (T là một Entity/DomainModel nào đó)
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public interface IGenericRepository<T> where T : class
    {
        /// <summary>
        /// Truy vấn, tìm kiếm dữ liệu và trả về kết quả dưới dạng được phân trang
        /// </summary>
        Task<PagedResult<T>> ListAsync(PaginationSearchInput input);

        /// <summary>
        /// Lấy dữ liệu của một bản ghi có mã là id
        /// </summary>
        Task<T?> GetAsync(int id);

        /// <summary>
        /// Bổ sung một bản ghi vào bảng trong CSDL
        /// </summary>
        Task<int> AddAsync(T data);

        /// <summary>
        /// Cập nhật một bản ghi trong bảng của CSDL
        /// </summary>
        Task<bool> UpdateAsync(T data);

        /// <summary>
        /// Xóa bản ghi có mã là id
        /// </summary>
        Task<bool> DeleteAsync(int id);

        /// <summary>
        /// Kiểm tra xem một bản ghi có mã là id có dữ liệu liên quan hay không?
        /// </summary>
        Task<bool> IsUsedAsync(int id); // Đã thêm Async vào đây để khớp với Repository
    }
}