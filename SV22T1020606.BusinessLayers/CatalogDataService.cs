using SV22T1020606.DataLayers.Interfaces;
using SV22T1020606.DataLayers.SQLServer;
using SV22T1020606.Models.Catalog;
using SV22T1020606.Models.Common;

namespace SV22T1020606.BusinessLayers
{
    public static class CatalogDataService
    {
        private static readonly IProductRepository productDB;
        private static readonly IGenericRepository<Category> categoryDB;

        static CatalogDataService()
        {
            string connectionString = Configuration.ConnectionString;
            productDB = new ProductRepository(connectionString);
            categoryDB = new CategoryRepository(connectionString);
        }

        public static async Task<PagedResult<Category>> ListCategoriesAsync(PaginationSearchInput input) => await categoryDB.ListAsync(input);
        public static async Task<Category?> GetCategoryAsync(int id) => await categoryDB.GetAsync(id);
        public static async Task<int> AddCategoryAsync(Category data) => await categoryDB.AddAsync(data);
        public static async Task<bool> UpdateCategoryAsync(Category data) => await categoryDB.UpdateAsync(data);
        public static async Task<bool> DeleteCategoryAsync(int id) => await categoryDB.DeleteAsync(id);
        public static async Task<bool> IsUsedCategoryAsync(int id) => await categoryDB.IsUsedAsync(id);

        public static List<Category> ListCategories(string searchValue = "")
        {
            var input = new PaginationSearchInput()
            {
                Page = 1,
                PageSize = 1000, 
                SearchValue = searchValue ?? ""
            };
            return categoryDB.ListAsync(input).GetAwaiter().GetResult().DataItems;
        }


        public static async Task<PagedResult<Product>> ListProductsAsync(ProductSearchInput input) => await productDB.ListAsync(input);
        public static async Task<Product?> GetProductAsync(int id) => await productDB.GetAsync(id);
        public static async Task<int> AddProductAsync(Product data) => await productDB.AddAsync(data);
        public static async Task<bool> UpdateProductAsync(Product data) => await productDB.UpdateAsync(data);
        public static async Task<bool> DeleteProductAsync(int id) => await productDB.DeleteAsync(id);
        public static async Task<bool> IsUsedProductAsync(int id) => await productDB.IsUsedAsync(id);


        public static async Task<List<ProductPhoto>> ListPhotosAsync(int id) => await productDB.ListPhotosAsync(id);
        public static async Task<ProductPhoto?> GetPhotoAsync(long id) => await productDB.GetPhotoAsync(id);
        public static async Task<long> AddPhotoAsync(ProductPhoto data) => await productDB.AddPhotoAsync(data);
        public static async Task<bool> UpdatePhotoAsync(ProductPhoto data) => await productDB.UpdatePhotoAsync(data);
        public static async Task<bool> DeletePhotoAsync(long id) => await productDB.DeletePhotoAsync(id);

        public static async Task<List<ProductAttribute>> ListAttributesAsync(int id) => await productDB.ListAttributesAsync(id);
        public static async Task<ProductAttribute?> GetAttributeAsync(long id) => await productDB.GetAttributeAsync(id);
        public static async Task<long> AddAttributeAsync(ProductAttribute data) => await productDB.AddAttributeAsync(data);
        public static async Task<bool> UpdateAttributeAsync(ProductAttribute data) => await productDB.UpdateAttributeAsync(data);
        public static async Task<bool> DeleteAttributeAsync(long id) => await productDB.DeleteAttributeAsync(id);


    }
}