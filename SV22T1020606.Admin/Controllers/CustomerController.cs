using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020606.Admin;
using SV22T1020606.Admin.Models;
using SV22T1020606.BusinessLayers;
using SV22T1020606.Models.Common;
using SV22T1020606.Models.Partner;
using System.Reflection.Metadata.Ecma335;
using System.Threading.Tasks;

namespace SV22T1020606.Admin.Controllers
{
    [Authorize(Roles = "admin,datamanager")]
    /// <summary>
    /// Các chức năng liên quan đến khách hàng
    /// </summary>
    public class CustomerController : Controller
    {
        public const int PAGESIZE = 10;
        public const string SEARCH_CUSTOMER  = "SearchCustomer";
        /// <summary>
        /// Nhập đầu vào tìm kiếm và hiển thị kết quả tìm kiếm 
        /// </summary>
        /// <returns></returns>
        public async Task<IActionResult> Index()
        {
            // SỬA: Thay "SEARCH_CUSTOMER" thành hằng số SEARCH_CUSTOMER (bỏ dấu ngoặc kép)
            var input = ApplicationContext.GetSessionData<PaginationSearchInput>(SEARCH_CUSTOMER);

            if (input == null)
            {
                input = new PaginationSearchInput()
                {
                    Page = 1,
                    PageSize = PAGESIZE,
                    SearchValue = ""
                };
            }
            return View(input);
        }

        public async Task<IActionResult> Search(PaginationSearchInput input)
        {
            var result = await PartnerDataService.ListCustomersAsync(input);

            // Đã đúng: Lưu lại điều kiện tìm kiếm vào session dùng hằng số
            ApplicationContext.SetSessionData(SEARCH_CUSTOMER, input);

            return PartialView(result);
        }
        /// <summary>
        /// Tạo khách hàng mới nếu customerID = 0, nếu không sẽ cập nhật thông tin khách hàng 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Title = "Bổ sung Khách hàng";
            var model = new Customer()
            {
                CustomerID = 0
            };
            return View("Edit", model);
        }

        /// <summary>
        /// Cập nhật thông tin khách hàng
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            ViewBag.title = "Cập nhật thông tin Khách hàng";
            var model = await PartnerDataService.GetCustomerAsync(id);
            if(model == null)
            {
                return RedirectToAction("Index");
            }    
            return View(model);
        }

 

        /// <summary>
        /// Xóa khách hàng
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
    
        public async Task<IActionResult> Delete(int id)
        {
            
            if (Request.Method == "POST")
            {
                await PartnerDataService.DeleteCustomerAsync(id);
                return RedirectToAction("Index");
            }
            var model = await PartnerDataService.GetCustomerAsync(id);
            if (model == null)
            {
                return RedirectToAction("Index");
            }
            bool allowDelete = !(await PartnerDataService.IsUsedCustomerAsync(id));
            ViewBag.AllowDelete = allowDelete;

            return View(model);
        }
        /// <summary>
        /// lƯU DỮ LIỆU
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        [HttpPost]


        public async Task<IActionResult> SaveData(Customer data)
        {
            try
            {
                ViewBag.Title = data.CustomerID == 0 ? "Bổ sung Khách hàng" : "Cập nhật thông tin Khách hàng";
                if (string.IsNullOrWhiteSpace(data.CustomerName))
                {
                    ModelState.AddModelError(nameof(data.CustomerName), "Vui lòng nhập tên khách hàng!;");
                }
                if (string.IsNullOrWhiteSpace(data.Email))
                {
                    ModelState.AddModelError(nameof(data.Email), "Vui lòng nhập Email");
                }
                else if (await PartnerDataService.ValidatelCustomerEmailAsync(data.Email, data.CustomerID))
                {
                    ModelState.AddModelError(nameof(data.Email), "Email đã tồn tại trong hệ thống");
                }
                if (String.IsNullOrWhiteSpace(data.Province))
                {
                    ModelState.AddModelError(nameof(data.Province), "Vui lòng nhập tỉnh thành");
                }
                if (string.IsNullOrEmpty(data.ContactName))
                {
                    data.ContactName = "";
                }
                if (string.IsNullOrEmpty(data.Phone))
                {
                    data.Phone = "";
                }
                if (string.IsNullOrEmpty(data.Address))
                {
                    data.Address = "";
                }
                if (!ModelState.IsValid)
                {
                    return View("Edit", data);
                }
                if (data.CustomerID == 0)
                {
                    await PartnerDataService.AddCustomerAsync(data);
                    PaginationSearchInput intput = new PaginationSearchInput()
                    {
                        Page = 1,
                        PageSize = PAGESIZE,
                        SearchValue = data.CustomerName
                    };
                    ApplicationContext.SetSessionData(SEARCH_CUSTOMER, intput);
                }
                else
                {
                    await PartnerDataService.UpdateCustomerAsync(data);
                }
                return RedirectPermanent("Index");
            }
            catch (Exception ex)
            {
                return Content("Hệ thống đang bạn.");

            }
        }
        [HttpGet]
        public async Task<IActionResult> ChangePassword(int id)
        {
            ViewBag.Title = "Đổi mật khẩu khách hàng";
            var data = await PartnerDataService.GetCustomerAsync(id);
            if (data == null) return RedirectToAction("Index");

            return View(data);
        }

        [HttpPost]
        [HttpPost]
        public async Task<IActionResult> ChangePassword(int id, string newPassword = "", string confirmPassword = "")
        {
            var data = await PartnerDataService.GetCustomerAsync(id);
            if (data == null) return RedirectToAction("Index");
            if (string.IsNullOrWhiteSpace(newPassword))
                ModelState.AddModelError("newPassword", "Vui lòng nhập mật khẩu mới");

            if (newPassword != confirmPassword)
                ModelState.AddModelError("confirmPassword", "Xác nhận mật khẩu không khớp");

            if (!ModelState.IsValid)
                return View(data); 
            bool result = await PartnerDataService.ChangeCustomerPasswordAsync(data.Email, newPassword);

            if (result)
            {
                TempData["Message"] = $"Đã đổi mật khẩu thành công cho khách hàng {data.CustomerName}";
                return RedirectToAction("Index");
            }

            ModelState.AddModelError("", "Lỗi hệ thống, không thể đổi mật khẩu.");
            return View(data);
        }

    }
}