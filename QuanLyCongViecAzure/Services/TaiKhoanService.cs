using QuanLyCongViecAzure.Models;

namespace QuanLyCongViecAzure.Services
{
    public class TaiKhoanService
    {
        private static List<TaiKhoan> _dsTaiKhoan = new List<TaiKhoan>();

        public bool DangKy(string tenDangNhap, string matKhau)
        {
            if (_dsTaiKhoan.Any(u => u.TenDangNhap == tenDangNhap))
                return false;

            _dsTaiKhoan.Add(new TaiKhoan
            {
                TenDangNhap = tenDangNhap,
                MatKhau = matKhau
            });
            return true;
        }

        public TaiKhoan DangNhap(string tenDangNhap, string matKhau)
        {
            return _dsTaiKhoan.FirstOrDefault(u =>
                u.TenDangNhap == tenDangNhap && u.MatKhau == matKhau);
        }
    }
}
