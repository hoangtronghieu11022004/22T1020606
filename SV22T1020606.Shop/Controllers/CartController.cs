using Microsoft.AspNetCore.Mvc;
using SV22T1020606.BusinessLayers;
using SV22T1020606.Models.Sales;

namespace SV22T1020606.Shop.Controllers
{
    public class CartController : Controller
    {
        private const int CART_STATUS = (int)OrderStatusEnum.ShoppingBasket;

        public async Task<IActionResult> Index()
        {
            int customerID = GetCurrentCustomerID();
            if (customerID <= 0) return RedirectToAction("Login", "Account");

            int orderId = await GetOrCreateCartOrderAsync(customerID);
            var model = await SalesDataService.ListDetailsAsync(orderId);
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> GetCount()
        {
            int customerID = GetCurrentCustomerID();
            if (customerID <= 0) return Json(new { count = 0 });

            int orderId = await GetOrCreateCartOrderAsync(customerID);
            var details = await SalesDataService.ListDetailsAsync(orderId);
            int count = details?.Sum(d => d.Quantity) ?? 0;
            return Json(new { count });
        }

        [HttpPost]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> Add(int productId, int quantity, string buyNow = "false")
        {
            int customerID = GetCurrentCustomerID();
            if (customerID <= 0)
                return Json(new { ok = false, message = "Vui lòng đăng nhập.", requireLogin = true });

            if (quantity <= 0) quantity = 1;

            var product = await CatalogDataService.GetProductAsync(productId);
            if (product == null)
                return Json(new { ok = false, message = "Sản phẩm không tồn tại." });

            int orderId = await GetOrCreateCartOrderAsync(customerID);

            var existingItem = await SalesDataService.GetDetailAsync(orderId, productId);
            if (existingItem != null)
            {
                await SalesDataService.UpdateDetailAsync(new OrderDetail
                {
                    OrderID = orderId,
                    ProductID = productId,
                    Quantity = existingItem.Quantity + quantity,
                    SalePrice = product.Price
                });
            }
            else
            {
                await SalesDataService.AddDetailAsync(new OrderDetail
                {
                    OrderID = orderId,
                    ProductID = productId,
                    Quantity = quantity,
                    SalePrice = product.Price
                });
            }

            var details = await SalesDataService.ListDetailsAsync(orderId);
            int cartCount = details?.Sum(d => d.Quantity) ?? 0;

            return Json(new
            {
                ok = true,
                buyNow = buyNow == "true",
                cartCount = cartCount              
            });
        }

        [HttpPost]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> UpdateQuantity(int productId, int quantity)
        {
            int customerID = GetCurrentCustomerID();
            if (customerID <= 0) return Json(new { ok = false });

            int orderId = await GetOrCreateCartOrderAsync(customerID);

            if (quantity <= 0)
            {
                await SalesDataService.DeleteDetailAsync(orderId, productId);
            }
            else
            {
                var product = await CatalogDataService.GetProductAsync(productId);
                if (product == null) return Json(new { ok = false });

                await SalesDataService.SaveDetailAsync(new OrderDetail
                {
                    OrderID = orderId,
                    ProductID = productId,
                    Quantity = quantity,
                    SalePrice = product.Price
                });
            }

            var details = await SalesDataService.ListDetailsAsync(orderId);
            var item = details.FirstOrDefault(d => d.ProductID == productId);

            return Json(new
            {
                ok = true,
                newSubTotal = item != null ? (item.Quantity * item.SalePrice).ToString("N0") : "0",
                cartTotal = details.Sum(d => d.Quantity * d.SalePrice).ToString("N0")
            });
        }

        private int GetCurrentCustomerID()
        {
            var claim = User.Claims.FirstOrDefault(c => c.Type == nameof(Helper.WebUserData.UserId));
            return (claim != null && int.TryParse(claim.Value, out int id)) ? id : 0;
        }

        private async Task<int> GetOrCreateCartOrderAsync(int customerID)
        {
            int orderId = await SalesDataService.GetCartOrderIDAsync(customerID);
            if (orderId > 0) return orderId;

            return await SalesDataService.AddOrderAsync(
                customerID,
                "Chưa xác định",
                "Chưa xác định",
                (OrderStatusEnum)CART_STATUS);
        }
        [HttpGet]
        public IActionResult DeleteCartItem(int productId)
        {
            ViewBag.ProductID = productId;
            return PartialView();
        }

        [HttpPost]
        public async Task<IActionResult> DeleteCartItemConfirm(int productId)
        {
            int customerID = GetCurrentCustomerID();
            int orderId = await GetOrCreateCartOrderAsync(customerID);

            await SalesDataService.DeleteDetailAsync(orderId, productId);

            return Json(new { success = true });
        }


        [HttpGet]
        public IActionResult DeleteCart()
        {
            return PartialView();
        }


        [HttpPost]
        public async Task<IActionResult> DeleteCartConfirm()
        {
            int customerID = GetCurrentCustomerID();
            int orderId = await GetOrCreateCartOrderAsync(customerID);

            var items = await SalesDataService.ListDetailsAsync(orderId);

            foreach (var item in items)
            {
                await SalesDataService.DeleteDetailAsync(orderId, item.ProductID);
            }

            return Json(new { success = true });
        }
    }
}
