using Microsoft.AspNetCore.Mvc;
using Pvt2410900070_exam.Models;
using System.Diagnostics;

namespace Pvt2410900070_exam.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => View();

    public IActionResult PvtAbout() => View();

    public IActionResult Privacy() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
