using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using SV22T1020606.BusinessLayers;
using SV22T1020606.Models.Partner;
using SV22T1020606.Models.Common;
using SV22T1020606.Models.Security;
using SV22T1020606.Shop.Helper;

namespace SV22T1020606.Shop.Controllers
{
    public class AccountController : Controller
    {

        [HttpGet]
        public IActionResult Login()
        {
            if (User.Identity.IsAuthenticated) return RedirectToAction("Index", "Home");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string email, string password, string returnUrl = "")
        {
            string hashedPassword = CryptHelper.HashMD5(password);
            var userAccount = await SecurityService.AuthorizeAsync(UserAccountTypes.Customer, email, hashedPassword);

            if (userAccount == null)
            {
                ModelState.AddModelError("", "Tài khoản hoặc mật khẩu không chính xác.");
                ViewBag.ReturnUrl = returnUrl;
                return View();
            }

            var userData = new WebUserData()
            {
                UserId = userAccount.UserId,
                Email = userAccount.UserName,
                DisplayName = userAccount.DisplayName,
                Photo = userAccount.Photo ?? "",
                Roles = new List<string> { "Customer" }
            };

            var principal = userData.CreatePrincipal();
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "Home");
        }


        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult Register()
        {
            if (User.Identity.IsAuthenticated) return RedirectToAction("Index", "Home");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(string fullName, string email, string phone, string password, string confirmPassword)
        {
            if (password != confirmPassword)
            {
                ModelState.AddModelError("", "Mật khẩu xác nhận không khớp.");
                return View();
            }

            bool isEmailExists = await PartnerDataService.ValidatelCustomerEmailAsync(email);
            if (isEmailExists)
            {
                ModelState.AddModelError("", "Email này đã được sử dụng.");
                return View();
            }

            var newCustomer = new Customer
            {
                CustomerName = fullName,
                ContactName = fullName,
                Email = email,
                Phone = phone,
                Address = "",
                Province = null,
                IsLocked = false
            };

            int newId = await PartnerDataService.AddCustomerAsync(newCustomer);
            if (newId > 0)
            {
                string hashedPassword = CryptHelper.HashMD5(password);
                await PartnerDataService.ChangeCustomerPasswordAsync(email, hashedPassword);

                TempData["Message"] = "Đăng ký thành công! Vui lòng đăng nhập.";
                return RedirectToAction("Login");
            }

            ModelState.AddModelError("", "Lỗi hệ thống, vui lòng thử lại sau.");
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            if (!User.Identity.IsAuthenticated) return RedirectToAction("Login");

            var userId = User.Claims.FirstOrDefault(c => c.Type == nameof(WebUserData.UserId))?.Value;
            var customer = await PartnerDataService.GetCustomerAsync(Convert.ToInt32(userId));
            if (customer == null) return RedirectToAction("Logout");

            ViewBag.Provinces = await DictionaryDataService.ListProvincesAsync();
            return View(customer);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateProfile(Customer data)
        {
            if (string.IsNullOrEmpty(data.CustomerName))
            {
                ModelState.AddModelError("CustomerName", "Tên không được để trống");
                ViewBag.Provinces = await DictionaryDataService.ListProvincesAsync();
                return View("Profile", data);
            }

            bool result = await PartnerDataService.UpdateCustomerAsync(data);
            if (result)
                TempData["SuccessMessage"] = "Cập nhật thành công!";

            return RedirectToAction("Profile");
        }

        [HttpGet]
        public IActionResult ChangePassword()
        {
            if (!User.Identity.IsAuthenticated) return RedirectToAction("Login");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ChangePassword(string oldPassword, string newPassword, string confirmPassword)
        {
            if (newPassword != confirmPassword)
            {
                ModelState.AddModelError("", "Mật khẩu xác nhận không khớp.");
                return View();
            }

            var userEmail = User.Claims.FirstOrDefault(c => c.Type == nameof(WebUserData.Email))?.Value;
            string hashedOld = CryptHelper.HashMD5(oldPassword);
            var checkUser = await SecurityService.AuthorizeAsync(UserAccountTypes.Customer, userEmail, hashedOld);

            if (checkUser == null)
            {
                ModelState.AddModelError("", "Mật khẩu hiện tại không đúng.");
                return View();
            }

            string hashedNew = CryptHelper.HashMD5(newPassword);
            bool result = await PartnerDataService.ChangeCustomerPasswordAsync(userEmail, hashedNew);

            if (result)
            {
                TempData["SuccessMessage"] = "Đổi mật khẩu thành công!";
                return RedirectToAction("Profile");
            }

            ModelState.AddModelError("", "Không thể đổi mật khẩu, vui lòng thử lại.");
            return View();
        }
    }
}