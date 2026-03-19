using Microsoft.AspNetCore.Mvc;

namespace QuanLyCongViecAzure.Controllers
{
    public class BaseController : Controller
    {

        protected bool DaDangNhap
        {
            get
            {
                return !string.IsNullOrEmpty(HttpContext.Session.GetString("User"));
            }
        }
    }
}
