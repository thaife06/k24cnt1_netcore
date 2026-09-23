using Microsoft.AspNetCore.Mvc;
using PvtLesson08Models.Models;

namespace PvtLesson08Models.Controllers
{
    public class PvtMemberController : Controller
    {
        // Mock data - PvtMember
        private static List<PvtMember> _members = new List<PvtMember>()
        {
            new PvtMember
            {
                PvtMemberId = Guid.NewGuid().ToString(),
                PvtUserName = "ChungTv",
                PvtPassword = "Password123!",
                PvtFullName = "Trịnh Văn Chung",
                PvtEmail = "chungtrinhj@gmail.com"
            },
            new PvtMember
            {
                PvtMemberId = Guid.NewGuid().ToString(),
                PvtUserName = "tranthib",
                PvtPassword = "SecurePass456#",
                PvtFullName = "Trần Thị B",
                PvtEmail = "tranthib@outlook.com"
            },
            new PvtMember
            {
                PvtMemberId = Guid.NewGuid().ToString(),
                PvtUserName = "levanc",
                PvtPassword = "MyPassword789$",
                PvtFullName = "Lê Văn C",
                PvtEmail = "levanc@company.com"
            }
        };

        // GET: Danh sách thành viên
        public IActionResult Index()
        {
            return View(_members);
        }

        [HttpGet]
        public IActionResult PvtCreate()
        {
            var member = new PvtMember();
            return View(member);
        }
        [HttpPost]
        public IActionResult PvtCreate(PvtMember tvcMember)
        {
            tvcMember.PvtMemberId = Guid.NewGuid().ToString();
            _members.Add(tvcMember);

            return RedirectToAction("Index");
            //return View(tvcMember);
        }

        [HttpGet]
        public IActionResult PvtEdit(string id)
        {
            var member = _members.Where(x=>x.PvtMemberId.Equals(id)).FirstOrDefault();
            return View(member);
        }

        [HttpPost]
        public IActionResult PvtEdit(string id, PvtMember tvcMember)
        {
            // var member = _members.Where(x => x.PvtMemberId.Equals(id)).FirstOrDefault();
            for (int i = 0; i < _members.Count; i++)
            {
                if (_members[i].PvtMemberId == id)
                {
                    _members[i].PvtUserName = tvcMember.PvtUserName;
                    _members[i].PvtPassword = tvcMember.PvtPassword;
                    _members[i].PvtFullName= tvcMember.PvtFullName;
                    _members[i].PvtEmail=   tvcMember.PvtEmail;

                    return RedirectToAction("Index");
                }
           
            }
            return View();
        }

        [HttpGet]
        public IActionResult PvtDetails(string id)
        {
            var member = _members.Where(x => x.PvtMemberId.Equals(id)).FirstOrDefault();
            return View(member);
        }

        [HttpGet]
        public IActionResult PvtDelete(string id)
        {
            var member = _members.Where(x => x.PvtMemberId.Equals(id)).FirstOrDefault();
            return View(member);
        }

        [HttpPost]
        public IActionResult PvtDeleted(string id)
        {
            foreach (var item in _members)
            {
                if (item.PvtMemberId.Equals(id))
                {
                    _members.Remove(item);
                    return RedirectToAction("Index");
                }
            }
            return View("PvtDelete");
        }
    }
}
