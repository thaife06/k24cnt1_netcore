using Microsoft.AspNetCore.Mvc;
using PvtLesson09Annotation.Models;

namespace PvtLesson09Annotation.Controllers
{
    public class PvtMemberController : Controller
    {
        // GET: PvtMember
        public IActionResult Index()
        {
            return View();
        }

        // GET: PvtMember/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: PvtMember/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(PvtMemberRegister model)
        {
            if (ModelState.IsValid)
            {
                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }
    }
}