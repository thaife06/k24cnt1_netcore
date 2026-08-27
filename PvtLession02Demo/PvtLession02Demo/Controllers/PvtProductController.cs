using Microsoft.AspNetCore.Mvc;
using PvtLession02Demo.Models;
namespace PvtLession02Demo.Controllers
{
    public class PvtProductController : Controller
    {
        public IActionResult Index()
        {
            // đưa dữ liệu ra view

            ViewBag.name = "Phạm Văn Thái";
            ViewData["address"] = "Fit NTU";
            TempData["UNI"] = "Trường Đại Học Nguyễn Trãi";

            return View();
        }
        // Chi tiết sản phẩm
        public IActionResult GetProduct()
        {
            //Mock data
            PvtProduct pvtProduct = new PvtProduct()
            {
                ProductId = "P001",
                ProductName = "Laptop Dell Vostro",
                YearRelease = 2024,
                Price = 12000000,
            };
            ViewData["productVD"] = pvtProduct;
            ViewBag.productVB = pvtProduct;
            return View();
        }
    }
}
