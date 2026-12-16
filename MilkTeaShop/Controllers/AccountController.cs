using System.Data.Entity.Core;
using System.Linq;
using System.Web.Mvc;
using MilkTeaShop.Models;

namespace MilkTeaShop.Controllers
{
    public class AccountController : Controller
    {
        private MilkTeaContext db = new MilkTeaContext();

        [HttpGet]
        public ActionResult Login()
        {
            if (Session["UserId"] != null)
                return RedirectToAction("Index", "Product");

            return View();
        }

        [HttpPost]
        public ActionResult Login(string username, string password)
        {
            try
            {
                var u = db.Users.FirstOrDefault(x => x.Username == username
                                                  && x.Password == password);

                if (u == null)
                {
                    ViewBag.Error = "Sai tên đăng nhập hoặc mật khẩu.";
                    return View();
                }

                Session["UserId"] = u.UserId;
                Session["FullName"] = u.FullName;
                return RedirectToAction("Index", "Product");
            }
            catch (EntityException)
            {
                // Không mở được kết nối tới SQL Server / chưa có database
                ViewBag.Error = "Không kết nối được cơ sở dữ liệu. "
                              + "Hãy chạy file Database/setup_2500021410.sql trên SQL Server localhost, rồi tải lại trang.";
                return View();
            }
        }

        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}