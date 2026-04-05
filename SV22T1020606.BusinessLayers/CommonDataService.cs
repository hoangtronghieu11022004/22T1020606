using SV22T1020606.DataLayers.Interfaces;
using SV22T1020606.DataLayers.SQLServer;
using SV22T1020606.Models.Common;
using SV22T1020606.Models.Partner;

namespace SV22T1020606.BusinessLayers
{
    public static class CommonDataService
    {
        private static readonly IGenericRepository<Customer> customerDB;
        private static readonly IGenericRepository<Supplier> supplierDB;
        private static readonly IGenericRepository<Shipper> shipperDB;

        static CommonDataService()
        {
            string connectionString = Configuration.ConnectionString;
            customerDB = new CustomerRepository(connectionString);
            supplierDB = new SupplierRepository(connectionString);
            shipperDB = new ShipperRepository(connectionString);
        }

        // --- Khách hàng
        public static async Task<PagedResult<Customer>> ListCustomersAsync(PaginationSearchInput input) => await customerDB.ListAsync(input);
        public static async Task<Customer?> GetCustomerAsync(int id) => await customerDB.GetAsync(id);
        public static async Task<int> AddCustomerAsync(Customer data) => await customerDB.AddAsync(data);
        public static async Task<bool> UpdateCustomerAsync(Customer data) => await customerDB.UpdateAsync(data);
        public static async Task<bool> DeleteCustomerAsync(int id) => await customerDB.DeleteAsync(id);
        public static async Task<bool> IsUsedCustomerAsync(int id) => await customerDB.IsUsedAsync(id);

        // --- Nhà cung cấp
        public static async Task<PagedResult<Supplier>> ListSuppliersAsync(PaginationSearchInput input) => await supplierDB.ListAsync(input);
        public static async Task<Supplier?> GetSupplierAsync(int id) => await supplierDB.GetAsync(id);
        public static async Task<int> AddSupplierAsync(Supplier data) => await supplierDB.AddAsync(data);
        public static async Task<bool> UpdateSupplierAsync(Supplier data) => await supplierDB.UpdateAsync(data);
        public static async Task<bool> DeleteSupplierAsync(int id) => await supplierDB.DeleteAsync(id);
        public static async Task<bool> IsUsedSupplierAsync(int id) => await supplierDB.IsUsedAsync(id);

        // Người giao hàng (Shipper) 
        public static async Task<PagedResult<Shipper>> ListShippersAsync(PaginationSearchInput input) => await shipperDB.ListAsync(input);
        public static async Task<Shipper?> GetShipperAsync(int id) => await shipperDB.GetAsync(id);
        public static async Task<int> AddShipperAsync(Shipper data) => await shipperDB.AddAsync(data);
        public static async Task<bool> UpdateShipperAsync(Shipper data) => await shipperDB.UpdateAsync(data);
        public static async Task<bool> DeleteShipperAsync(int id) => await shipperDB.DeleteAsync(id);
        public static async Task<bool> IsUsedShipperAsync(int id) => await shipperDB.IsUsedAsync(id);

       // Các hàm hỗ trợ lấy danh sách nhanh (Đồng bộ) 
        public static List<Supplier> ListSuppliers(string searchValue = "")
        {
            var input = new PaginationSearchInput() { Page = 1, PageSize = 0, SearchValue = searchValue ?? "" };
            return supplierDB.ListAsync(input).GetAwaiter().GetResult().DataItems;
        }

        public static List<Shipper> ListShippers(string searchValue = "")
        {
            var input = new PaginationSearchInput() { Page = 1, PageSize = 0, SearchValue = searchValue ?? "" };
            return shipperDB.ListAsync(input).GetAwaiter().GetResult().DataItems;
        }
    }
}