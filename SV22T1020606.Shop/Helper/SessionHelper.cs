using Microsoft.AspNetCore.Mvc;

namespace SV22T1020606.Shop.Helper
{
    public class SessionHelper : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
