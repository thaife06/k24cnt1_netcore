using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PvtLesson08Models.Models;

namespace PvtLesson08Models.Controllers
{
    public class PvtHomeController : Controller
    {
        private readonly ILogger<PvtHomeController> _logger;

        public PvtHomeController(ILogger<PvtHomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult PvtIndex()
        {
            return View();
        }

        public IActionResult PvtPrivacy()
        {
            return View();
        }

        public IActionResult PvtAbout()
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
