using Microsoft.AspNetCore.Mvc;
using PlatformDemo.Web.Models;
using System.Diagnostics;

namespace PlatformDemo.Web.Controllers
{
    /// <summary>
    /// Home controller for general pages.
    /// </summary>
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// Redirects to Service Plans index as the main page.
        /// </summary>
        public IActionResult Index()
        {
            return RedirectToAction("Index", "ServicePlans");
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}