using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Bakery.Models; // đổi YourNamespace thành namespace project của bạn

namespace YourNamespace.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class DonhangController : Controller
    {
        private readonly QlbbContext db;

        public DonhangController(QlbbContext context)
        {
            db = context;
        }

        // GET: Admin/Donhang
        public IActionResult Index()
        {
            var orders = db.Donhangs
                .Include(o => o.Chitietdonhangs)
                    .ThenInclude(ct => ct.MaSanPhamNavigation) // load sản phẩm
                .ToList();

            return View(orders);
        }

        // GET: Admin/Donhang/Details/5
        public IActionResult Details(int id)
        {
            var order = db.Donhangs
                .Include(o => o.Chitietdonhangs)
                    .ThenInclude(ct => ct.MaSanPhamNavigation)
                .FirstOrDefault(o => o.MaDonHang == id);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        // POST: Admin/Donhang/UpdateStatus
        [HttpPost]
        public IActionResult UpdateStatus(int id, string trangThai)
        {
            var order = db.Donhangs.Find(id);
            if (order == null) return NotFound();

            // Cập nhật trạng thái mới
            order.TrangThai = trangThai;
            db.SaveChanges();

            return RedirectToAction(nameof(Index));
        }



    }
}
