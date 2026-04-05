using SV22T1020606.Models.Sales;
using System.Net.WebSockets;

namespace SV22T1020606.Admin
{
    /// <summary>
    /// llowps cung cấp các hàm tiện ích liên quan đến giỏ hàng (shopping cart)
    /// lưu trong session của người dùng
    /// sử dụng orderswtailviewìnfo để biểu diễn mặt hàng trong giỏ hàngcho customer sex nam trong businesslayer de su li du csdl
    public static class ShoppingCartHelper
    {
        /// <summary>
        /// tên biến session
        /// </summary>
        private const string CART = "ShoppingCart";

        //lấy giỏ hàng
        public static List<OrderDetailViewInfo> GetShoppingCart()
        {
            var cart = ApplicationContext.GetSessionData<List<OrderDetailViewInfo>>(CART);
            if (cart == null)
            {
                cart = new List<OrderDetailViewInfo>();
                ApplicationContext.SetSessionData(CART, cart);
            }
            return cart;
        }
        //thêm hàng vào giỏ
        public static void AddItemToCart(OrderDetailViewInfo data)
        {
            var cart = GetShoppingCart();
            var index = cart.Find(x => x.ProductID == data.ProductID);
            if (index == null)
            {
                cart.Add(data);
            }
            else
            {
                index.Quantity += data.Quantity;
                index.SalePrice = data.SalePrice;
            }
            ApplicationContext.SetSessionData(CART, cart);
        }
        /// <summary>
        /// Cập nhật số lượng và giá bán của mặt hàng trong giỏ hàng
        /// </summary>
        /// <param name="productID"></param>
        /// <param name="quantity"></param>
        /// <param name="salePrice"></param>
        public static void UpdateCartItem(int productID, int quantity, decimal salePrice)
        {
            var cart = GetShoppingCart();
            var existItem = cart.Find(x => x.ProductID == productID);
            if(existItem !=null)
            {
                existItem.Quantity = quantity;
                existItem.SalePrice = salePrice;
                ApplicationContext.SetSessionData(CART, cart);
            }
        }
        //xóa hàng khỏi giỏ
        public static void RemoveItemFromCart(int productId)
        {
            var cart = GetShoppingCart();
            int index = cart.FindIndex(x => x.ProductID == productId);
            if (index >= 0)
            {
                cart.RemoveAt(index);
                ApplicationContext.SetSessionData(CART, cart);
            }
        }
        //xóa giỏ hàng
        public static void ClearCart()
        {
            ApplicationContext.SetSessionData(CART, new List<OrderDetailViewInfo>());
        }
        public static int GetCartItemCount()
        {
            var cart = GetShoppingCart();
            return cart.Count;
        }
        /// <summary>
        /// Lấy thông tin của một mặt hàng trong giỏ hàng dựa vào mã sản phẩm
        /// </summary>
        /// <param name="productId">Mã sản phẩm cần tìm</param>
        /// <returns>Đối tượng OrderDetailViewInfo hoặc null nếu không có trong giỏ</returns>
        public static OrderDetailViewInfo GetCartItem(int productId)
        {
            var cart = GetShoppingCart();
            return cart.FirstOrDefault(x => x.ProductID == productId);
        }


    } 
}