using System.Security.Claims;
using System.Threading.Tasks;
using AutoMapper;
using Bakery.Helpers;
using Bakery.Models;
using Bakery.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bakery.Controllers
{
    public class KhachHangController : Controller
    {
        private readonly QlbbContext db;
        private readonly IMapper _mapper;

        public KhachHangController(QlbbContext context, IMapper mapper)
        {
            db = context;
            _mapper = mapper;
        }
        [HttpGet]
        public IActionResult DangKy()
        {
            return View();
        }

        [HttpPost]
        public IActionResult DangKy(RegisterVM model)
        {
            if (ModelState.IsValid) {
                var khachHang = _mapper.Map<Taikhoan>(model);
                khachHang.RandomKey = MyUtil.GenerateRandomKey();
                khachHang.MatKhau = model.MatKhau.ToMd5Hash(khachHang.RandomKey);
                khachHang.HieuLuc = true;
                khachHang.Role = 0;

                db.Add(khachHang);
                db.SaveChanges();
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        [HttpGet]
        public IActionResult DangNhap(string? ReturnUrl)
        {
            ViewBag.ReturnUrl = ReturnUrl;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> DangNhap(LoginVM model, string? ReturnUrl)
        {
            ViewBag.ReturnUrl = ReturnUrl;
            if (ModelState.IsValid)
            {
                var khacHang = db.Taikhoans.SingleOrDefault(kh => kh.MaTaiKhoan == model.UserName);
                if (khacHang == null)
                {
                    ModelState.AddModelError("loi", "Không có khách hàng này");
                    return View(model);
                }

                if (!(bool)khacHang.HieuLuc)
                {
                    ModelState.AddModelError("loi", "Tài khoản đã bị khóa");
                    return View(model);
                }

                // so sánh mật khẩu dạng thường (plaintext)
                if (khacHang.MatKhau != model.Password)
                {
                    ModelState.AddModelError("loi", "Sai thông tin đăng nhập");
                    return View(model);
                }

                // Tạo claims
                var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Email, khacHang.Email ?? ""),
            new Claim(ClaimTypes.Name, khacHang.HoTen ?? ""),
            new Claim("CustomerID", khacHang.MaTaiKhoan),
            new Claim(ClaimTypes.Role, khacHang.Role == 1 ? "Admin" : "Customer")
        };

                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                await HttpContext.SignInAsync(new ClaimsPrincipal(claimsIdentity));

                // điều hướng theo role
                if (khacHang.Role == 1)
                {
                    return RedirectToAction("Index", "HomeAdmin", new { area = "Admin" });
                }
                else
                {
                    if (Url.IsLocalUrl(ReturnUrl))
                    {
                        return Redirect(ReturnUrl);
                    }
                    return Redirect("/");
                }
            }

            return View(model);
        }


        [Authorize]
        public IActionResult Profile()
        {
            return View();
        }
        [Authorize]
        public async Task<IActionResult> DangXuat()
        {
            await HttpContext.SignOutAsync();
            return Redirect("/");
        }
    }
}
