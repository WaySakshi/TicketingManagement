using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Mvc;
using TicketingBusiness.DepartmentService;
using TicketingBusiness.HolidayService;
using TicketingModel.Holiday;

namespace Ticketing.Controllers
{
    public class HolidayController : BaseController
    {
        private readonly IHolidayService _holidayService;
        private readonly IDepartmentService _DepartmentService;

        public HolidayController(IHolidayService holidayService, IDepartmentService DepartmentService)
        {
            _holidayService = holidayService;
            _DepartmentService = DepartmentService;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<JsonResult> GetHolidayList([DataSourceRequest] DataSourceRequest request)
        {   
            var data = await _holidayService.GetAllForScheduler();
            return Json(data.ToDataSourceResult(request));
        }

        [HttpPost]
        public async Task<JsonResult> Create([DataSourceRequest] DataSourceRequest request, HolidaySchedulerViewModel model)
        {
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
            model.Workstation = HttpContext.Connection.RemoteIpAddress?.ToString(); 

            var result = await _holidayService.CreateAsync(model, CurrentUserId, ip);

            return Json(new[] { result }.ToDataSourceResult(request, ModelState));
        }

        [HttpPost]
        public async Task<JsonResult> Edit([DataSourceRequest] DataSourceRequest request, HolidaySchedulerViewModel model)
        {
            var ip = HttpContext.Connection.RemoteIpAddress.ToString();

            var result = await _holidayService.UpdateAsync(model, CurrentUserId, ip);

            return Json(new[] { result }.ToDataSourceResult(request, ModelState));
        }

        [HttpPost]
        public async Task<JsonResult> Delete([DataSourceRequest] DataSourceRequest request, HolidaySchedulerViewModel model)
        {
            await _holidayService.DeleteAsync(model.Id);
            return Json(new[] { model }.ToDataSourceResult(request, ModelState));
        }
        [HttpGet]
        public async Task<IActionResult> GetDepartmentsdropdown()
        {
            Dictionary<string, (string, string)> filters = new();

            var (data, totalCount) = await _DepartmentService.GetAllAsync(filters);

            var result = data.Select(d => new
            {
                Id = d.Id,
                Name = d.Name
            });

            return Json(result);
        }
        public IActionResult Holiday()
        {
            return View();
        }
    }
}
