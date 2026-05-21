using AutoMapper;
using Barcode.Filters;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Mvc;
using TicketingBusiness.PriorityService;
using TicketingData.EntityModel;
using TicketingModel.Priority;

public class PriorityController : Controller
{
    private readonly IPriorityService _PriorityService;
    private readonly IMapper _mapper;

    public PriorityController(IPriorityService PriorityService, IMapper mapper)
    {
        _PriorityService = PriorityService;
        _mapper = mapper;
    }
    public IActionResult Index()
    {
        return View();
    }
    public async Task<IActionResult> GetPrioritys([DataSourceRequest] DataSourceRequest request)
    {
        Dictionary<string, (string, string)> filters = FilterBuilder.PrepareFilters(request);

        var (data, totalCount) = await _PriorityService.GetAllAsync(filters);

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
        PriorityViewModel model;

        if (id == 0)
        {
            model = new PriorityViewModel { IsActive = true };
        }
        else
        {
            var entity = await _PriorityService.GetByIdAsync(id);
            if (entity == null)
                return NotFound();

            model = _mapper.Map<PriorityViewModel>(entity);
        }

        return PartialView("AddOrEdit", model);
    }
    [HttpPost]
    public async Task<IActionResult> AddOrEdit(PriorityViewModel model)
    {
        bool isDuplicate = await _PriorityService.ExistsAsync(model.Name, model.Id);
        if (isDuplicate)
        {
            return Json(new { success = false, message = " Priorityname already exists." });
        }

        if (model.Id == 0)
        {
            // Create
            var entity = _mapper.Map<Priority>(model);
            await _PriorityService.AddAsync(entity);
            entity.IsActive = model.IsActive;
            model.Id = entity.Id;
        }
        else
        {
            // Update
            var entity = await _PriorityService.GetByIdAsync(model.Id);
            if (entity == null)
                return Json(new { success = false, message = "Priority not found." });

            entity.Name = model.Name;
            entity.IsActive = model.IsActive;
            entity.CompanyId = model.CompanyId;
            entity.BranchId = model.BranchId;
            entity.UpdatedOn = DateTime.Now;

            await _PriorityService.UpdateAsync(entity);
        }

        return Json(new { success = true });
    }

    [HttpPost]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var result = await _PriorityService.DeleteAsync(id);

        if (result == -1)
            return Json(new { success = false, message = "Priority is used. Cannot delete." });

        if (result == 0)
            return Json(new { success = false, message = "Priority not found." });

        if (result == 1)
            return Json(new { success = true, message = "deleted successfully." });

        return Json(new { success = false, message = "Something went wrong." });
    }


    public async Task<IActionResult> GetPrioritysdropdown([DataSourceRequest] DataSourceRequest request)
    {
        Dictionary<string, (string, string)> filters = FilterBuilder.PrepareFilters(request);
        filters["IsActive"] = ("true", "=");
        var (data, totalCount) = await _PriorityService.GetAllAsync(filters);

        var result = new DataSourceResult
        {
            Data = data,
            Total = totalCount
        };

        return Json(result);
    }
}
