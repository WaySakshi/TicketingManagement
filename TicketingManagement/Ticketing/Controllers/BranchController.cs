using AutoMapper;
using Barcode.Filters;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Mvc;
using TicketingBusiness.BranchService;
using TicketingData.EntityModel;
using TicketingModel.Branch;

public class BranchController : Controller
{
    private readonly IBranchService _BranchService;
    private readonly IMapper _mapper;

    public BranchController(IBranchService BranchService, IMapper mapper)
    {
        _BranchService = BranchService;
        _mapper = mapper;
    }
    public IActionResult Index()
    {
        return View();
    }
    public async Task<IActionResult> GetBranchs([DataSourceRequest] DataSourceRequest request)
    {
        Dictionary<string, (string, string)> filters = FilterBuilder.PrepareFilters(request);

        var (data, totalCount) = await _BranchService.GetAllAsync(filters);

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
        BranchViewModel model;

        if (id == 0)
        {
            model = new BranchViewModel { IsActive = true };
        }
        else
        {
            var entity = await _BranchService.GetByIdAsync(id);
            if (entity == null)
                return NotFound();

            model = _mapper.Map<BranchViewModel>(entity);
        }

        return PartialView("AddOrEdit", model);
    }
    [HttpPost]
    public async Task<IActionResult> AddOrEdit(BranchViewModel model)
    {
        bool isDuplicate = await _BranchService.ExistsAsync(model.Name, model.Id);
        if (isDuplicate)
        {
            return Json(new { success = false, message = " Branchname already exists." });
        }

        if (model.Id == 0)
        {
            // Create
            var entity = _mapper.Map<Branch>(model);
            await _BranchService.AddAsync(entity);
            entity.IsActive = model.IsActive;
            model.Id = entity.Id;
        }
        else
        {
            // Update
            var entity = await _BranchService.GetByIdAsync(model.Id);
            if (entity == null)
                return Json(new { success = false, message = "Branch not found." });

            entity.Name = model.Name;
            entity.CompanyId = model.CompanyId;
            entity.IsActive = model.IsActive;
            entity.UpdatedOn = DateTime.Now;

            await _BranchService.UpdateAsync(entity);
        }

        return Json(new { success = true });
    }

    [HttpPost]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var result = await _BranchService.DeleteAsync(id);

        if (result == -1)
            return Json(new { success = false, message = "Branch is used. Cannot delete." });

        if (result == 0)
            return Json(new { success = false, message = "Branch not found." });

        if (result == 1)
            return Json(new { success = true, message = "deleted successfully." });

        return Json(new { success = false, message = "Something went wrong." });
    }


    public async Task<IActionResult> GetBranchsdropdown([DataSourceRequest] DataSourceRequest request)
    {
        Dictionary<string, (string, string)> filters = FilterBuilder.PrepareFilters(request);
        filters["IsActive"] = ("true", "=");
        var (data, totalCount) = await _BranchService.GetAllAsync(filters);

        var result = new DataSourceResult
        {
            Data = data,
            Total = totalCount
        };

        return Json(result);
    }


    [HttpGet]
    public async Task<IActionResult> GetAllBranches()
    {
        var data = await _BranchService.GetAllBranchesAsync();
        return Json(data);
    }
}
