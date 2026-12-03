using System.Linq;
using System.Web.Mvc;
using MilkTeaShop.Models;

namespace MilkTeaShop.Controllers
{
    public class AccountController : Controller
    {
        // Neu ten class context cua ban khac MilkTeaContext thi doi lai cho dung
        private MilkTeaContext db = new MilkTeaContext();

        [HttpGet]
        public ActionResult Login()
        {
            // Da dang nhap roi thi chuyen thang toi danh sach san pham
            if (Session["UserId"] != null)
                return RedirectToAction("Index", "Product");

            return View();
        }

        [HttpPost]
        public ActionResult Login(string username, string password)
        {
            // LINQ to Entities: tim user khop username + password
            // Dung "var" vi ten class User trung voi thuoc tinh Controller.User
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