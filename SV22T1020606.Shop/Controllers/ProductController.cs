using Microsoft.AspNetCore.Mvc;
using SV22T1020606.BusinessLayers;
using SV22T1020606.Models.Catalog;
using SV22T1020606.Models.Common;

namespace SV22T1020606.Shop.Controllers
{
    public class ProductController : Controller
    {
        private const int PAGESIZE = 12;
        private const string SEARCH_PRODUCT = "ShopProductSearch";

        public async Task<IActionResult> Index()
        {
            var input = SV22T1020606.Shop.Helper.ApplicationContext.GetSessionData<ProductSearchInput>(SEARCH_PRODUCT)
                        ?? new ProductSearchInput { Page = 1, PageSize = PAGESIZE };

            var catInput = new PaginationSearchInput { Page = 1, PageSize = 1000 };
            ViewBag.Categories = (await CatalogDataService.ListCategoriesAsync(catInput)).DataItems;

            return View(input);
        }

        public async Task<IActionResult> Search(ProductSearchInput input, string priceRange = "")
        {
            if (!string.IsNullOrEmpty(priceRange))
            {
                var prices = priceRange.Split('-');
                input.MinPrice = decimal.TryParse(prices[0], out decimal min) ? min : 0;
                input.MaxPrice = decimal.TryParse(prices[1], out decimal max) ? max : 0;
            }

            if (input.PageSize <= 0) input.PageSize = PAGESIZE;
            if (input.Page <= 0) input.Page = 1;

            var result = await CatalogDataService.ListProductsAsync(input);
            SV22T1020606.Shop.Helper.ApplicationContext.SetSessionData(SEARCH_PRODUCT, input);
            return PartialView("Search", result);
        }

        public async Task<IActionResult> Detail(int id = 0)
        {
            if (id <= 0) return RedirectToAction("Index");

            var product = await CatalogDataService.GetProductAsync(id);
            if (product == null) return RedirectToAction("Index");

            ViewBag.Photos = await CatalogDataService.ListPhotosAsync(id) ?? new List<ProductPhoto>();
            ViewBag.Attributes = await CatalogDataService.ListAttributesAsync(id) ?? new List<ProductAttribute>();

            var relatedInput = new ProductSearchInput()
            {
                CategoryID = product.CategoryID ?? 0 ,
                PageSize = 4, 
                Page = 1,
                SearchValue = ""
            };
            var relatedResult = await CatalogDataService.ListProductsAsync(relatedInput);
            ViewBag.RelatedProducts = relatedResult.DataItems.Where(p => p.ProductID != id).ToList();

            return View(product);
        }
    }
}