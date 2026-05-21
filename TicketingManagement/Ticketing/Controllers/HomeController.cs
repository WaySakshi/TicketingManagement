using Barcode.Models;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using TicketingBusiness.TicketService;
using TicketingModel.Item;
using TicketingModel.TicketDetails;

namespace Ticketing.Controllers
{
    public class HomeController : BaseController
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ITicketService _ticketService;

        public HomeController(ILogger<HomeController> logger, ITicketService ticketService)
        {
            _logger = logger;
            _ticketService = ticketService;
        }
        public async Task<IActionResult> Index()
        {
            ViewBag.Tenant = CurrentTenant;
            var stats = await _ticketService.GetDashboardStatsAsync(CurrentUserType, CurrentUserId);
            return View(stats);
        }

        [AllowAnonymous]
        public IActionResult Index2()
        {
            return View();
        }
        public IActionResult Report()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetTicketStatus(string fromDate, string toDate)
        {
            var data = await _ticketService.GetTicketStatusAsync(fromDate, toDate);
            return Json(data);
        }

        // -------------------------------------------------------
        // 1. Pending Tickets — No date filter
        // -------------------------------------------------------

        [HttpPost]
        public async Task<IActionResult> GetPendingTicketsByType(
            [DataSourceRequest] DataSourceRequest request)
        {
            var data = await _ticketService.GetPendingTicketsByTypeAsync();
            return Json(data.ToDataSourceResult(request));
        }

        // Partial popup ke liye
        [HttpGet]
        public async Task<IActionResult> GetPendingDepartmentsByType(string complainType)
        {
            var data = await _ticketService.GetPendingDepartmentsByTypeAsync(complainType);
            return PartialView("_PendingDepartmentsPartial", data);
        }

        // -------------------------------------------------------
        // 2. Top 5 Breakdowns — With date filter
        // -------------------------------------------------------
        [HttpPost]
        public async Task<IActionResult> GetBreakdowns(
            [DataSourceRequest] DataSourceRequest request,
            DateTime? fromDate,
            DateTime? toDate)
        {
            var from = fromDate ?? DateTime.Today.AddDays(-7);
            var to = toDate ?? DateTime.Today;
            var data = await _ticketService.GetTop5BreakdownsAsync(from, to);
            return Json(data.ToDataSourceResult(request));
        }

        // -------------------------------------------------------
        // 3. Machine Wise Downtime — With date filter
        // -------------------------------------------------------
        [HttpPost]
        public async Task<IActionResult> GetMachineDowntime(
            [DataSourceRequest] DataSourceRequest request,
            DateTime? fromDate,
            DateTime? toDate)
        {
            var from = fromDate ?? DateTime.Today.AddDays(-7);
            var to = toDate ?? DateTime.Today;
            var data = await _ticketService.GetMachineWiseDowntimeAsync(from, to);
            return Json(data.ToDataSourceResult(request));
        }

        // -------------------------------------------------------
        // 4. Equipment Availability — With date filter
        // -------------------------------------------------------
        [HttpPost]
        public async Task<IActionResult> GetEquipmentAvailability(
            [DataSourceRequest] DataSourceRequest request,
            DateTime? fromDate,
            DateTime? toDate)
        {
            var from = fromDate ?? DateTime.Today.AddDays(-7);
            var to = toDate ?? DateTime.Today;
            var data = await _ticketService.GetEquipmentAvailabilityAsync(from, to);
            return Json(data.ToDataSourceResult(request));
        }


    }
}
