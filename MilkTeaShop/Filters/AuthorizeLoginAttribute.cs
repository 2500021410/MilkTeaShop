using System.Web.Mvc;
using System.Web.Routing;

namespace MilkTeaShop.Filters
{
    // Gan [AuthorizeLogin] len Controller/Action can dang nhap moi vao duoc
    public class AuthorizeLoginAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (filterContext.HttpContext.Session["UserId"] == null)
            {
                filterContext.Result = new RedirectToRouteResult(
                    new RouteValueDictionary(new { controller = "Account", action = "Login" }));
            }
        }
    }
}