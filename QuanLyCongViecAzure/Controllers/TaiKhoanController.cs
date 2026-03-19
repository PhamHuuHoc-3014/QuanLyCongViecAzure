using Microsoft.AspNetCore.Mvc;
using QuanLyCongViecAzure.Services;
using QuanLyCongViecAzure.Models;

namespace QuanLyCongViecAzure.Controllers
{
    public class TaiKhoanController : Controller
    {
        private readonly TaiKhoanService _taiKhoanService;

        public TaiKhoanController(TaiKhoanService taiKhoanService)
        {
            _taiKhoanService = taiKhoanService;
        }

        [HttpGet]
        public IActionResult DangNhap()
        {
            return View();
        }

        [HttpPost]
        public IActionResult DangNhap(string TenDangNhap, string MatKhau)
        {
            var user = _taiKhoanService.DangNhap(TenDangNhap, MatKhau);

            if (user != null)
            {
                HttpContext.Session.SetString("User", TenDangNhap);
                return RedirectToAction("Index", "CongViec");
            }

            ViewBag.ThongBao = "Sai tên đăng nhập hoặc mật khẩu!";
            return View();
        }

        [HttpGet]
        public IActionResult DangKy()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DangKy(DangKyViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            bool result = _taiKhoanService.DangKy(model.TenDangNhap, model.MatKhau);

            if (result)
            {
                TempData["ThongBao"] = "Đăng ký thành công! Vui lòng đăng nhập.";
                return RedirectToAction("DangNhap");
            }

            ViewBag.ThongBao = "Tên đăng nhập đã tồn tại!";
            return View(model);
        }



        public IActionResult DangXuat()
        {
            HttpContext.Session.Remove("User");
            return RedirectToAction("DangNhap");
        }
    }
}
