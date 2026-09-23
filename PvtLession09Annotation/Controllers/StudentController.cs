using Microsoft.AspNetCore.Mvc;

namespace PvtLession09Annotation.Controllers
{
    public class StudentController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
