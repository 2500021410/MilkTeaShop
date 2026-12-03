using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using MilkTeaShop.Filters;
using MilkTeaShop.Models;

namespace MilkTeaShop.Controllers
{
    [AuthorizeLogin]
    public class OrderController : Controller
    {
        private MilkTeaContext db = new MilkTeaContext();

        // Thanh toan: ghi gio hang trong Session vao DB, xoa gio, chuyen sang hoa don
        [HttpPost]
        public ActionResult Checkout()
        {
            var cart = Session["Cart"] as List<CartItem>;
            if (cart == null || cart.Count == 0)
                return RedirectToAction("Index", "Cart");

            int userId = (int)Session["UserId"];

            var order = new Order
            {
                UserId = userId,
                OrderDate = DateTime.Now,
                TotalAmount = cart.Sum(i => i.Price * i.Quantity)
            };

            foreach (var i in cart)
            {
                order.OrderDetails.Add(new OrderDetail
                {
                    ProductId = i.ProductId,
                    Price = i.Price,          // luu gia tai thoi diem mua
                    Quantity = i.Quantity
                });
            }

            db.Orders.Add(order);
            db.SaveChanges();                 // luu Orders + OrderDetails trong 1 giao dich

            Session.Remove("Cart");           // thanh toan xong thi xoa gio hang

            return RedirectToAction("Invoice", new { id = order.OrderId });
        }

        // Man hinh hoa don (chi xem duoc hoa don cua chinh minh)
        public ActionResult Invoice(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            int userId = (int)Session["UserId"];
            int orderId = id.Value;

            var order = db.Orders
                          .Include("OrderDetails.Product")
                          .FirstOrDefault(o => o.OrderId == orderId && o.UserId == userId);

            if (order == null)
                return HttpNotFound();

            return View(order);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}