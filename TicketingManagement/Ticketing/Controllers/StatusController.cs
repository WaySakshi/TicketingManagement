using AutoMapper;
using Barcode.Filters;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Mvc;
using Ticketing.Controllers;
using TicketingBusiness.StatusService;
using TicketingData.EntityModel.Status;
using TicketingModel.Status;

public class StatusController : BaseController
{
    private readonly IStatusService _statusService;
    private readonly IMapper _mapper;

    public StatusController(
        IStatusService statusService,
        IMapper mapper)
    {
        _statusService = statusService;
        _mapper = mapper;
    }

    public IActionResult Index()
    {
        return View();
    }

    public async Task<IActionResult> GetStatuses([DataSourceRequest] DataSourceRequest request)
    {
        Dictionary<string, (string, string)> filters = FilterBuilder.PrepareFilters(request);

        var (data, totalCount) = await _statusService.GetAllAsync(filters);

        var result = new DataSourceResult
        {
            Data = data,
            Total = totalCount
        };

        return Json(result);
    }

    [HttpGet]
    public async Task<IActionResult> AddOrEdit(int id)
    {
        StatusViewModel model;

        if (id == 0)
        {
            model = new StatusViewModel { IsActive = true };
        }
        else
        {
            var entity = await _statusService.GetByIdAsync(id);
            if (entity == null)
                return NotFound();

            model = _mapper.Map<StatusViewModel>(entity);
        }

        return PartialView("AddOrEdit", model);
    }

    [HttpPost]
    public async Task<IActionResult> AddOrEdit(StatusViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return Json(new
            {
                success = false,
                message = "Invalid status data."
            });
        }

        bool isDuplicate = await _statusService.ExistsAsync(model.Name, model.Id);
        if (isDuplicate)
        {
            return Json(new { success = false, message = "Status name already exists." });
        }

        if (model.Id == 0)
        {
            // Create
            var entity = _mapper.Map<Status>(model);
            entity.CreatedOn = DateTime.Now;
            entity.CreatedBy = CurrentUserId;
            entity.IsActive = model.IsActive;

            await _statusService.AddAsync(entity);
            model.Id = entity.Id;
        }
        else
        {
            // Update
            var entity = await _statusService.GetByIdAsync(model.Id);
            if (entity == null)
                return Json(new { success = false, message = "Status not found." });

            entity.Name = model.Name;
            entity.CompanyId = model.CompanyId;
            entity.BranchId = model.BranchId;
            entity.IsActive = model.IsActive;
            entity.UpdatedBy = CurrentUserId;
            entity.UpdatedOn = DateTime.Now;

            await _statusService.UpdateAsync(entity);
        }

        return Json(new { success = true });
    }

    [HttpPost]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var result = await _statusService.DeleteAsync(id);

        if (result == -1)
            return Json(new { success = false, message = "Status is used. Cannot delete." });

        if (result == 0)
            return Json(new { success = false, message = "Status not found." });

        if (result == 1)
            return Json(new { success = true, message = "Deleted successfully." });

        return Json(new { success = false, message = "Something went wrong." });
    }

    public async Task<IActionResult> GetStatusesDropdown([DataSourceRequest] DataSourceRequest request)
    {
        Dictionary<string, (string, string)> filters = FilterBuilder.PrepareFilters(request);
        filters["IsActive"] = ("true", "=");

        var (data, totalCount) = await _statusService.GetAllAsync(filters);

        var result = new DataSourceResult
        {
            Data = data,
            Total = totalCount
        };

        return Json(result);
    }
}
