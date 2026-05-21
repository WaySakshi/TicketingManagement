using AutoMapper;
using Barcode.Filters;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Mvc;
using TicketingBusiness.RoleService;
using TicketingData.EntityModel;
using TicketingModel.RoleModel;

public class RoleController : Controller
{
    private readonly IRoleService _roleService;
    private readonly IMapper _mapper;

    public RoleController(IRoleService roleService, IMapper mapper)
    {
        _roleService = roleService;
        _mapper = mapper;
    }
    public IActionResult Index()
    {
        return View();
    }
    public async Task<IActionResult> GetRoles([DataSourceRequest] DataSourceRequest request)
    {
        Dictionary<string, (string, string)> filters = FilterBuilder.PrepareFilters(request);

        var (data, totalCount) = await _roleService.GetAllAsync(filters);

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
        RoleViewModel model;

        if (id == 0)
        {
            model = new RoleViewModel { IsActive = true };
        }
        else
        {
            var entity = await _roleService.GetByIdAsync(id);
            if (entity == null)
                return NotFound();

            model = _mapper.Map<RoleViewModel>(entity);
        }

        return PartialView("AddOrEdit", model);
    }
    [HttpPost]
    public async Task<IActionResult> AddOrEdit(RoleViewModel model)
    {
        bool isDuplicate = await _roleService.ExistsAsync(model.RoleName, model.Id);
        if (isDuplicate)
        {
            return Json(new { success = false, message = " rolename already exists." });
        }

        if (model.Id == 0)
        {
            // Create
            var entity = _mapper.Map<Role>(model);
            await _roleService.AddAsync(entity);
            entity.IsActive = model.IsActive;
            model.Id = entity.Id;
        }
        else
        {
            // Update
            var entity = await _roleService.GetByIdAsync(model.Id);
            if (entity == null)
                return Json(new { success = false, message = "Role not found." });

            entity.RoleName = model.RoleName;
            entity.IsActive = model.IsActive;
            entity.CompanyId = model.CompanyId;
            entity.BranchId = model.BranchId;
            entity.UpdatedDate = DateTime.Now;

            await _roleService.UpdateAsync(entity);
        }

        return Json(new { success = true });
    }

    [HttpPost]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var result = await _roleService.DeleteAsync(id);

        if (result == -1)
            return Json(new { success = false, message = "Role is used. Cannot delete." });

        if (result == 0)
            return Json(new { success = false, message = "Role not found." });

        if (result == 1)
            return Json(new { success = true, message = "deleted successfully." });

        return Json(new { success = false, message = "Something went wrong." });
    }


    public async Task<IActionResult> GetRolesdropdown([DataSourceRequest] DataSourceRequest request)
    {
        Dictionary<string, (string, string)> filters = FilterBuilder.PrepareFilters(request);
        filters["IsActive"] = ("true", "=");
        var (data, totalCount) = await _roleService.GetAllAsync(filters);

        var result = new DataSourceResult
        {
            Data = data,
            Total = totalCount
        };

        return Json(result);
    }
}
