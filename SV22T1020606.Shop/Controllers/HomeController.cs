using Microsoft.AspNetCore.Mvc;
using SV22T1020606.BusinessLayers;
using SV22T1020606.Models.Common; 
using SV22T1020606.Models.Catalog; 

namespace SV22T1020606.Shop.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            var categories = CatalogDataService.ListCategories("");
            ViewBag.Categories = categories;

            var input = new ProductSearchInput
            {
                Page = 1,
                PageSize = 12,
                SearchValue = ""
            };
            return View(input);
        }

        public async Task<IActionResult> Search(ProductSearchInput input)
        {
            var result = await CatalogDataService.ListProductsAsync(input);

            return View(result);
        }
    }
}