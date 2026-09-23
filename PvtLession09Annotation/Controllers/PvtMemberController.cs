using Microsoft.AspNetCore.Mvc;
using PvtLession09Annotation.Models;

namespace PvtLession09Annotation.Controllers
{
    public class PvtMemberController : Controller
    {
        private static readonly List<PvtMemberRegister> Members = new();

        public IActionResult Index()
        {
            return View(Members);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new PvtMemberRegister());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(PvtMemberRegister member)
        {
            if (!ModelState.IsValid)
            {
                return View(member);
            }

            if (Members.Any(x => x.PvtMemberId == member.PvtMemberId))
            {
                ModelState.AddModelError(nameof(member.PvtMemberId), "Mã thành viên đã tồn tại.");
                return View(member);
            }

            Members.Add(member);
            return RedirectToAction(nameof(Index));
        }
    }
}
