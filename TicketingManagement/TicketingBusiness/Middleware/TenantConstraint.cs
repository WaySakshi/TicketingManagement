using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace TicketingBusiness.Middleware
{
    public class TenantConstraint : IRouteConstraint
    {
        private readonly IEnumerable<string> _tenants;

        public TenantConstraint(IEnumerable<string> tenants)
        {
            _tenants = tenants ?? throw new ArgumentNullException(nameof(tenants));
        }
        public bool Match(HttpContext httpContext, IRouter route, string routeKey,
                          RouteValueDictionary values, RouteDirection routeDirection)
       {
            if (!values.TryGetValue(routeKey, out var value))
                return false;

            var tenant = value?.ToString();
            return !string.IsNullOrEmpty(tenant)
                   && _tenants.Contains(tenant, StringComparer.OrdinalIgnoreCase);
        }
    }
}
