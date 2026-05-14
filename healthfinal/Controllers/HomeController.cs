using System.Diagnostics;
using healthfinal.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace healthfinal.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        [AllowAnonymous]
        public IActionResult Index()
        {
            return View();
        }

        [Authorize]
        public IActionResult Privacy()
        {
            return View();
        }

        [Authorize]
        public IActionResult HealthInsuranceManagement()
        {
            return View();
        }

        [Authorize]
        public IActionResult VirtualDoctorConsultations()
        {
            return View();
        }

        [Authorize]
        public IActionResult SocialLoginIntegration()
        {
            return View();
        }

        [Authorize]
        public IActionResult homeUser()
        {
            return View();
        }
        
        [Authorize]
        public IActionResult HealthInsuranceListing()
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
