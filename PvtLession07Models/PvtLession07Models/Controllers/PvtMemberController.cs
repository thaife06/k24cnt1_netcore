using Microsoft.AspNetCore.Mvc;
using PvtLesson07Models.Models.DataModels;

namespace PvtLesson07Models.Controllers
{
    public class PvtMemberController : Controller
    {
        // Danh sách thành viên
        private static List<PvtMember> members = new List<PvtMember>
        {
            new PvtMember
            {
                PvtMemberId = "d1084516-1aeb-4842-a8d1-7f37938059d",
                PvtUserName = "chungtv",
                PvtPassword = "123456",
                PvtFullName = "Trịnh Văn Chung",
                PvtEmail = "chungtrinh@example.com"
            },

            new PvtMember
            {
                PvtMemberId = "d4c2cbac-7349-443a-9379-c8731ce8843e",
                PvtUserName = "tranthibinh",
                PvtPassword = "123456",
                PvtFullName = "Trần Thị Bình",
                PvtEmail = "tranthibinh@example.com"
            },

            new PvtMember
            {
                PvtMemberId = "99f1316f-c543-4566-b3f2-0097ed559e7b",
                PvtUserName = "levancuong",
                PvtPassword = "123456",
                PvtFullName = "Lê Văn Cường",
                PvtEmail = "levancuong@example.com"
            },

            new PvtMember
            {
                PvtMemberId = "6b97d117-d5e1-43e2-90aa-2653663305e0",
                PvtUserName = "phamthiduyen",
                PvtPassword = "123456",
                PvtFullName = "Phạm Thị Duyên",
                PvtEmail = "phamthiduyen@example.com"
            },

            new PvtMember
            {
                PvtMemberId = "806e5462-2534-4ce9-b1c2-a0656327f426",
                PvtUserName = "hoangminhduc",
                PvtPassword = "123456",
                PvtFullName = "Hoàng Minh Đức",
                PvtEmail = "hoangminhduc@example.com"
            },

            new PvtMember
            {
                PvtMemberId = "ff2d499e-ba9b-401b-83cf-73648707c2d1",
                PvtUserName = "userTest",
                PvtPassword = "1",
                PvtFullName = "Test Văn User",
                PvtEmail = "info@devmaster.vn"
            }
        };

        // Danh sách thành viên
        public IActionResult Index()
        {
            return View(members);
        }

        // Hiển thị form thêm mới
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // Xử lý thêm mới
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(PvtMember member)
        {
            if (ModelState.IsValid)
            {
                if (string.IsNullOrEmpty(member.PvtMemberId))
                {
                    member.PvtMemberId = Guid.NewGuid().ToString();
                }

                members.Add(member);

                return RedirectToAction("Index");
            }

            return View(member);
        }

        // Get Member
        public IActionResult GetMember()
        {
            return View();
        }

        // Get Members
        public IActionResult GetMembers()
        {
            return View();
        }
    }
}