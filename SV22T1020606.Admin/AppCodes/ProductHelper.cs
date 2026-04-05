namespace SV22T1020606.Admin
{
    public static class ProductHelper
    {
        /// <summary>
        /// Lấy danh sách ảnh của sản phẩm
        /// </summary>
        public static List<SV22T1020606.Models.Catalog.ProductPhoto> GetPhotos(int productId)
        {
            // Thêm .GetAwaiter().GetResult() để lấy kết quả từ hàm Async
            return SV22T1020606.BusinessLayers.CatalogDataService.ListPhotosAsync(productId).GetAwaiter().GetResult();
        }

        public static List<SV22T1020606.Models.Catalog.ProductAttribute> GetAttributes(int productId)
        {
            return SV22T1020606.BusinessLayers.CatalogDataService.ListAttributesAsync(productId).GetAwaiter().GetResult();
        }
    }
}