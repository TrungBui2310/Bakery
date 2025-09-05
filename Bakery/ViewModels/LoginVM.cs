using System.ComponentModel.DataAnnotations;

namespace Bakery.ViewModels
{
    public class LoginVM
    {
        [Display(Name ="Tên đăng nhập")]
        [Required(ErrorMessage ="Không đượcc để trống!")]
        public string UserName {  get; set; }

        [Display(Name = "Mật khẩu")]
        [Required(ErrorMessage = "Không đượcc để trống!")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}
