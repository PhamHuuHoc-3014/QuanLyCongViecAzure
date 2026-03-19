using System.ComponentModel.DataAnnotations;

namespace QuanLyCongViecAzure.Models
{
    public class DangKyViewModel
    {
        [Required(ErrorMessage = "Tên đăng nhập không được bỏ trống")]
        public string TenDangNhap { get; set; }

        [Required(ErrorMessage = "Mật khẩu không được bỏ trống")]
        [DataType(DataType.Password)]
        public string MatKhau { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập lại mật khẩu")]
        [DataType(DataType.Password)]
        [Compare("MatKhau", ErrorMessage = "Mật khẩu nhập lại không khớp")]
        public string XacNhanMatKhau { get; set; }
    }
}
