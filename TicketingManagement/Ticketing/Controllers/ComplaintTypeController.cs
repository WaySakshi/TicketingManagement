using AutoMapper;
using Barcode.Filters;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Mvc;
using Ticketing.Controllers;
using TicketingBusiness.ComplaintTypeService;
using TicketingData.EntityModel;
using TicketingModel.ComplaintType;

public class ComplaintTypeController : BaseController
{
    private readonly IComplaintTypeService _ComplaintTypeService;
    private readonly IMapper _mapper;

    public ComplaintTypeController(IComplaintTypeService ComplaintTypeService, IMapper mapper)
    {
        _ComplaintTypeService = ComplaintTypeService;
        _mapper = mapper;
    }
    public IActionResult Index()
    {
        return View();
    }
    public async Task<IActionResult> GetComplaintTypes([DataSourceRequest] DataSourceRequest request)
    {
        Dictionary<string, (string, string)> filters = FilterBuilder.PrepareFilters(request);

        var (data, totalCount) = await _ComplaintTypeService.GetAllAsync(filters);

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
        ComplaintTypeViewModel model;

        if (id == 0)
        {
            model = new ComplaintTypeViewModel { IsActive = true };
        }
        else
        {
            var entity = await _ComplaintTypeService.GetByIdAsync(id);
            if (entity == null)
                return NotFound();

            model = _mapper.Map<ComplaintTypeViewModel>(entity);
        }

        return PartialView("AddOrEdit", model);
    }
    [HttpPost]
    public async Task<IActionResult> AddOrEdit(ComplaintTypeViewModel model)
    {
        bool isDuplicate = await _ComplaintTypeService.ExistsAsync(model.Name, model.Id);
        if (isDuplicate)
        {
            return Json(new { success = false, message = " ComplaintTypename already exists." });
        }

        if (model.Id == 0)
        {
            //Create
            var entity = _mapper.Map<ComplaintType>(model);
            entity.Code = await _ComplaintTypeService.GenerateCodeAsync();
            entity.CreatedOn = DateTime.Now;
            entity.CreatedBy = CurrentUserId;
            await _ComplaintTypeService.AddAsync(entity);
            entity.IsActive = model.IsActive;
            model.Id = entity.Id;
        }
        else
        {
            // Update
            var entity = await _ComplaintTypeService.GetByIdAsync(model.Id);
            if (entity == null)
                return Json(new { success = false, message = "ComplaintType not found." });

            entity.Name = model.Name;
            entity.CompanyId = model.CompanyId;
            entity.BranchId = model.BranchId;
            entity.IsActive = model.IsActive;
            entity.Code = model.Code;
            entity.UpdatedOn = DateTime.Now;

            await _ComplaintTypeService.UpdateAsync(entity);
        }

        return Json(new { success = true });
    }

    [HttpPost]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var result = await _ComplaintTypeService.DeleteAsync(id);

        if (result == -1)
            return Json(new { success = false, message = "ComplaintType is used. Cannot delete." });

        if (result == 0)
            return Json(new { success = false, message = "ComplaintType not found." });

        if (result == 1)
            return Json(new { success = true, message = "deleted successfully." });

        return Json(new { success = false, message = "Something went wrong." });
    }


    public async Task<IActionResult> GetComplaintTypesdropdown([DataSourceRequest] DataSourceRequest request)
    {
        Dictionary<string, (string, string)> filters = FilterBuilder.PrepareFilters(request);
        filters["IsActive"] = ("true", "=");
        var (data, totalCount) = await _ComplaintTypeService.GetAllAsync(filters);

        var result = new DataSourceResult
        {
            Data = data,
            Total = totalCount
        };
        return Json(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAllBreakdown()
    {
        var data = await _ComplaintTypeService.GetAllBreakdownAsync();
        return Json(data);
    }

    public async Task<IActionResult> GetFilterComplaintTypesdropdown([DataSourceRequest] DataSourceRequest request, int machineId)
    {
        Dictionary<string, (string, string)> filters = FilterBuilder.PrepareFilters(request);
        filters["IsActive"] = ("true", "=");
        var (data, totalCount) = await _ComplaintTypeService.GetAllFilterAsync(filters, machineId);

        return Json(new DataSourceResult
        {
            Data = data,
            Total = totalCount
        });
    }
}
