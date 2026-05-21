using AutoMapper;
using Barcode.Filters;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Mvc;
using TicketingBusiness.DesignationService;
using TicketingData.EntityModel;
using TicketingModel.Designation;

public class DesignationController : Controller
{
    private readonly IDesignationService _DesignationService;
    private readonly IMapper _mapper;

    public DesignationController(IDesignationService DesignationService, IMapper mapper)
    {
        _DesignationService = DesignationService;
        _mapper = mapper;
    }
    public IActionResult Index()
    {
        return View();
    }
    public async Task<IActionResult> GetDesignations([DataSourceRequest] DataSourceRequest request)
    {
        Dictionary<string, (string, string)> filters = FilterBuilder.PrepareFilters(request);

        var (data, totalCount) = await _DesignationService.GetAllAsync(filters);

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
        DesignationViewModel model;

        if (id == 0)
        {
            model = new DesignationViewModel { IsActive = true };
        }
        else
        {
            var entity = await _DesignationService.GetByIdAsync(id);
            if (entity == null)
                return NotFound();

            model = _mapper.Map<DesignationViewModel>(entity);
        }

        return PartialView("AddOrEdit", model);
    }
    //[HttpPost]
    //public async Task<IActionResult> AddOrEdit(DesignationViewModel model)
    //{
    //    bool isDuplicate = await _DesignationService.ExistsAsync(model.Name, model.Id);
    //    if (isDuplicate)
    //    {
    //        return Json(new { success = false, message = " Designationname already exists." });
    //    }

    //    if (model.Id == 0)
    //    {
    //        // Create
    //        var entity = _mapper.Map<Designation>(model);
    //        await _DesignationService.AddAsync(entity);
    //        entity.IsActive = model.IsActive;
    //        model.Id = entity.Id;
    //    }
    //    else
    //    {
    //        // Update
    //        var entity = await _DesignationService.GetByIdAsync(model.Id);
    //        if (entity == null)
    //            return Json(new { success = false, message = "Designation not found." });

    //        entity.Name = model.Name;
    //        entity.IsActive = model.IsActive;
    //        entity.CompanyId = model.CompanyId;
    //        entity.BranchId = model.BranchId;
    //        entity.UpdatedOn = DateTime.Now;

    //        await _DesignationService.UpdateAsync(entity);
    //    }

    //    return Json(new { success = true });
    //}

    [HttpPost]
    public async Task<IActionResult> AddOrEdit(DesignationViewModel model)
    {

        //  THEN check duplicate
        bool isDuplicate = await _DesignationService.ExistsAsync(model.Name, model.Id);
        if (isDuplicate)
        {
            return Json(new
            {
                success = false,
                message = "Duplicate Designation Name is not allowed."
            });
        }

        if (model.Id == 0)
        {
            var entity = _mapper.Map<Designation>(model);
            await _DesignationService.AddAsync(entity);
        }
        else
        {
            var entity = await _DesignationService.GetByIdAsync(model.Id);
            if (entity == null)
                return Json(new { success = false, message = "Designation not found." });

            entity.Name = model.Name;
            entity.IsActive = model.IsActive;
            entity.CompanyId = model.CompanyId;
            entity.BranchId = model.BranchId;
            entity.UpdatedOn = DateTime.Now;

            await _DesignationService.UpdateAsync(entity);
        }

        return Json(new { success = true });
    }


    [HttpPost]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var result = await _DesignationService.DeleteAsync(id);

        if (result == -1)
            return Json(new { success = false, message = "Designation is used. Cannot delete." });

        if (result == 0)
            return Json(new { success = false, message = "Designation not found." });

        if (result == 1)
            return Json(new { success = true, message = "deleted successfully." });

        return Json(new { success = false, message = "Something went wrong." });
    }


    public async Task<IActionResult> GetDesignationsdropdown([DataSourceRequest] DataSourceRequest request)
    {
        Dictionary<string, (string, string)> filters = FilterBuilder.PrepareFilters(request);
        filters["IsActive"] = ("true", "=");
        var (data, totalCount) = await _DesignationService.GetAllAsync(filters);

        var result = new DataSourceResult
        {
            Data = data,
            Total = totalCount
        };

        return Json(result);
    }
}
