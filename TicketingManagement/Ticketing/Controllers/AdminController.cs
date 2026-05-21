using AutoMapper;
using Barcode.Filters;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Mvc;
using TicketingBusiness.AdminService;
using TicketingData.EntityModel.Admin;
using TicketingModel.Admin;

public class AdminController : Controller
{
    private readonly IAdminService _adminService;
    private readonly IMapper _mapper;

    public AdminController(IAdminService adminService, IMapper mapper)
    {
        _adminService = adminService;
        _mapper = mapper;
    }

    public IActionResult Index()
    {
        return View();
    }

    public async Task<IActionResult> GetAdmins([DataSourceRequest] DataSourceRequest request)
    {
        Dictionary<string, (string, string)> filters =
            FilterBuilder.PrepareFilters(request);

        var (data, totalCount) = await _adminService.GetAllAsync(filters);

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
        AdminViewModel model;

        if (id == 0)
        {
            model = new AdminViewModel
            {
                IsActive = true
            };
        }
        else
        {
            var entity = await _adminService.GetByIdAsync(id);
            if (entity == null)
                return NotFound();
            
            model = _mapper.Map<AdminViewModel>(entity);
            model.ConfirmPassword = entity.Password;
        }

        return PartialView("AddOrEdit", model);
    }

    [HttpPost]
    public async Task<IActionResult> AddOrEdit(AdminViewModel model)
    {
        bool isDuplicate =
            await _adminService.ExistsAsync(model.Email, model.Id);

        if (isDuplicate)
        {
            return Json(new
            {
                success = false,
                message = "Email already exists."
            });
        }

        if (model.Id == 0)
        {
            // Create
            var entity = _mapper.Map<Admin>(model);
            await _adminService.AddAsync(entity);

            entity.IsActive = model.IsActive;
            model.Id = entity.Id;
        }
        else
        {
            // Update
            var entity = await _adminService.GetByIdAsync(model.Id);
            if (entity == null)
            {
                return Json(new
                {
                    success = false,
                    message = "Admin not found."
                });
            }

            entity.Name = model.Name;
            entity.Email = model.Email;
            entity.MobileNumber = model.MobileNumber;
            entity.Username = model.Username;
            entity.IsActive = model.IsActive;
            entity.UpdatedOn = DateTime.Now;

            await _adminService.UpdateAsync(entity);
        }

        return Json(new { success = true });
    }

    [HttpPost]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var result = await _adminService.DeleteAsync(id);

        if (result == -1)
            return Json(new
            {
                success = false,
                message = "Admin is used. Cannot delete."
            });

        if (result == 0)
            return Json(new
            {
                success = false,
                message = "Admin not found."
            });

        if (result == 1)
            return Json(new
            {
                success = true,
                message = "Deleted successfully."
            });

        return Json(new
        {
            success = false,
            message = "Something went wrong."
        });
    }

    public async Task<IActionResult> GetAdminsDropdown(
        [DataSourceRequest] DataSourceRequest request)
    {
        Dictionary<string, (string, string)> filters =
            FilterBuilder.PrepareFilters(request);

        filters["IsActive"] = ("true", "=");

        var (data, totalCount) = await _adminService.GetAllAsync(filters);

        var result = new DataSourceResult
        {
            Data = data,
            Total = totalCount
        };

        return Json(result);
    }
}
