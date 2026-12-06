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