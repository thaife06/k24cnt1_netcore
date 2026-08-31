using Microsoft.AspNetCore.Mvc;
using PvtLesson04Lab.Models;

namespace PvtLesson04Lab.Controllers
{
    [Route("/PvtAccount", Name = "account")]
    public class PvtAccountController : Controller
    {
        private readonly List<PvtAccount> pvtAccounts = new()
        {
            new PvtAccount
            {
                Id = 1,
                Name = "Con Mew ",
                Email = "an.nguyen@example.com",
                Phone = "0901234567",
                Avatar = "/images/1.jpg",
                Address = "123 Đường Lê Lợi, Quận 1, TP. Hồ Chí Minh",
                Bio = "Niềm đam mê các loại xương.",
                Gender = 1,
                Birthday = new DateTime(1995, 5, 15)
            },

            new PvtAccount
            {
                Id = 2,
                Name = "Trần Mew ",
                Email = "bich.tran@example.com",
                Phone = "0912345678",
                Avatar = "/images/2.jpg",
                Address = "45 Đường Cầu Giấy, Quận Cầu Giấy, Hà Nội",
                Bio = "Chuyên viên ăn súp thưởng.",
                Gender = 0,
                Birthday = new DateTime(1998, 8, 22)
            },

            new PvtAccount
            {
                Id = 3,
                Name = "Lê Mêw",
                Email = "nam.le@example.com",
                Phone = "0923456789",
                Avatar = "/images/3.jpg",
                Address = "78 Đường Hải Phòng, Quận Hải Châu, Đà Nẵng",
                Bio = "Thích Ăn Cá.",
                Gender = 1,
                Birthday = new DateTime(1992, 11, 30)
            },

            new PvtAccount
            {
                Id = 4,
                Name = "Phạm Mew Xấu",
                Email = "chau.pham@example.com",
                Phone = "0934567890",
                Avatar = "/images/4.jpg",
                Address = "12 Đường Nguyễn Văn Linh, Quận Ninh Kiều, Cần Thơ",
                Bio = "Quản lý dự án cá chợ Rẫy.",
                Gender = 0,
                Birthday = new DateTime(1990, 3, 10)
            },

            new PvtAccount
            {
                Id = 5,
                Name = "Phạm Văn Thái",
                Email = "thaint2006ok@gmail.com",
                Phone = "0393572964",
                Avatar = "/images/7.jpg",
                Address = "Đồng Lợi, Cấp Tiến,Sơn Dương, Tuyên Quang",
                Bio = "Chuyên viên IT cao cấp.",
                Gender = 1,
                Birthday = new DateTime(2006, 11, 8)
            }
        };

        [Route("")]
        public IActionResult PvtIndex()
        {
            ViewBag.PvtAccounts = pvtAccounts;
            return View("Index");
        }

        [Route("ho-so-cua-toi", Name = "pvtprofile")]
        public IActionResult PvtProfile(int? id)
        {
            PvtAccount pvtAccount = new PvtAccount
            {
                Id = 5,
                Name = "Phạm Der",
                Email = "dung.hoang@example.com",
                Phone = "0945678901",
                Avatar = "/images/6.jpg",
                Address = "Bình Ca, Sơn Dương, Tuyên Quang",
                Bio = "Chuyên viên phân tích dữ liệu, thích chơi bóng rổ.",
                Gender = 1,
                Birthday = new DateTime(2006, 11, 8)
            };

            if (id != null)
            {
                pvtAccount = pvtAccounts.FirstOrDefault(x => x.Id == id);
            }

            ViewBag.PvtAccount = pvtAccount;
            return View("Profile");
        }
    }
}