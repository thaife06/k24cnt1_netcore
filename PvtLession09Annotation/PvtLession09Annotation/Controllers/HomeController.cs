using Microsoft.AspNetCore.Mvc;
using PvtLession09Annotation.Models;
using System.Diagnostics;

namespace PvtLession09Annotation.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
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
        public IActionResult Student()
        {
            return View();
        }
    }
}
