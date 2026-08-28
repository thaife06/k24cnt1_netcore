using Microsoft.AspNetCore.Mvc;
using PvtLession03.Models;

namespace PvtLession03.Controllers
{
    public class PvtProductController : Controller
    {
        // Danh sách sản phẩm
        private readonly List<PvtProduct> _products = new List<PvtProduct>
        {
            new PvtProduct
            {
                ProductId = 1,
                ProductName = "Trek 820 - 2016",
                YearRelease = 2016,
                Price = 379.99
            },

            new PvtProduct
            {
                ProductId = 2,
                ProductName = "Ritchey Timberwolf Frameset - 2016",
                YearRelease = 2016,
                Price = 749.99
            },

            new PvtProduct
            {
                ProductId = 3,
                ProductName = "Surly Wednesday Frameset - 2016",
                YearRelease = 2016,
                Price = 999.99
            },

            new PvtProduct
            {
                ProductId = 4,
                ProductName = "Trek Fuel EX 9 - 2016",
                YearRelease = 2016,
                Price = 2899.99
            },

            new PvtProduct
            {
                ProductId = 5,
                ProductName = "Heller Shagamaw Frame - 2016",
                YearRelease = 2016,
                Price = 1320.99
            },

            new PvtProduct
            {
                ProductId = 6,
                ProductName = "Surly Ice Cream Truck Frameset - 2016",
                YearRelease = 2016,
                Price = 469.99
            },

            new PvtProduct
            {
                ProductId = 7,
                ProductName = "Trek Slash 8 27.5 - 2016",
                YearRelease = 2016,
                Price = 3999.99
            },

            new PvtProduct
            {
                ProductId = 8,
                ProductName = "Trek Remedy 29 Carbon Frameset - 2016",
                YearRelease = 2016,
                Price = 1799.99
            },

            new PvtProduct
            {
                ProductId = 9,
                ProductName = "Trek Conduit+ - 2016",
                YearRelease = 2016,
                Price = 2999.99
            },

            new PvtProduct
            {
                ProductId = 10,
                ProductName = "Surly Straggler - 2016",
                YearRelease = 2016,
                Price = 1549
            },

            new PvtProduct
            {
                ProductId = 11,
                ProductName = "Surly Straggler 650b - 2016",
                YearRelease = 2016,
                Price = 1680.99
            },

            new PvtProduct
            {
                ProductId = 12,
                ProductName = "Electra Townie Original 21D - 2016",
                YearRelease = 2016,
                Price = 549.99
            },

            new PvtProduct
            {
                ProductId = 13,
                ProductName = "Electra Cruiser 1 (24-Inch) - 2016",
                YearRelease = 2016,
                Price = 269.99
            },

            new PvtProduct
            {
                ProductId = 14,
                ProductName = "Electra Girl's Hawaii 1 (16-inch) - 2015/2016",
                YearRelease = 2016,
                Price = 269.99
            }
        };

        // Hiển thị danh sách sản phẩm
        public IActionResult PvtGetListProduct()
        {
            return View(_products);
        }

        // Trả dữ liệu dạng JSON
        public IActionResult Index()
        {
            return Json(_products);
        }
    }
}