using System.ComponentModel.DataAnnotations;

namespace Bakery.ViewModels
{
    public class RegisterVM
    {
        [Required(ErrorMessage ="Không được để trống!")]
        [Display(Name ="Mã đăng nhập")]
        public string MaTaiKhoan { get; set; }
        [Required(ErrorMessage = "Không được để trống!")]
        [Display(Name = "Họ và tên")]
        public string HoTen { get; set; }
        [Required(ErrorMessage = "Không được để trống!")]
        [DataType(DataType.Password)]
        [Display(Name = "Mật khẩu")]
        public string MatKhau { get; set; }
        [Required(ErrorMessage = "Không được để trống!")]
        [Display(Name = "Địa chỉ")]
        public string DiaChi { get; set; }
        [Required(ErrorMessage = "Không được để trống!")]
        [Display(Name = "Số điện thoại")]
        public string SoDienThoai { get; set; }
        [EmailAddress(ErrorMessage = "Không đúng định dạng!")]
        [Display(Name = "Email")]
        public string Email { get; set; }
        
    }
}
