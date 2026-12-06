using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using MilkTeaShop.Filters;
using MilkTeaShop.Models;

namespace MilkTeaShop.Controllers
{
    [AuthorizeLogin]
    public class CartController : Controller
    {
        private MilkTeaContext db = new MilkTeaContext();

        private List<CartItem> GetCart()
        {
            var cart = Session["Cart"] as List<CartItem>;
            if (cart == null)
            {
                cart = new List<CartItem>();
                Session["Cart"] = cart;
            }
            return cart;
        }

        public ActionResult Index()
        {
            return View(GetCart());
        }

        [HttpPost]
        public ActionResult Add(int id)
        {
            var p = db.Products.Find(id);
            if (p == null)
                return HttpNotFound();

            var cart = GetCart();
            var item = cart.FirstOrDefault(i => i.ProductId == id);

            if (item == null)
            {
                cart.Add(new CartItem
                {
                    ProductId = p.ProductId,
                    Name = p.Name,
                    Price = p.Price,
                    Quantity = 1
                });
            }
            else
            {
                item.Quantity++;  
            }

            return RedirectToAction("Index");
        }


        [HttpPost]
        public ActionResult Remove(int id)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(i => i.ProductId == id);
            if (item != null)
                cart.Remove(item);

            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}