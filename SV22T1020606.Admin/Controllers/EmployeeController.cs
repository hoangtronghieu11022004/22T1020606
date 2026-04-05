using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020606.Admin;
using SV22T1020606.BusinessLayers;
using SV22T1020606.DataLayers.SQLServer;
using SV22T1020606.Models.Common;
using SV22T1020606.Models.HR;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace SV22T1020606.Admin.Controllers
{
    [Authorize(Roles = "admin")]
    public class EmployeeController : Controller
    {
        private const int PAGESIZE = 10;
        private const string EMPLOYEE_SEARCH = "EmployeeSearch";

        public IActionResult Index()
        {
            var input = ApplicationContext.GetSessionData<PaginationSearchInput>(EMPLOYEE_SEARCH);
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
            var result = await HRDataService.ListEmployeesAsync(input);
            ApplicationContext.SetSessionData(EMPLOYEE_SEARCH, input);
            return PartialView(result);
        }

        public IActionResult Create()
        {
            ViewBag.Title = "Bổ sung nhân viên";
            var data = new Employee() { EmployeeID = 0, IsWorking = true, Photo = "nophoto.png" };
            return View("Edit", data);
        }

        public async Task<IActionResult> Edit(int id)
        {
            ViewBag.Title = "Cập nhật thông tin nhân viên";
            var data = await HRDataService.GetEmployeeAsync(id);
            if (data == null) return RedirectToAction("Index");
            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> Save(Employee data, IFormFile? uploadPhoto)
        {
            try
            {
                ViewBag.Title = data.EmployeeID == 0 ? "Bổ sung nhân viên" : "Cập nhật nhân viên";
                if (string.IsNullOrWhiteSpace(data.FullName))
                    ModelState.AddModelError(nameof(data.FullName), "Họ và tên không được để trống");

                if (string.IsNullOrWhiteSpace(data.Email))
                    ModelState.AddModelError(nameof(data.Email), "Email không được để trống");
                else if (await HRDataService.ValidateEmployeeEmailAsync(data.Email, data.EmployeeID) == false)
                    ModelState.AddModelError(nameof(data.Email), "Email này đã được sử dụng bởi nhân viên khác");

                if (!ModelState.IsValid)
                    return View("Edit", data);

                if (uploadPhoto != null)
                {
                    string fileName = $"{DateTime.Now.Ticks}_{uploadPhoto.FileName}";
                    string filePath = Path.Combine(ApplicationContext.HostEnvironment.WebRootPath, @"images\employees", fileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await uploadPhoto.CopyToAsync(stream);
                    }
                    data.Photo = fileName;
                }

                if (data.EmployeeID == 0)
                {
                    await HRDataService.AddEmployeeAsync(data);
                }
                else
                {
                    await HRDataService.UpdateEmployeeAsync(data);
                }

                return RedirectToAction("Index");
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "Hệ thống đang bận, vui lòng thử lại sau.");
                return View("Edit", data);
            }
        }

        /// <summary>
        /// Xóa nhân viên
        /// </summary>
        /// <param name="id">Mã nhân viên</param>
        public async Task<IActionResult> Delete(int id)
        {
            if (Request.Method == "POST")
            {
                await HRDataService.DeleteEmployeeAsync(id);
                return RedirectToAction("Index");
            }

            var model = await HRDataService.GetEmployeeAsync(id);
            if (model == null)
                return RedirectToAction("Index");

            ViewBag.AllowDelete = !(await HRDataService.IsUsedEmployeeAsync(id));
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id, string action)
        {
            bool result = await HRDataService.DeleteEmployeeAsync(id);
            if (!result)
            {
                TempData["Message"] = "Không thể xóa nhân viên này vì đang có dữ liệu liên quan.";
                return RedirectToAction("Delete", new { id = id });
            }
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> ChangePassword(int id)
        {
            ViewBag.Title = "Đổi mật khẩu nhân viên";
            var data = await HRDataService.GetEmployeeAsync(id);
            if (data == null) return RedirectToAction("Index");
            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> ChangePassword(int id, string newPassword = "", string confirmPassword = "")
        {
            var data = await HRDataService.GetEmployeeAsync(id);
            if (data == null) return RedirectToAction("Index");

            if (string.IsNullOrWhiteSpace(newPassword))
                ModelState.AddModelError("newPassword", "Vui lòng nhập mật khẩu mới");

            if (newPassword != confirmPassword)
                ModelState.AddModelError("confirmPassword", "Xác nhận mật khẩu không khớp");

            if (!ModelState.IsValid)
                return View(data);

            string connectionString = ApplicationContext.Configuration.GetConnectionString("LiteCommerceDB");
            var accountRepo = new EmployeeAccountRepository(connectionString);

            
            string hashedNewPassword = CryptHelper.HashMD5(newPassword);

            bool result = await accountRepo.ChangePasswordAsync(data.Email, "", CryptHelper.HashMD5(newPassword));

            if (result)
            {
                TempData["Message"] = $"Đã đổi mật khẩu cho nhân viên {data.FullName}";
                return RedirectToAction("Index");
            }

            ModelState.AddModelError("", "Lỗi hệ thống, không thể đổi mật khẩu.");
            return View(data);
        }

        [HttpGet]
        public async Task<IActionResult> ChangeRole(int id)
        {
            ViewBag.Title = "Phân quyền nhân viên";
            var data = await HRDataService.GetEmployeeAsync(id);
            if (data == null) return RedirectToAction("Index");
            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> ChangeRole(int id, string[] roles)
        {
            string roleNames = roles != null ? string.Join(",", roles) : "";
            await HRDataService.UpdateEmployeeRoleAsync(id, roleNames);
            return RedirectToAction("Index");
        }

    }
}