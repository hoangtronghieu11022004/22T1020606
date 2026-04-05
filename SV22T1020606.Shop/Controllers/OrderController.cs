using Microsoft.AspNetCore.Mvc;
using SV22T1020606.BusinessLayers;
using SV22T1020606.Models.Sales;
using SV22T1020606.Shop.Helper;
using System.Security.Claims;

namespace SV22T1020606.Shop.Controllers
{
    public class OrderController : Controller
    {
        
        private int GetCurrentCustomerID()
        {
            var claim = User.Claims.FirstOrDefault(c => c.Type == "UserId");
            return (claim != null && int.TryParse(claim.Value, out int id)) ? id : 0;
        }


        [HttpGet]
        public async Task<IActionResult> Checkout()
        {
            int customerID = GetCurrentCustomerID();
            if (customerID <= 0) return RedirectToAction("Login", "Account");


            int orderId = await SalesDataService.GetCartOrderIDAsync(customerID);
            if (orderId <= 0) return RedirectToAction("Index", "Cart"); 

            var cartItems = await SalesDataService.ListDetailsAsync(orderId);


            if (cartItems == null || !cartItems.Any())
                return RedirectToAction("Index", "Cart");


            ViewBag.Provinces = await DictionaryDataService.ListProvincesAsync();

            ViewBag.CartItems = cartItems;
            ViewBag.CartTotal = cartItems.Sum(x => x.Quantity * x.SalePrice);


            var customerName = User.Claims.FirstOrDefault(c => c.Type == nameof(WebUserData.DisplayName))?.Value ?? "";

            var model = new Order
            {
                CustomerName = customerName,

                Phone = ""
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Checkout(Order data)
        {
            int customerID = GetCurrentCustomerID();
            if (customerID <= 0)
                return Json(new { success = false, message = "Vui lòng đăng nhập!" });

            int orderId = await SalesDataService.GetCartOrderIDAsync(customerID);
            if (orderId <= 0)
                return Json(new { success = false, message = "Không tìm thấy giỏ hàng!" });

            var cartItems = await SalesDataService.ListDetailsAsync(orderId);
            if (cartItems == null || !cartItems.Any())
                return Json(new { success = false, message = "Giỏ hàng của bạn đang trống!" });

            var order = await SalesDataService.GetOrderAsync(orderId);
            if (order != null)
            {

                order.CustomerName = data.CustomerName;
                order.Phone = data.Phone;
                order.DeliveryProvince = data.DeliveryProvince;
                order.DeliveryAddress = data.DeliveryAddress;
                order.Status = OrderStatusEnum.New;
                order.OrderTime = DateTime.Now; 


                bool isSuccess = await SalesDataService.UpdateOrderAsync(order);

                if (isSuccess)
                {
                    return Json(new { success = true, orderId = order.OrderID });
                }
            }

            return Json(new { success = false, message = "Có lỗi xảy ra khi lưu đơn hàng." });
        }
        [HttpGet]
        public IActionResult OrderSuccess(int orderId)
        {
            ViewBag.OrderId = orderId;
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> OrderHistory()
        {
            int customerID = GetCurrentCustomerID();
            if (customerID <= 0) return RedirectToAction("Login", "Account");

            var data = await SalesDataService.ListOrdersByCustomerAsync(customerID);

            var firstPhotos = new Dictionary<int, string>();
            var totalAmounts = new Dictionary<int, decimal>(); 

            if (data != null)
            {
                foreach (var order in data)
                {
                    var details = await SalesDataService.ListDetailsAsync(order.OrderID);


                    var firstProduct = details?.FirstOrDefault();
                    firstPhotos.Add(order.OrderID, firstProduct?.Photo ?? "");

                    decimal total = details?.Sum(d => d.Quantity * d.SalePrice) ?? 0;
                    totalAmounts.Add(order.OrderID, total);
                }
            }

            ViewBag.FirstPhotos = firstPhotos;
            ViewBag.TotalAmounts = totalAmounts; 

            return View(data);
        }
        [HttpGet]
        public async Task<IActionResult> Detail(int id = 0)
        {
            if (id <= 0)
            {
                return RedirectToAction("OrderHistory"); 
            }
            var order = await SalesDataService.GetOrderAsync(id);
            if (order == null)
            {
                return RedirectToAction("OrderHistory"); 
            }

            var details = await SalesDataService.ListDetailsAsync(id);

            ViewBag.OrderDetails = details;
            return View(order);
        }

        [HttpPost]
        public async Task<IActionResult> ReOrder(int id)
        {
            int customerID = GetCurrentCustomerID();
            if (customerID <= 0)
                return RedirectToAction("Login", "Account");


            var oldOrderDetails = await SalesDataService.ListDetailsAsync(id);
            if (oldOrderDetails == null || !oldOrderDetails.Any())
                return RedirectToAction("OrderHistory");

           
            int cartOrderID = await SalesDataService.GetCartOrderIDAsync(customerID);

           
            if (cartOrderID <= 0)
            {
                cartOrderID = await SalesDataService.AddOrderAsync(
                    customerID,
                    "",
                    "",
                    OrderStatusEnum.ShoppingBasket
                );
            }


            foreach (var item in oldOrderDetails)
            {
                var detail = new OrderDetail()
                {
                    OrderID = cartOrderID,
                    ProductID = item.ProductID,
                    Quantity = item.Quantity,
                    SalePrice = item.SalePrice
                };

                await SalesDataService.SaveDetailAsync(detail);
            }

            return RedirectToAction("Index", "Cart");
        }
        [HttpGet]
        public IActionResult CancelOrder(int id)
        {
            ViewBag.OrderID = id;
            return PartialView();
        }

        [HttpPost]
        public async Task<IActionResult> CancelOrderConfirm(int id)
        {
            await SalesDataService.CancelOrderAsync(id);
            return Json(new { success = true });
        }
    }
}