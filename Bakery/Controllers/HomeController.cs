using System.Diagnostics;
using Bakery.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using X.PagedList;

namespace Bakery.Controllers
{
    public class HomeController : Controller
    {
        QlbbContext db= new QlbbContext();
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index(string? searchString, int? page)
        {
            int pageSize = 8;
            int pageNumber = page == null || page < 0 ? 1 : page.Value;

            var lstsanpham = db.Sanphams.AsNoTracking().OrderBy(x => x.TenSanPham);

            if (!string.IsNullOrEmpty(searchString))
            {
                lstsanpham = lstsanpham
                    .Where(x => x.TenSanPham.Contains(searchString))
                    .OrderBy(x => x.TenSanPham);
            }

            PagedList<Sanpham> lst = new PagedList<Sanpham>(lstsanpham, pageNumber, pageSize);
            ViewBag.SearchString = searchString; // để giữ lại từ khóa trên ô tìm kiếm
            return View(lst);
        }


        public IActionResult SanPhamTheoLoai(String maloai)
        {
            List<Sanpham> lstsanpham = db.Sanphams.Where(x => x.MaTheLoai.ToString() == maloai).ToList();
            return View(lstsanpham);
        }
        public IActionResult ChiTietSanPham(string maSp)
        {
            var sanPham = db.Sanphams.SingleOrDefault(x => x.MaSanPham.ToString() == maSp);
            return View(sanPham);
        }
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
