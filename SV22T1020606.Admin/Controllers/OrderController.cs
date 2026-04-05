using Microsoft.AspNetCore.Mvc;
using SV22T1020606.BusinessLayers;
using SV22T1020606.Models.Common;
using SV22T1020606.Models.Sales;
using SV22T1020606.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Identity.Client;
using SV22T1020606.Models.Catalog;
using System.Threading.Tasks;
using SV22T1020606.Admin.AppCodes;
using System.Reflection.Metadata.Ecma335;

namespace SV22T1020606.Admin.Controllers
{
    [Authorize(Roles = "admin,sales")]
    public class OrderController : Controller
    {

        private const int PAGESIZE = 5;
        private const string SEARCH_PRODUCT = "SearchProdcutToSale";

        public IActionResult Index()
        {
            #region Các chwucs năng liên quan đến tạo đơn hàng mới
            var input = ApplicationContext.GetSessionData<OrderSearchInput>(SEARCH_PRODUCT);
            if (input == null)
            {
                input = new OrderSearchInput()
                {
                    Page = 1,
                    PageSize = PAGESIZE,
                    SearchValue = "",
                    Status = 0,
                    DateFrom = null,
                    DateTo = null
                };
            }
            return View(input);
        }


        /// <summary>
        /// Tìm mặt hàng cần bán(Dùng cho Ajax)
        /// </summary>
        public async Task<IActionResult> SearchProduct(ProductSearchInput input)
        {
            input.PageSize = PAGESIZE;
            var result = await CatalogDataService.ListProductsAsync(input);
            ApplicationContext.SetSessionData(SEARCH_PRODUCT, input);
            return PartialView(result);
        }
        public async Task<IActionResult> Search(OrderSearchInput input)
        {
            input.PageSize = PAGESIZE;
            var result = await SalesDataService.ListOrdersAsync(input);
            ApplicationContext.SetSessionData(SEARCH_PRODUCT, input);

            return PartialView(result);
        }
        #endregion các chức năng liên quan đến tìm kiếm và phân trang
        public async Task<IActionResult> Detail(int id)
        {
            var data = await SalesDataService.GetOrderAsync(id);
            if (data == null) return RedirectToAction("Index");

            ViewBag.OrderDetails = await SalesDataService.ListDetailsAsync(id);
            ViewBag.Title = "Chi tiết đơn hàng";

            return View(data);
        }
        public IActionResult Create()
        {
            var input = ApplicationContext.GetSessionData<ProductSearchInput>(SEARCH_PRODUCT);

            if (input == null)
            {
                input = new ProductSearchInput()
                {
                    Page = 1,
                    PageSize = PAGESIZE,
                    SearchValue = "",
                    CategoryID = 0,
                    SupplierID = 0,
                    MinPrice = 0,
                    MaxPrice = 0
                };
            }

            ViewBag.Title = "Lập đơn hàng mới";
            return View(input); 
        }




        // HỦY BỎ ĐƠN HÀNG

        /// <summary>
        /// Hiển thị giỏ hàng hiện tại của khách hàng để xác nhận trước khi lập đơn hàng mới
        /// </summary>
        /// <returns></returns>
        public IActionResult ShowCart()
        {

            var cart = GetShoppingCart();
            return PartialView(cart);
        }
        public async Task<IActionResult> AddCartItem(int productID, int quantity, decimal salePrice)
        {
            var product = await CatalogDataService.GetProductAsync(productID);
            if (product == null)
            {
                return Json("Sản phẩm không tồn tại.");
            }
            var item = new OrderDetailViewInfo()
            {
                ProductID = productID,
                ProductName = product.ProductName,
                Unit = product.Unit,
                Photo = product.Photo ?? "nophoto.png",
                Quantity = quantity,
                SalePrice = salePrice
            };
            ShoppingCartHelper.AddItemToCart(item);
            return Json(new ApiResult(1, ""));
        }

        public IActionResult DeleteCartItem(int productID = 0)
        {
            if (Request.Method == "POST")
            {
                ShoppingCartHelper.RemoveItemFromCart(productID);
                return Json(new ApiResult(1, ""));
            }
            ViewBag.ProductID = productID;
            return PartialView();
        }
        public IActionResult ClearCart()
        {
            if (Request.Method == "POST")
            {
                ShoppingCartHelper.ClearCart();
                return Json(new ApiResult(1, ""));
            }
            return PartialView();
        }
        public IActionResult EditCartItem(int productId = 0)
        {
            var item = ShoppingCartHelper.GetCartItem(productId);
            if (item == null)
            {
                return NotFound();
            }
            return PartialView("EditCartItem", item);
        }
        /// <summary>
        /// câp nhật mặt hàng trong giỏ 
        /// </summary>
        /// <param name="prodcutID"></param>
        /// <param name="quantity"></param>
        /// <param name="salePrice"></param>
        /// <returns></returns>
        public IActionResult UpdateCartItem(int productID, int quantity, decimal salePrice) 
        {
            ShoppingCartHelper.UpdateCartItem(productID, quantity, salePrice);
            return Json(new ApiResult(1, ""));
        }
        public static List<OrderDetailViewInfo> GetShoppingCart()
        {
            return ShoppingCartHelper.GetShoppingCart();
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder(int customerID = 0, string? deliveryProvince = "", string? deliveryAddress = "")
        {
            deliveryProvince = deliveryProvince ?? "";
            deliveryAddress = deliveryAddress ?? "";

            var cart = ShoppingCartHelper.GetShoppingCart();
            if (cart.Count == 0)
            {
                return Json(new { code = 1, message = "Giỏ hàng đang trống, không được tạo đơn hàng" });
            }

            try
            {
                int orderID = await SalesDataService.AddOrderAsync(customerID, deliveryProvince, deliveryAddress);

                if (orderID > 0)
                {
                    foreach (var item in cart)
                    {
                        await SalesDataService.AddDetailAsync(new OrderDetail()
                        {
                            OrderID = orderID,
                            ProductID = item.ProductID,
                            Quantity = item.Quantity,
                            SalePrice = item.SalePrice
                        });
                    }

                    ShoppingCartHelper.ClearCart();
                    return Json(new { code = 0, message = "Lập đơn hàng thành công!", orderID = orderID });
                }
                else
                {
                    return Json(new { code = 1, message = "Lỗi: Không thể khởi tạo đơn hàng cha." });
                }
            }
            catch (Exception ex)
            {
                return Json(new { code = 1, message = "Lỗi hệ thống: " + ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetCustomers(string term = "")
        {
            var input = new PaginationSearchInput()
            {
                Page = 1,
                PageSize = 50,
                SearchValue = term ?? ""
            };
            var result = await PartnerDataService.ListCustomersAsync(input);
            var data = result.DataItems.Select(c => new
            {
                id = c.CustomerID,
                text = $"{c.CustomerName} - {c.Phone} ({c.Address})"
            });
            return Json(new { results = data });
        }

        [HttpGet]
        public async Task<IActionResult> Shipping(int id)
        {
            ViewBag.OrderID = id;
            var input = new PaginationSearchInput() { Page = 1, PageSize = 100, SearchValue = "" };
            var result = await PartnerDataService.ListShippersAsync(input);
            return PartialView(result.DataItems);
        }

        [HttpPost]
        public async Task<IActionResult> Shipping(int id, int shipperID)
        {
            await SalesDataService.ShipOrderAsync(id, shipperID);
            return Json(new { success = true });
        }


        [HttpGet]
        public IActionResult Accept(int id)
        {
            ViewBag.OrderID = id;
            return PartialView();
        }

        [HttpPost]
        public async Task<IActionResult> Accept(int id, string dummy = "")
        {
            int employeeID = int.Parse(User.GetUserData().UserId);
            await SalesDataService.AcceptOrderAsync(id, employeeID);

            return Json(new { success = true });
        }

        [HttpGet]
        public IActionResult Reject(int id)
        {
            ViewBag.OrderID = id;
            return PartialView();
        }

        [HttpPost]
        public async Task<IActionResult> Reject(int id, string dummy = "")
        {
            int employeeID = int.Parse(User.GetUserData().UserId);
            await SalesDataService.RejectOrderAsync(id, employeeID);

            return Json(new { success = true });
        }

        [HttpGet]
        public IActionResult Finish(int id)
        {
            ViewBag.OrderID = id;
            return PartialView();
        }

        [HttpPost]
        public async Task<IActionResult> Finish(int id, string dummy = "")
        {
            await SalesDataService.CompleteOrderAsync(id);

            return Json(new { success = true });
        }

        [HttpGet]
        public IActionResult Cancel(int id)
        {
            ViewBag.OrderID = id;
            return PartialView();
        }

        [HttpPost]
        public async Task<IActionResult> Cancel(int id, string dummy = "")
        {
            await SalesDataService.CancelOrderAsync(id);
            return Json(new { success = true });
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            ViewBag.OrderID = id;
            return PartialView();
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id, string dummy = "")
        {
            await SalesDataService.DeleteOrderAsync(id);
            return Json(new { success = true, redirect = Url.Action("Index", "Order") });
        }
        [HttpGet]
        public IActionResult DeleteOrderItem(int orderId, int productId)
        {
            ViewBag.OrderID = orderId;
            ViewBag.ProductID = productId;
            return PartialView();
        }

        [HttpPost]
        public async Task<IActionResult> DeleteOrderItemConfirm(int orderId, int productId)
        {
            await SalesDataService.DeleteDetailAsync(orderId, productId);
            return Json(new { success = true });
        }
        [HttpPost]
        public async Task<IActionResult> EditOrderItemConfirm(int orderID, int productID, int quantity, decimal salePrice)
        {
            OrderDetail data = new OrderDetail()
            {
                OrderID = orderID,
                ProductID = productID,
                Quantity = quantity,
                SalePrice = salePrice
            };

            await SalesDataService.UpdateDetailAsync(data);

            return Json(new { success = true });
        }
        [HttpGet]
        public async Task<IActionResult> EditOrderItem(int orderId, int productId)
        {
            var data = await SalesDataService.GetDetailAsync(orderId, productId);
            if (data == null)
                return Content("Không tìm thấy mặt hàng");

            return PartialView(data);
        }
    }

}