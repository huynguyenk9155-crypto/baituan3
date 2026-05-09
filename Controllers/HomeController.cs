using Microsoft.AspNetCore.Mvc;
using bai1.Models;

namespace bai1.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult BaiTap1()
        {
            ViewBag.HoTen = "Nguyễn Anh Huy"; // Thay bằng tên của bạn
            ViewBag.MSSV = "2380600840";     // Thay bằng MSSV của bạn
            ViewBag.Nam = 2005;
            return View();
        }

        public IActionResult BaiTap2()
        {
            var sanpham = new SanPhamViewModel()
            {
                TenSanPham = "iPhone 15 Pro Max",
                GiaBan = 30000000,
                AnhMoTa = "iphone15.png"
            };
            return View(sanpham);
        }
    }
}
