using AutoMapper;
using Barcode.Filters;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Mvc;
using TicketingBusiness.DepartmentService;
using TicketingData.EntityModel;
using TicketingModel.Department;

public class DepartmentController : Controller
{
    private readonly IDepartmentService _DepartmentService;
    private readonly IMapper _mapper;

    public DepartmentController(IDepartmentService DepartmentService, IMapper mapper)
    {
        _DepartmentService = DepartmentService;
        _mapper = mapper;
    }
    public IActionResult Index()
    {
        return View();
    }
    public async Task<IActionResult> GetDepartments([DataSourceRequest] DataSourceRequest request)
    {
        Dictionary<string, (string, string)> filters = FilterBuilder.PrepareFilters(request);

        var (data, totalCount) = await _DepartmentService.GetAllAsync(filters);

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
        DepartmentViewModel model;

        if (id == 0)
        {
            model = new DepartmentViewModel { IsActive = true };
        }
        else
        {
            var entity = await _DepartmentService.GetByIdAsync(id);
            if (entity == null)
                return NotFound();

            model = _mapper.Map<DepartmentViewModel>(entity);
        }

        return PartialView("AddOrEdit", model);
    }
    [HttpPost]
    public async Task<IActionResult> AddOrEdit(DepartmentViewModel model)
    {
        bool isDuplicate = await _DepartmentService.ExistsAsync(model.Name, model.Id);
        if (isDuplicate)
        {
            return Json(new { success = false, message = " Departmentname already exists." });
        }

        if (model.Id == 0)
        {
            // Create
            var entity = _mapper.Map<Department>(model);
            await _DepartmentService.AddAsync(entity);
            entity.IsActive = model.IsActive;
            model.Id = entity.Id;
        }
        else
        {
            // Update
            var entity = await _DepartmentService.GetByIdAsync(model.Id);
            if (entity == null)
                return Json(new { success = false, message = "Department not found." });

            entity.Name = model.Name;
            entity.IsActive = model.IsActive;
            entity.CompanyId = model.CompanyId;
            entity.BranchId = model.BranchId;
            entity.UpdatedOn = DateTime.Now;

            await _DepartmentService.UpdateAsync(entity);
        }

        return Json(new { success = true });
    }

    [HttpPost]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var result = await _DepartmentService.DeleteAsync(id);

        if (result == -1)
            return Json(new { success = false, message = "Department is used. Cannot delete." });

        if (result == 0)
            return Json(new { success = false, message = "Department not found." });

        if (result == 1)
            return Json(new { success = true, message = "deleted successfully." });

        return Json(new { success = false, message = "Something went wrong." });
    }


    public async Task<IActionResult> GetDepartmentsdropdown([DataSourceRequest] DataSourceRequest request)
    {
        Dictionary<string, (string, string)> filters = FilterBuilder.PrepareFilters(request);
        filters["IsActive"] = ("true", "=");
        var (data, totalCount) = await _DepartmentService.GetAllAsync(filters);

        var result = new DataSourceResult
        {
            Data = data,
            Total = totalCount
        };

        return Json(result);
    }
}
