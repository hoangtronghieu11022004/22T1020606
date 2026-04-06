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

        #region Category
        public static async Task<PagedResult<Category>> ListCategoriesAsync(PaginationSearchInput input) => await categoryDB.ListAsync(input);
        public static async Task<Category?> GetCategoryAsync(int id) => await categoryDB.GetAsync(id);

        public static async Task<int> AddCategoryAsync(Category data)
        {
            if (string.IsNullOrWhiteSpace(data.CategoryName))
                throw new ArgumentException("Tên loại hàng không được để trống.");
            return await categoryDB.AddAsync(data);
        }

        public static async Task<bool> UpdateCategoryAsync(Category data)
        {
            if (string.IsNullOrWhiteSpace(data.CategoryName))
                throw new ArgumentException("Tên loại hàng không được để trống.");
            return await categoryDB.UpdateAsync(data);
        }

        public static async Task<bool> DeleteCategoryAsync(int id)
        {
            if (await categoryDB.IsUsedAsync(id)) return false;
            return await categoryDB.DeleteAsync(id);
        }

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
        #endregion

        #region Product
        public static async Task<PagedResult<Product>> ListProductsAsync(ProductSearchInput input) => await productDB.ListAsync(input);
        public static async Task<Product?> GetProductAsync(int id) => await productDB.GetAsync(id);

        public static async Task<int> AddProductAsync(Product data)
        {
            if (string.IsNullOrWhiteSpace(data.ProductName))
                throw new ArgumentException("Tên mặt hàng không được để trống.");
            if (string.IsNullOrWhiteSpace(data.Unit))
                throw new ArgumentException("Đơn vị tính không được để trống.");
            if (data.Price < 0)
                throw new ArgumentException("Giá không được âm.");
            return await productDB.AddAsync(data);
        }

        public static async Task<bool> UpdateProductAsync(Product data)
        {
            if (string.IsNullOrWhiteSpace(data.ProductName))
                throw new ArgumentException("Tên mặt hàng không được để trống.");
            if (string.IsNullOrWhiteSpace(data.Unit))
                throw new ArgumentException("Đơn vị tính không được để trống.");
            if (data.Price < 0)
                throw new ArgumentException("Giá không được âm.");
            return await productDB.UpdateAsync(data);
        }

        public static async Task<bool> DeleteProductAsync(int id)
        {
            if (await productDB.IsUsedAsync(id)) return false;
            return await productDB.DeleteAsync(id);
        }

        public static async Task<bool> IsUsedProductAsync(int id) => await productDB.IsUsedAsync(id);
        #endregion

        #region Product Photo
        public static async Task<List<ProductPhoto>> ListPhotosAsync(int id) => await productDB.ListPhotosAsync(id);
        public static async Task<ProductPhoto?> GetPhotoAsync(long id) => await productDB.GetPhotoAsync(id);

        public static async Task<long> AddPhotoAsync(ProductPhoto data)
        {
            if (string.IsNullOrWhiteSpace(data.Photo))
                throw new ArgumentException("Tên file ảnh không được để trống.");
            if (data.DisplayOrder < 0)
                throw new ArgumentException("Thứ tự hiển thị không được âm.");
            return await productDB.AddPhotoAsync(data);
        }

        public static async Task<bool> UpdatePhotoAsync(ProductPhoto data)
        {
            if (string.IsNullOrWhiteSpace(data.Photo))
                throw new ArgumentException("Tên file ảnh không được để trống.");
            if (data.DisplayOrder < 0)
                throw new ArgumentException("Thứ tự hiển thị không được âm.");
            return await productDB.UpdatePhotoAsync(data);
        }

        public static async Task<bool> DeletePhotoAsync(long id) => await productDB.DeletePhotoAsync(id);
        #endregion

        #region Product Attribute
        public static async Task<List<ProductAttribute>> ListAttributesAsync(int id) => await productDB.ListAttributesAsync(id);
        public static async Task<ProductAttribute?> GetAttributeAsync(long id) => await productDB.GetAttributeAsync(id);

        public static async Task<long> AddAttributeAsync(ProductAttribute data)
        {
            if (string.IsNullOrWhiteSpace(data.AttributeName))
                throw new ArgumentException("Tên thuộc tính không được để trống.");
            if (string.IsNullOrWhiteSpace(data.AttributeValue))
                throw new ArgumentException("Giá trị thuộc tính không được để trống.");
            return await productDB.AddAttributeAsync(data);
        }

        public static async Task<bool> UpdateAttributeAsync(ProductAttribute data)
        {
            if (string.IsNullOrWhiteSpace(data.AttributeName))
                throw new ArgumentException("Tên thuộc tính không được để trống.");
            if (string.IsNullOrWhiteSpace(data.AttributeValue))
                throw new ArgumentException("Giá trị thuộc tính không được để trống.");
            return await productDB.UpdateAttributeAsync(data);
        }

        public static async Task<bool> DeleteAttributeAsync(long id) => await productDB.DeleteAttributeAsync(id);
        #endregion
    }
}