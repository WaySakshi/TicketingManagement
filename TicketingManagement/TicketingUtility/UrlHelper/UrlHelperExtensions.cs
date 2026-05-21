using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace TicketingUtility.UrlHelper
{
    public static class UrlHelperExtensions
    {
        public static string TenantAction(this IUrlHelper urlHelper, string action, string controller, object routeValues = null)
        {
            if (urlHelper == null)
                return string.Empty;

            var httpContext = urlHelper.ActionContext.HttpContext;
            var tenant = httpContext.Items["TenantIdentifier"]?.ToString();

            var values = new RouteValueDictionary(routeValues ?? new { });

            if (!string.IsNullOrWhiteSpace(tenant))
            {
                values["tenant"] = tenant;
            }
            var url = urlHelper.Action(action, controller, values);

            //var abc = string.IsNullOrWhiteSpace(url) ? tenant + $"/{controller}/{action}" : tenant + $"/{controller}/{action}";
            if (controller == "Login")
            {
                return string.IsNullOrWhiteSpace(url) ? url + $"/{controller}/{action}" : url + $"/{controller}/{action}";
            }
            else
            {
                return urlHelper.Action(action, controller, values);
            }
        }
    }
}
