using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SV22T1020606.Admin.Models;
using SV22T1020606.DataLayers.Interfaces; 
using SV22T1020606.Models.Dashboard;

namespace SV22T1020606.Admin.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IDashboardRepository _dashboardRepository; 

        public HomeController(ILogger<HomeController> logger, IDashboardRepository dashboardRepository)
        {
            _logger = logger;
            _dashboardRepository = dashboardRepository;
        }
        public async Task<IActionResult> Index()
        {
            var model = await _dashboardRepository.GetDashboardDataAsync();
            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}