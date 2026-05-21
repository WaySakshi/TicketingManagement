using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Ticketing.Controllers
{
    public abstract class BaseController : Controller
    {
        protected int CurrentUserId
        {
            get
            {
                var claim = User.FindFirst(ClaimTypes.NameIdentifier);
                return claim != null ? int.Parse(claim.Value) : 0;
            }
        }
        protected string CurrentUserName =>
            User.FindFirstValue(ClaimTypes.Name) ?? string.Empty;

        protected string CurrentTenant =>
            User.FindFirstValue("Tenant") ?? string.Empty;

        protected int? CurrentCompanyId =>
            int.TryParse(User.FindFirstValue("CompanyId"), out var id) ? id : null;

        protected int? CurrentBranchId =>
            int.TryParse(User.FindFirstValue("BranchId"), out var id) ? id : null;

        protected string CurrentUserType => User.FindFirst("UserType")?.Value ?? "";

    }
} 
