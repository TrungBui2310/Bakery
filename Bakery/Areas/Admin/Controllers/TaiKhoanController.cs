using Bakery.Models;
using Microsoft.AspNetCore.Mvc;

namespace Bakery.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class TaiKhoanController : Controller
    {
        private readonly QlbbContext _context;

        public TaiKhoanController(QlbbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var list = _context.Taikhoans.ToList();
            return View(list);
        }

        public IActionResult DoiTrangThai(string id)
        {
            var tk = _context.Taikhoans.Find(id);
            if (tk == null) return NotFound();

            tk.HieuLuc = !tk.HieuLuc; // Đảo trạng thái true/false
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
