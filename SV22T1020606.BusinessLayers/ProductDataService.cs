using SV22T1020606.DataLayers.Interfaces;
using SV22T1020606.DataLayers.SQLServer;
using SV22T1020606.Models.Catalog;
using SV22T1020606.Models.Common;

namespace SV22T1020606.BusinessLayers
{
    public static class ProductDataService
    {
        private static readonly IProductRepository productDB;

        static ProductDataService()
        {
            productDB = new ProductRepository(Configuration.ConnectionString);
        }

        public static async Task<PagedResult<Product>> ListProductsAsync(ProductSearchInput input)
        {
            return await productDB.ListAsync(input);
        }

        public static async Task<Product?> GetProductAsync(int productID) => await productDB.GetAsync(productID);
        public static async Task<int> AddProductAsync(Product data) => await productDB.AddAsync(data);
        public static async Task<bool> UpdateProductAsync(Product data) => await productDB.UpdateAsync(data);
        public static async Task<bool> DeleteProductAsync(int productID) => await productDB.DeleteAsync(productID);

        public static async Task<List<ProductPhoto>> ListPhotosAsync(int productID) => await productDB.ListPhotosAsync(productID);
        public static async Task<List<ProductAttribute>> ListAttributesAsync(int productID) => await productDB.ListAttributesAsync(productID);
    }
}