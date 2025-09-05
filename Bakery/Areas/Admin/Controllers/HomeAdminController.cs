using Bakery.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Bakery.Areas.Admin.Controllers
{
    [Area("admin")]
    [Route("admin")]
    [Route("admin/homeadmin")]
    public class HomeAdminController : Controller
    {
        QlbbContext db = new QlbbContext();
        [Route("")]
        [Route("index")]
        public IActionResult Index()
        {
            return View();
        }
        [Route("danhmucsanpham")]
        public IActionResult DanhMucSanPham()
        {
            var lstSanPham = db.Sanphams.ToList();
            return View(lstSanPham);
        }

        [Route("ThemSanPhamMoi")]
        [HttpGet]
        public IActionResult ThemSanPhamMoi() {
            ViewBag.MaTheLoai = new SelectList(db.Theloais.ToList(), "MaTheLoai", "TenTheLoai");
            return View();
        }

        [Route("ThemSanPhamMoi")]
        [HttpPost]
        [ValidateAntiForgeryToken]

        public IActionResult ThemSanPham(Sanpham sanPham)
        {
            if (ModelState.IsValid) {
                db.Sanphams.Add(sanPham);
                db.SaveChanges();
                return RedirectToAction("DanhMucSanPham");
            }
            return View(sanPham);
        }


        [Route("SuaSanPham")]
        [HttpGet]
        public IActionResult SuaSanPham(int maSanPham)
        {
            ViewBag.MaTheLoai = new SelectList(db.Theloais.ToList(), "MaTheLoai", "TenTheLoai");
            var sanPham = db.Sanphams.Find(maSanPham);
            return View(sanPham);
            
        }

        [Route("SuaSanPham")]
        [HttpPost]
        [ValidateAntiForgeryToken]

        public IActionResult SuaSanPham(Sanpham sanPham)
        {
            if (ModelState.IsValid)
            {
                db.Entry(sanPham).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("DanhMucSanPham", "HomeAdmin");
            }
            return View(sanPham);
        }


        [Route("XoaSanPham")]
        [HttpGet]
        public IActionResult XoaSanPham(int maSanPham)
        {
            var sanPham = db.Sanphams.Find(maSanPham);
            if (sanPham == null)
            {
                return NotFound();
            }
            return View(sanPham); // hiện confirm xóa
        }

        [Route("XoaSanPham")]
        [HttpPost, ActionName("XoaSanPham")]
        [ValidateAntiForgeryToken]
        public IActionResult XoaSanPhamConfirmed(int maSanPham)
        {
            var sanPham = db.Sanphams.Find(maSanPham);
            if (sanPham != null)
            {
                db.Sanphams.Remove(sanPham);
                db.SaveChanges();
            }
            return RedirectToAction("DanhMucSanPham", "HomeAdmin");
        }


        [Route("theloaisanpham")]
        public IActionResult TheLoaiSP()
        {
            var lstTheLoai = db.Theloais.ToList();
            return View(lstTheLoai);
        }

        [Route("ThemTheLoaiMoi")]
        [HttpGet]
        public IActionResult ThemTheLoaiMoi()
        {
            return View();
        }

        [Route("ThemTheLoaiMoi")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ThemTheLoaiMoi(Theloai theLoai)
        {
            if (ModelState.IsValid)
            {
                db.Theloais.Add(theLoai);
                db.SaveChanges();
                return RedirectToAction("TheLoaiSP"); // quay về danh sách thể loại
            }
            return View(theLoai);
        }

        [HttpGet]
        [Route("SuaTheLoai")]
        public IActionResult SuaTheLoai(int maTheLoai)
        {
            var theLoai = db.Theloais.Find(maTheLoai);
            if (theLoai == null)
            {
                return NotFound();
            }
            return View(theLoai); // View sẽ nhận dữ liệu để edit
        }

        [HttpPost]
        [Route("SuaTheLoai")]
        [ValidateAntiForgeryToken]
        public IActionResult SuaTheLoai(Theloai theLoai)
        {
            if (ModelState.IsValid)
            {
                var existing = db.Theloais.Find(theLoai.MaTheLoai);
                if (existing == null)
                {
                    return NotFound();
                }

                // Update field
                existing.TenTheLoai = theLoai.TenTheLoai;
                // Nếu còn trường nào khác thì gán thêm ở đây

                db.SaveChanges();
                return RedirectToAction("TheLoaiSP");
            }
            return View(theLoai);
        }



        [HttpGet]
        [Route("XoaTheLoai")]
        public IActionResult XoaTheLoai(int maTheLoai)
        {
            var theLoai = db.Theloais.Find(maTheLoai);
            if (theLoai == null)
            {
                return NotFound();
            }
            return View(theLoai); // hiện confirm xóa
        }

        [Route("XoaTheLoai")]
        [HttpPost, ActionName("XoaTheLoai")]
        [ValidateAntiForgeryToken]
        public IActionResult XoaTheLoaiConfirmed(int maTheLoai)
        {
            var theLoai = db.Theloais.Find(maTheLoai);
            if (theLoai != null)
            {
                db.Theloais.Remove(theLoai);
                db.SaveChanges();
            }
            return RedirectToAction("TheLoaiSP", "HomeAdmin");
        }



    }
}
