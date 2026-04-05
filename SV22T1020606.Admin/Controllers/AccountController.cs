using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020606.Admin;
using SV22T1020606.DataLayers.Interfaces;
using SV22T1020606.DataLayers.SQLServer;
using SV22T1020606.Models.Security;

namespace SV22T1020606.Admin.Controllers
{
    [Authorize]
    public class AccountController : Controller
    {
        [AllowAnonymous]
        [HttpGet]
        public IActionResult Login()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
                return RedirectToAction("Index", "Home");
            return View();
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string username, string password)
        {
            ViewBag.Username = username;
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                ModelState.AddModelError("LoginError", "Vui lòng nhập đầy đủ thông tin!");
                return View();
            }
            string connectionString = ApplicationContext.Configuration.GetConnectionString("LiteCommerceDB");
            IUserAccountRepository accountRepo = new EmployeeAccountRepository(connectionString);
            string hashedPassword = CryptHelper.HashMD5(password);
            var userAccount = await accountRepo.AuthorizeAsync(username, hashedPassword);

            if (userAccount == null)
            {
                ModelState.AddModelError("LoginError", "Sai tên đăng nhập hoặc mật khẩu!");
                return View();
            }
            var userData = new WebUserData()
            {
                UserId = userAccount.UserId,
                UserName = userAccount.UserName,
                DisplayName = userAccount.DisplayName,
                Email = userAccount.Email,
                Photo = userAccount.Photo,
                Roles = userAccount.RoleNames?.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList() ?? new List<string>()
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                userData.CreatePrincipal(),
                new AuthenticationProperties { IsPersistent = true }
            );

            return RedirectToAction("Index", "Home");
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }
        [HttpGet]
        public IActionResult ChangePassword()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(string oldPassword, string newPassword, string confirmPassword)
        {
            if (string.IsNullOrWhiteSpace(oldPassword) || string.IsNullOrWhiteSpace(newPassword))
            {
                ModelState.AddModelError("Error", "Vui lòng nhập đầy đủ thông tin mật khẩu.");
                return View();
            }
            if (newPassword != confirmPassword)
            {
                ModelState.AddModelError("Error", "Xác nhận mật khẩu mới không khớp.");
                return View();
            }
            var userData = User.GetUserData();
            if (userData == null) return RedirectToAction("Login");
            string connectionString = ApplicationContext.Configuration.GetConnectionString("LiteCommerceDB");
            IUserAccountRepository accountRepo = new EmployeeAccountRepository(connectionString);
            bool isOldPassCorrect = await accountRepo.ChangePasswordAsync(
                                userData.UserName,
                                CryptHelper.HashMD5(oldPassword),
                                CryptHelper.HashMD5(newPassword)
                            );
            if (!isOldPassCorrect)
            {
                ModelState.AddModelError("Error", "Mật khẩu cũ không chính xác.");
                return View();
            }
            ViewBag.Message = "Đổi mật khẩu thành công!";
            return View();
        }
        [AllowAnonymous]
        public IActionResult AccessDenied()
        {
            TempData["ErrorMessage"] = "Tài khoản của bạn không có quyền thực hiện chức năng này!";
            string returnUrl = Request.Headers["Referer"].ToString();

            if (!string.IsNullOrEmpty(returnUrl))
            {
                return Redirect(returnUrl); 
            }

            return RedirectToAction("Index", "Home");
        }
    }
}