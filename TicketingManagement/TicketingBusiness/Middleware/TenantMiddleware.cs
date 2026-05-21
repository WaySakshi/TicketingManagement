//using BarcodeBusiness.TenantServices;
//using Microsoft.AspNetCore.Http;

//namespace BarcodeBusiness.Middleware
//{
//    public class TenantMiddleware
//    {
//        private readonly RequestDelegate _next;
//        public TenantMiddleware(RequestDelegate next)
//        {
//            _next = next;
//        }
//        public async Task InvokeAsync(HttpContext context, ITenantService tenantService)
//        {
//            var pathSegments = context.Request.Path.Value?.Split('/', StringSplitOptions.RemoveEmptyEntries);

//            if (pathSegments != null && pathSegments.Length > 0)
//            {
//                var tenantIdentifier = pathSegments[0];

//                var tenant = await tenantService.GetTenantByIdentifierAsync(tenantIdentifier);

//                if (tenant != null)
//                {
//                    context.Items["Tenant"] = tenant;
//                    context.Items["TenantIdentifier"] = tenant.Identifier;
//                }
//                else
//                {
//                    context.Response.Redirect("/");
//                    return;
//                }
//            }
//            await _next(context);
//        }
//    }
//}


using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using TicketingBusiness.TenantServices;

namespace TicketingBusiness.Middleware
{
    public class TenantMiddleware
    {
        private readonly RequestDelegate _next;

        public TenantMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, ITenantService tenantService)
        {
            var pathSegments = context.Request.Path.Value?.Split('/', StringSplitOptions.RemoveEmptyEntries);

            if (pathSegments != null && pathSegments.Length > 0)
            {
                var tenantIdentifier = pathSegments[0];

                var tenant = await tenantService.GetTenantByIdentifierAsync(tenantIdentifier);

                if (tenant != null)
                {
                    // Store tenant in HttpContext
                    context.Items["Tenant"] = tenant;
                    context.Items["TenantIdentifier"] = tenant.Identifier;


                    if (context.User.Identity?.IsAuthenticated == true)
                    {
                        var userTenant = context.User.Claims
                            .FirstOrDefault(c => c.Type == "Tenant")?.Value;

                        // If user logged in for different tenant → force logout
                        if (!string.Equals(userTenant, tenantIdentifier, StringComparison.OrdinalIgnoreCase))
                        {
                            await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                            context.Response.Redirect($"/{tenantIdentifier}/Login");
                            return;
                        }
                    }
                }
                else
                {
                    context.Response.Redirect("/");
                    return;
                }
            }
            await _next(context);
        }
    }
}

