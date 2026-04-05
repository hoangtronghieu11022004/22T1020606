using Dapper;
using SV22T1020606.DataLayers.Interfaces;
using SV22T1020606.Models.Catalog;
using SV22T1020606.Models.Common;
using System.Data;

namespace SV22T1020606.DataLayers.SQLServer
{
    public class ProductRepository : BaseRepository, IProductRepository
    {
        public ProductRepository(string connectionString) : base(connectionString) { }

        public async Task<PagedResult<Product>> ListAsync(ProductSearchInput input)
        {
            using var connection = GetConnection();
            var parameters = new
            {
                page = input.Page,
                pageSize = input.PageSize,
                searchValue = $"%{input.SearchValue ?? ""}%",
                categoryID = input.CategoryID,
                supplierID = input.SupplierID,
                minPrice = input.MinPrice,
                maxPrice = input.MaxPrice
            };

            var countSql = @"SELECT COUNT(*) FROM Products 
                             WHERE (@searchValue = '%%' OR ProductName LIKE @searchValue)
                             AND (@categoryID = 0 OR CategoryID = @categoryID)
                             AND (@supplierID = 0 OR SupplierID = @supplierID)
                             AND (Price >= @minPrice)
                             AND (@maxPrice <= 0 OR Price <= @maxPrice)";
            int rowCount = await connection.ExecuteScalarAsync<int>(countSql, parameters);

            // Tìm đoạn này trong ProductRepository.cs và sửa lại phần WHERE ở cuối của listSql
            var listSql = @"SELECT * FROM (
                    SELECT *, ROW_NUMBER() OVER (ORDER BY ProductName) AS RowNumber
                    FROM Products
                    WHERE (@searchValue = '%%' OR ProductName LIKE @searchValue)
                    AND (@categoryID = 0 OR CategoryID = @categoryID)
                    AND (@supplierID = 0 OR SupplierID = @supplierID)
                    AND (Price >= @minPrice)
                    AND (@maxPrice <= 0 OR Price <= @maxPrice)
                ) AS t
                WHERE (@pageSize <= 0) 
                   OR (RowNumber BETWEEN (@page - 1) * @pageSize + 1 AND @page * @pageSize)
                ORDER BY RowNumber";

            var data = await connection.QueryAsync<Product>(listSql, parameters);
            return new PagedResult<Product> { Page = input.Page, PageSize = input.PageSize, RowCount = rowCount, DataItems = data.ToList() };
        }

        public async Task<Product?> GetAsync(int productID)
        {
            using var connection = GetConnection();
            return await connection.QueryFirstOrDefaultAsync<Product>("SELECT * FROM Products WHERE ProductID = @productID", new { productID });
        }

        public async Task<int> AddAsync(Product data)
        {
            using var connection = GetConnection();
            var sql = @"INSERT INTO Products(ProductName, ProductDescription, SupplierID, CategoryID, Unit, Price, Photo, IsSelling)
                        VALUES(@ProductName, @ProductDescription, @SupplierID, @CategoryID, @Unit, @Price, @Photo, @IsSelling);
                        SELECT @@IDENTITY;";
            return await connection.ExecuteScalarAsync<int>(sql, data);
        }

        public async Task<bool> UpdateAsync(Product data)
        {
            using var connection = GetConnection();
            var sql = @"UPDATE Products SET ProductName=@ProductName, ProductDescription=@ProductDescription, SupplierID=@SupplierID, 
                        CategoryID=@CategoryID, Unit=@Unit, Price=@Price, Photo=@Photo, IsSelling=@IsSelling WHERE ProductID=@ProductID";
            return await connection.ExecuteAsync(sql, data) > 0;
        }

        public async Task<bool> DeleteAsync(int productID)
        {
            using var connection = GetConnection();
            await connection.ExecuteAsync("DELETE FROM ProductPhotos WHERE ProductID=@productID", new { productID });
            await connection.ExecuteAsync("DELETE FROM ProductAttributes WHERE ProductID=@productID", new { productID });
            return await connection.ExecuteAsync("DELETE FROM Products WHERE ProductID=@productID", new { productID }) > 0;
        }

        public async Task<bool> IsUsedAsync(int productID)
        {
            using var connection = GetConnection();
            return await connection.ExecuteScalarAsync<bool>("SELECT CASE WHEN EXISTS(SELECT 1 FROM OrderDetails WHERE ProductID=@productID) THEN 1 ELSE 0 END", new { productID });
        }

        // --- PHOTOS ---
        public async Task<List<ProductPhoto>> ListPhotosAsync(int productID)
        {
            using var connection = GetConnection();
            return (await connection.QueryAsync<ProductPhoto>("SELECT * FROM ProductPhotos WHERE ProductID=@productID ORDER BY DisplayOrder", new { productID })).ToList();
        }
        public async Task<ProductPhoto?> GetPhotoAsync(long photoID)
        {
            using var connection = GetConnection();
            return await connection.QueryFirstOrDefaultAsync<ProductPhoto>("SELECT * FROM ProductPhotos WHERE PhotoID=@photoID", new { photoID });
        }
        public async Task<long> AddPhotoAsync(ProductPhoto data)
        {
            using var connection = GetConnection();
            var sql = @"INSERT INTO ProductPhotos(ProductID, Photo, Description, DisplayOrder, IsHidden) VALUES(@ProductID, @Photo, @Description, @DisplayOrder, @IsHidden); SELECT @@IDENTITY;";
            return await connection.ExecuteScalarAsync<long>(sql, data);
        }
        public async Task<bool> UpdatePhotoAsync(ProductPhoto data)
        {
            using var connection = GetConnection();
            var sql = @"UPDATE ProductPhotos SET Photo=@Photo, Description=@Description, DisplayOrder=@DisplayOrder, IsHidden=@IsHidden WHERE PhotoID=@PhotoID";
            return await connection.ExecuteAsync(sql, data) > 0;
        }
        public async Task<bool> DeletePhotoAsync(long photoID)
        {
            using var connection = GetConnection();
            return await connection.ExecuteAsync("DELETE FROM ProductPhotos WHERE PhotoID=@photoID", new { photoID }) > 0;
        }

        // --- ATTRIBUTES ---
        public async Task<List<ProductAttribute>> ListAttributesAsync(int productID)
        {
            using var connection = GetConnection();
            return (await connection.QueryAsync<ProductAttribute>("SELECT * FROM ProductAttributes WHERE ProductID=@productID ORDER BY DisplayOrder", new { productID })).ToList();
        }
        public async Task<ProductAttribute?> GetAttributeAsync(long attributeID)
        {
            using var connection = GetConnection();
            return await connection.QueryFirstOrDefaultAsync<ProductAttribute>("SELECT * FROM ProductAttributes WHERE AttributeID=@attributeID", new { attributeID });
        }
        public async Task<long> AddAttributeAsync(ProductAttribute data)
        {
            using var connection = GetConnection();
            var sql = @"INSERT INTO ProductAttributes(ProductID, AttributeName, AttributeValue, DisplayOrder) VALUES(@ProductID, @AttributeName, @AttributeValue, @DisplayOrder); SELECT @@IDENTITY;";
            return await connection.ExecuteScalarAsync<long>(sql, data);
        }
        public async Task<bool> UpdateAttributeAsync(ProductAttribute data)
        {
            using var connection = GetConnection();
            var sql = @"UPDATE ProductAttributes SET AttributeName=@AttributeName, AttributeValue=@AttributeValue, DisplayOrder=@DisplayOrder WHERE AttributeID=@AttributeID";
            return await connection.ExecuteAsync(sql, data) > 0;
        }
        public async Task<bool> DeleteAttributeAsync(long attributeID)
        {
            using var connection = GetConnection();
            return await connection.ExecuteAsync("DELETE FROM ProductAttributes WHERE AttributeID=@attributeID", new { attributeID }) > 0;
        }

    }
}