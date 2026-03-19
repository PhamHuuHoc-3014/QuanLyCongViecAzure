using Microsoft.AspNetCore.Mvc;
using QuanLyCongViecAzure.Services;

namespace QuanLyCongViecAzure.Controllers
{
    public class CongViecController : BaseController
    {
        private readonly CongViecService _service;

        public CongViecController(CongViecService service)
        {
            _service = service;
        }

        public IActionResult Index()
        {
            if (!DaDangNhap) return RedirectToAction("DangNhap", "TaiKhoan");

            var ds = _service.LayTatCa();
            return View(ds);
        }

        [HttpPost]
        public IActionResult Them(string ten)
        {
            if (!DaDangNhap) return RedirectToAction("DangNhap", "TaiKhoan");

            if (!string.IsNullOrWhiteSpace(ten))
                _service.Them(ten);

            return RedirectToAction("Index");
        }

        public IActionResult DoiTrangThai(int id)
        {
            if (!DaDangNhap) return RedirectToAction("DangNhap", "TaiKhoan");

            _service.DoiTrangThai(id);
            return RedirectToAction("Index");
        }

        public IActionResult Xoa(int id)
        {
            if (!DaDangNhap) return RedirectToAction("DangNhap", "TaiKhoan");

            _service.Xoa(id);
            return RedirectToAction("Index");
        }
    }
}
