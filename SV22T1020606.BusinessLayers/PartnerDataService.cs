using SV22T1020606.BusinessLayers;
using SV22T1020606.DataLayers.Interfaces;
using SV22T1020606.DataLayers.SQLServer;
using SV22T1020606.Models.Common;
using SV22T1020606.Models.Partner;

/// <summary>
/// Cung cấp các chức năng xử lý dữ liệu liên quan đến các đối tác của hệ thống
/// bao gồm: nhà cung cấp (Supplier), khách hàng (Customer) và người giao hàng (Shipper)
/// </summary>
public static class PartnerDataService
{
    private static readonly ISupplierRepository supplierDB; 
    private static readonly ICustomerRepository customerDB;
    private static readonly IShipperRepository shipperDB;
    private static readonly IUserAccountRepository customerAccountDB;

    /// <summary>
    /// Ctor
    /// </summary>
    static PartnerDataService()
    {
        string connectionString = Configuration.ConnectionString;
        supplierDB = new SupplierRepository(connectionString);
        customerDB = new CustomerRepository(connectionString);
        shipperDB = new ShipperRepository(connectionString);
        customerAccountDB = new CustomerAccountRepository(connectionString);
    }

    #region Supplier

    /// <summary>
    /// Tìm kiếm và lấy danh sách nhà cung cấp dưới dạng phân trang.
    /// </summary>
    public static async Task<PagedResult<Supplier>> ListSuppliersAsync(PaginationSearchInput input)
    {
        return await supplierDB.ListAsync(input);
    }

    /// <summary>
    /// Lấy thông tin chi tiết của một nhà cung cấp dựa vào mã nhà cung cấp.
    /// </summary>
    public static async Task<Supplier?> GetSupplierAsync(int supplierID)
    {
        return await supplierDB.GetAsync(supplierID);
    }

    /// <summary>
    /// Bổ sung một nhà cung cấp mới vào hệ thống.
    /// </summary>
    public static async Task<int> AddSupplierAsync(Supplier data)
    {
        //todo
        return await supplierDB.AddAsync(data);
    }

    /// <summary>
    /// Cập nhật thông tin của một nhà cung cấp.
    /// </summary>
    public static async Task<bool> UpdateSupplierAsync(Supplier data)
    {
        return await supplierDB.UpdateAsync(data);
    }

    /// <summary>
    /// Xóa một nhà cung cấp dựa vào mã nhà cung cấp.
    /// </summary>
    public static async Task<bool> DeleteSupplierAsync(int supplierID)
    {
        if (await supplierDB.IsUsedAsync(supplierID))
            return false;

        return await supplierDB.DeleteAsync(supplierID);
    }

    /// <summary>
    /// Kiểm tra xem một nhà cung cấp có đang được sử dụng trong dữ liệu hay không.
    /// </summary>
    public static async Task<bool> IsUsedSupplierAsync(int supplierID)
    {
        return await supplierDB.IsUsedAsync(supplierID);
    }

    /// <summary>
    /// Kiểm tra xem email của nhà cung cấp có bị trùng không.
    /// </summary>
    public static async Task<bool> ValidateSupplierEmailAsync(string email, int supplierID = 0)
    {
        return await supplierDB.ValidateEmailAsync(email, supplierID);
    }

    #endregion

    #region Customer

    /// <summary>
    /// Tìm kiếm và lấy danh sách khách hàng dưới dạng phân trang.
    /// </summary>
    public static async Task<PagedResult<Customer>> ListCustomersAsync(PaginationSearchInput input)
    {
        return await customerDB.ListAsync(input);
    }

    /// <summary>
    /// Lấy thông tin chi tiết của một khách hàng dựa vào mã khách hàng.
    /// </summary>
    public static async Task<Customer?> GetCustomerAsync(int customerID)
    {
        return await customerDB.GetAsync(customerID);
    }

    /// <summary>
    /// Bổ sung một khách hàng mới vào hệ thống.
    /// </summary>
    public static async Task<int> AddCustomerAsync(Customer data)
    {
        return await customerDB.AddAsync(data);
    }

    /// <summary>
    /// Cập nhật thông tin của một khách hàng.
    /// </summary>
    public static async Task<bool> UpdateCustomerAsync(Customer data)
    {
        return await customerDB.UpdateAsync(data);
    }

    /// <summary>
    /// Xóa một khách hàng dựa vào mã khách hàng.
    /// </summary>
    public static async Task<bool> DeleteCustomerAsync(int customerID)
    {
        if (await customerDB.IsUsedAsync(customerID))
            return false;

        return await customerDB.DeleteAsync(customerID);
    }

    /// <summary>
    /// Kiểm tra xem một khách hàng có đang được sử dụng trong dữ liệu hay không.
    /// </summary>
    public static async Task<bool> IsUsedCustomerAsync(int customerID)
    {
        return await customerDB.IsUsedAsync(customerID);
    }

    /// <summary>
    /// Kiểm tra xem email của khách hàng có bị trùng không.
    /// </summary>
    public static async Task<bool> ValidatelCustomerEmailAsync(string email, int customerID = 0)
    {
        return await customerDB.ValidateEmailAsync(email, customerID);
    }

    #endregion

    #region Shipper

    /// <summary>
    /// Tìm kiếm và lấy danh sách người giao hàng dưới dạng phân trang.
    /// </summary>
    public static async Task<PagedResult<Shipper>> ListShippersAsync(PaginationSearchInput input)
    {
        return await shipperDB.ListAsync(input);
    }

    /// <summary>
    /// Lấy thông tin chi tiết của một người giao hàng dựa vào mã người giao hàng.
    /// </summary>
    public static async Task<Shipper?> GetShipperAsync(int shipperID)
    {
        return await shipperDB.GetAsync(shipperID);
    }

    /// <summary>
    /// Bổ sung một người giao hàng mới vào hệ thống.
    /// </summary>
    public static async Task<int> AddShipperAsync(Shipper data)
    {
        return await shipperDB.AddAsync(data);
    }

    /// <summary>
    /// Cập nhật thông tin của một người giao hàng.
    /// </summary>
    public static async Task<bool> UpdateShipperAsync(Shipper data)
    {
        return await shipperDB.UpdateAsync(data);
    }

    /// <summary>
    /// Xóa một người giao hàng dựa vào mã người giao hàng.
    /// </summary>
    public static async Task<bool> DeleteShipperAsync(int shipperID)
    {
        if (await shipperDB.IsUsedAsync(shipperID))
            return false;

        return await shipperDB.DeleteAsync(shipperID);
    }

    /// <summary>
    /// Kiểm tra xem một người giao hàng có đang được sử dụng trong dữ liệu hay không.
    /// </summary>
    public static async Task<bool> IsUsedShipperAsync(int shipperID)
    {
        return await shipperDB.IsUsedAsync(shipperID);
    }
    public static async Task<bool> ValidateShipperPhoneAsync(string phone, int id = 0)
    {
        return await shipperDB.ValidatePhoneAsync(phone, id);
    }
    /// <summary>
    /// Đổi mật khẩu khách hàng (Gọi từ Controller)
    /// </summary>
    public static async Task<bool> ChangeCustomerPasswordAsync(string email, string newPassword)
    {
        return await customerAccountDB.ChangePasswordAsync(email, newPassword,"");
    }
    #endregion
}