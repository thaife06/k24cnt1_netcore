using Microsoft.AspNetCore.Mvc;
using PvtLession08Models.Models.DataModels;

namespace PvtLession08Models.Controllers
{
    public class PvtMemberController : Controller
    {
        // Danh sách thành viên
        private static List<PvtMember> members = new List<PvtMember>
        {
            new PvtMember
            {
                PvtMemberId = Guid.NewGuid().ToString(),
                PvtUserName = "nguyenvana",
                PvtPassword = "123456",
                PvtFullName = "Nguyễn Văn A",
                PvtEmail = "nguyenvana@gmail.com"
            },

            new PvtMember
            {
                PvtMemberId = Guid.NewGuid().ToString(),
                PvtUserName = "tranthib",
                PvtPassword = "123456",
                PvtFullName = "Trần Thị B",
                PvtEmail = "tranthib@gmail.com"
            },

            new PvtMember
            {
                PvtMemberId = Guid.NewGuid().ToString(),
                PvtUserName = "levanc",
                PvtPassword = "123456",
                PvtFullName = "Lê Văn C",
                PvtEmail = "levanc@gmail.com"
            }
        };


        // GET: /PvtMember
        public IActionResult Index()
        {
            return View(members);
        }


        // GET: /PvtMember/GetMembers
        public IActionResult GetMembers()
        {
            return View(members);
        }


        // GET: /PvtMember/GetMember?id=...
        public IActionResult GetMember(string id)
        {
            var member = members.FirstOrDefault(x => x.PvtMemberId == id);

            if (member == null)
            {
                return NotFound();
            }

            return View(member);
        }


        // =========================
        // CREATE
        // =========================

        // Hiển thị form thêm
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }


        // Nhận dữ liệu thêm
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(PvtMember member)
        {
            if (ModelState.IsValid)
            {
                member.PvtMemberId = Guid.NewGuid().ToString();

                members.Add(member);

                return RedirectToAction(nameof(Index));
            }

            return View(member);
        }


        // =========================
        // EDIT
        // =========================

        // Hiển thị form sửa
        [HttpGet]
        public IActionResult Edit(string id)
        {
            var member = members.FirstOrDefault(x => x.PvtMemberId == id);

            if (member == null)
            {
                return NotFound();
            }

            return View(member);
        }


        // Nhận dữ liệu sửa
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(string id, PvtMember member)
        {
            if (id != member.PvtMemberId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var oldMember = members.FirstOrDefault(x => x.PvtMemberId == id);

                if (oldMember == null)
                {
                    return NotFound();
                }

                oldMember.PvtUserName = member.PvtUserName;
                oldMember.PvtPassword = member.PvtPassword;
                oldMember.PvtFullName = member.PvtFullName;
                oldMember.PvtEmail = member.PvtEmail;

                return RedirectToAction(nameof(Index));
            }

            return View(member);
        }


        // =========================
        // DELETE
        // =========================

        // Hiển thị xác nhận xóa
        [HttpGet]
        public IActionResult Delete(string id)
        {
            var member = members.FirstOrDefault(x => x.PvtMemberId == id);

            if (member == null)
            {
                return NotFound();
            }

            return View(member);
        }


        // Thực hiện xóa
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(string id)
        {
            var member = members.FirstOrDefault(x => x.PvtMemberId == id);

            if (member != null)
            {
                members.Remove(member);
            }

            return RedirectToAction(nameof(Index));
        }
    }
}