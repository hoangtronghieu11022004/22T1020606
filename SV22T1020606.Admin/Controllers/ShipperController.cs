using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020606.Admin;
using SV22T1020606.BusinessLayers;
using SV22T1020606.Models.Common;
using SV22T1020606.Models.Partner;

namespace SV22T1020606.Admin.Controllers
{
    [Authorize(Roles = "admin,datamanager")]
    public class ShipperController : Controller
    {
        private const int PAGESIZE = 10;
        private const string SHIPPER_SEARCH = "ShipperSearch";

        /// <summary>
        /// Giao diện chính: Đọc điều kiện tìm kiếm từ Session và truyền vào View
        /// </summary>
        public IActionResult Index()
        {
            var input = ApplicationContext.GetSessionData<PaginationSearchInput>(SHIPPER_SEARCH);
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

        /// <summary>
        /// Tìm kiếm (AJAX): Lưu lại điều kiện vào Session và trả về PartialView bảng dữ liệu
        /// </summary>
        public async Task<IActionResult> Search(PaginationSearchInput input)
        {
            var result = await PartnerDataService.ListShippersAsync(input);
            ApplicationContext.SetSessionData(SHIPPER_SEARCH, input);
            return PartialView(result);
        }

        /// <summary>
        /// Giao diện thêm mới
        /// </summary>
        public IActionResult Create()
        {
            ViewBag.Title = "Bổ sung người giao hàng";
            var data = new Shipper()
            {
                ShipperID = 0
            };
            return View("Edit", data);
        }

        /// <summary>
        /// Giao diện cập nhật: Lấy dữ liệu cũ từ DB
        /// </summary>
        public async Task<IActionResult> Edit(int id)
        {
            ViewBag.Title = "Cập nhật người giao hàng";
            var data = await PartnerDataService.GetShipperAsync(id);
            if (data == null)
                return RedirectToAction("Index");

            return View(data);
        }



        /// <summary>
        /// Giao diện xác nhận xóa
        /// </summary>
        public async Task<IActionResult> Delete(int id)
        {
            if (Request.Method == "POST")
            {
                await PartnerDataService.DeleteShipperAsync(id);
                return RedirectToAction("Index");
            }

            var model = await PartnerDataService.GetShipperAsync(id);
            if (model == null)
                return RedirectToAction("Index");

            ViewBag.AllowDelete = !(await PartnerDataService.IsUsedShipperAsync(id));
            return View(model);
        }
        /// <summary>
        /// Xử lý xóa dữ liệu thực tế
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Delete(int id, string dummy = "")
        {
            await PartnerDataService.DeleteShipperAsync(id);
            return RedirectToAction("Index");
        }
        /// <summary>
        /// Xử lý lưu dữ liệu (Dùng cho cả Add và Update)
        /// </summary>

        [HttpPost]
        [HttpPost]
        public async Task<IActionResult> Save(Shipper data)
        {
            try
            {
                ViewBag.Title = data.ShipperID == 0 ? "Bổ sung người giao hàng" : "Cập nhật người giao hàng";

                if (string.IsNullOrWhiteSpace(data.ShipperName))
                {
                    ModelState.AddModelError(nameof(data.ShipperName), "Vui lòng nhập tên người giao hàng");
                }

                if (string.IsNullOrWhiteSpace(data.Phone))
                {
                    ModelState.AddModelError(nameof(data.Phone), "Vui lòng nhập số điện thoại");
                }
                else if (await PartnerDataService.ValidateShipperPhoneAsync(data.Phone, data.ShipperID))
                {
                    ModelState.AddModelError(nameof(data.Phone), "Số điện thoại này đã được sử dụng bởi người khác");
                }

                if (!ModelState.IsValid)
                {
                    return View("Edit", data);
                }

                if (data.ShipperID == 0)
                {
                    await PartnerDataService.AddShipperAsync(data);
                    PaginationSearchInput input = new PaginationSearchInput()
                    {
                        Page = 1,
                        PageSize = PAGESIZE,
                        SearchValue = data.ShipperName
                    };
                    ApplicationContext.SetSessionData(SHIPPER_SEARCH, input);
                }
                else
                {
                    await PartnerDataService.UpdateShipperAsync(data);
                }
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("Error", "Hệ thống đang bận, vui lòng thử lại sau.");
                return View("Edit", data);
            }
        }
    }
}