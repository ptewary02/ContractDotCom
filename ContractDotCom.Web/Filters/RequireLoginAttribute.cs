using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ContractDotCom.Web.Filters
{
    /// <summary>
    /// Redirects anonymous users to the login screen. Applied to CETController
    /// since only authenticated users may manage employee records.
    /// </summary>
    public class RequireLoginAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var email = context.HttpContext.Session.GetString("UserEmail");
            if (string.IsNullOrEmpty(email))
            {
                context.Result = new RedirectToActionResult("AuthenticateUser", "User", null);
            }
            base.OnActionExecuting(context);
        }
    }
}
