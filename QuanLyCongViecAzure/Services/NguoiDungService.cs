using QuanLyCongViecAzure.Models;

namespace QuanLyCongViecAzure.Services
{
    public class NguoiDungService
    {
        private static List<NguoiDung> _dsNguoiDung = new();
        private static int _id = 1;

        public bool DangKy(string tenDangNhap, string matKhau)
        {
            if (_dsNguoiDung.Any(x => x.TenDangNhap == tenDangNhap))
                return false; 

            _dsNguoiDung.Add(new NguoiDung
            {
                Id = _id++,
                TenDangNhap = tenDangNhap,
                MatKhau = matKhau 
            });
            return true;
        }

        public NguoiDung? DangNhap(string tenDangNhap, string matKhau)
        {
            return _dsNguoiDung
                .FirstOrDefault(x => x.TenDangNhap == tenDangNhap && x.MatKhau == matKhau);
        }
    }
}
