using System.Linq;
using System.Net;
using System.Web.Mvc;
using MilkTeaShop.Filters;
using MilkTeaShop.Models;

namespace MilkTeaShop.Controllers
{
    [AuthorizeLogin]  
    public class ProductController : Controller
    {
        private MilkTeaContext db = new MilkTeaContext();

        public ActionResult Index()
        {
            var list = db.Products.OrderBy(p => p.ProductId).ToList();
            return View(list);
        }

        public ActionResult Details(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var p = db.Products.Find(id);
            if (p == null)
                return HttpNotFound();

            return View(p);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}