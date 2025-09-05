using System.Collections.Generic;
using Bakery.Helpers;
using Bakery.Models;
using Bakery.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Bakery.Controllers
{
    public class CartController : Controller
    {
        private readonly QlbbContext db;
        public CartController(QlbbContext context)
        {
            db = context;

        }

        const string CART_KEY = "MYCART";
        public List<CartItem> Cart => HttpContext.Session.Get<List<CartItem>>(CART_KEY) ?? new List<CartItem>();
        public IActionResult Index()
        {
            return View(Cart);
        }
        [HttpPost]
        public IActionResult AddToCart(int id, int quantity = 1)
        {
            var gioHang = Cart;
            var item = gioHang.SingleOrDefault(p => p.MaSanPham == id);
            if (item == null)
            {
                var hangHoa = db.Sanphams.SingleOrDefault(p => p.MaSanPham == id);
                if (hangHoa == null)
                {
                    TempData["Message"] = $"Không tìm thấy hàng có mã {id}";
                    return Redirect("/404");
                }
                item = new CartItem
                {
                    MaSanPham = hangHoa.MaSanPham,
                    TenSanPham = hangHoa.TenSanPham,
                    GiaBan = (double)(hangHoa.GiaBan ?? 0),
                    AnhMinhHoa = hangHoa.AnhMinhHoa ?? string.Empty,
                    SoLuong = quantity

                };
                gioHang.Add(item);
            }
            else
            {
                item.SoLuong += quantity;
            }
            HttpContext.Session.Set(CART_KEY, gioHang);
            return RedirectToAction("Index");
        }
        public IActionResult RemoveCart(int id)
        {
            var gioHang = Cart;
            var item = gioHang.SingleOrDefault(p => p.MaSanPham == id);
            if (item != null)
            {
                gioHang.Remove(item);
                HttpContext.Session.Set(CART_KEY, gioHang);
            }
            return RedirectToAction("Index");
        }

        [Authorize]
        [HttpGet]
        public IActionResult CheckOut()
        {
            var cart = HttpContext.Session.Get<List<CartItem>>(CART_KEY) ?? new List<CartItem>();

            var vm = new CheckoutVM
            {
                CartItems = cart
            };

            return View(vm);
        }


        [Authorize]
        [HttpPost]
        public IActionResult CheckOut(CheckoutVM model)
        {
            var cart = HttpContext.Session.Get<List<CartItem>>(CART_KEY) ?? new List<CartItem>();

            if (ModelState.IsValid)
            {
                var customerId = HttpContext.User.Claims
                    .SingleOrDefault(p => p.Type == "CustomerID")?.Value;

                var hoadon = new Donhang
                {
                    MaTaiKhoan = customerId,
                    NguoiNhan = model.NguoiNhan,
                    DiaChiNhan = model.DiaChiNhan,
                    SoDienThoai = model.SoDienThoai,
                    NgayDat = DateOnly.FromDateTime(DateTime.Now),
                    MaPhuongThucThanhToan = 1,
                    TrangThai = "Chưa xử lý"
                };
                hoadon.MaDonHang = 0; // reset về 0 để EF tự sinh identity

                using (var transaction = db.Database.BeginTransaction())
                {
                    try
                    {
                        db.Add(hoadon);
                        db.SaveChanges();

                        var cthd = new List<Chitietdonhang>();

                        foreach (var item in cart)   // ✅ dùng cart lấy từ session
                        {
                            // Lấy sản phẩm từ DB
                            var sp = db.Sanphams.SingleOrDefault(s => s.MaSanPham == item.MaSanPham);
                            if (sp == null)
                                throw new Exception($"Không tìm thấy sản phẩm ID {item.MaSanPham}");

                            if (sp.SLTonKho < item.SoLuong)
                                throw new Exception($"Sản phẩm {sp.TenSanPham} không đủ hàng trong kho");

                            // Trừ tồn kho
                            sp.SLTonKho -= item.SoLuong;
                            db.Update(sp);

                            // Thêm chi tiết đơn hàng
                            cthd.Add(new Chitietdonhang
                            {
                                MaDonHang = hoadon.MaDonHang,
                                SoLuong = item.SoLuong,
                                ThanhTien = (decimal?)item.ThanhTien,
                                MaSanPham = item.MaSanPham,
                            });
                        }

                        db.AddRange(cthd);
                        db.SaveChanges();

                        transaction.Commit();

                        HttpContext.Session.Set<List<CartItem>>(CART_KEY, new List<CartItem>());

                        return RedirectToAction("Success");
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();

                        var errorMsg = ex.InnerException?.Message ?? ex.Message;
                        Console.WriteLine("❌ Lỗi khi lưu đơn hàng: " + errorMsg);

                        ModelState.AddModelError("", "Có lỗi khi đặt hàng: " + errorMsg);
                    }
                }
            }

            // Nếu fail thì load lại giỏ hàng
            model.CartItems = cart;
            return View(model);
        }







        public IActionResult Success()
        {
            return View();
        }



    }
}
