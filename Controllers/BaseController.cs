using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace CalauanBookNet.Controllers
{
    public class BaseController : Controller
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            base.OnActionExecuting(context);

            ViewData["Layout"] = User.Identity?.IsAuthenticated == true
                ? "_DashboardLayout"
                : "_LandingLayout";
        }
    }
}
