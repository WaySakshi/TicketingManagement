using AutoMapper;
using Barcode.Filters;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Mvc;
using TicketingBusiness.CompanyService;
using TicketingData.EntityModel.Company;
using TicketingModel.Company;

public class CompanyController : Controller
{
    private readonly ICompanyService _companyService;
    private readonly IMapper _mapper;
    private readonly IWebHostEnvironment _env;

    public CompanyController(
        ICompanyService companyService,
        IMapper mapper,
        IWebHostEnvironment env)
    {
        _companyService = companyService;
        _mapper = mapper;
        _env = env;
    }

    public IActionResult Index()
    {
        return View();
    }

    public async Task<IActionResult> GetCompanies([DataSourceRequest] DataSourceRequest request)
    {
        Dictionary<string, (string, string)> filters = FilterBuilder.PrepareFilters(request);

        var (data, totalCount) = await _companyService.GetAllAsync(filters);

        var result = new DataSourceResult
        {
            Data = data,
            Total = totalCount
        };

        return Json(result);
    }

    // ================== ADD / EDIT ==================

    [HttpGet]
    public async Task<IActionResult> AddOrEdit(int id)
    {
        CompanyViewModel model;

        if (id == 0)
        {
            model = new CompanyViewModel
            {
                IsActive = true
            };
        }
        else
        {
            var entity = await _companyService.GetByIdAsync(id);
            if (entity == null)
                return NotFound();

            model = _mapper.Map<CompanyViewModel>(entity);
        }

        return PartialView("AddOrEdit", model);
    }

    [HttpPost]
    public async Task<IActionResult> AddOrEdit([FromForm] CompanyViewModel model)
    {
        bool isDuplicate = await _companyService.ExistsAsync(model.CompanyName, model.Id);
        if (isDuplicate)
        {
            return Json(new { success = false, message = "Company name already exists." });
        }

        bool isDuplicateCode = await _companyService.ExistsAsync(model.CompanyCode, model.Id);
        if (isDuplicateCode)
        {
            return Json(new { success = false, message = "Company code already exists." });
        }

        string logoPath = model.LogoPath;

        // ---------- LOGO UPLOAD ----------
        if (model.LogoFile != null)
        {
            string uploadsFolder = Path.Combine(_env.WebRootPath, "uploads/company-logos");
            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            string extension = Path.GetExtension(model.LogoFile.FileName).ToString();
            string fileName = Guid.NewGuid().ToString("N") + extension;

            string filePath = Path.Combine(uploadsFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await model.LogoFile.CopyToAsync(stream);
            }

            logoPath = "/uploads/company-logos/" + fileName;
        }


        if (model.Id == 0)
        {
            // -------- CREATE --------
            var entity = _mapper.Map<Company>(model);
            entity.LogoPath = logoPath;
            entity.IsActive = model.IsActive;

            await _companyService.AddAsync(entity);
            model.Id = entity.Id;
        }
        else
        {
            // -------- UPDATE --------
            var entity = await _companyService.GetByIdAsync(model.Id);
            if (entity == null)
                return Json(new { success = false, message = "Company not found." });

            entity.CompanyName = model.CompanyName;
            entity.Email = model.Email;
            entity.Mobile = model.Mobile;
            entity.AddressLine1 = model.AddressLine1;
            entity.AddressLine2 = model.AddressLine2;
            entity.GSTNumber = model.GSTNumber;
            entity.LogoPath = logoPath;
            entity.IsActive = model.IsActive;
            entity.UpdatedOn = DateTime.Now;

            await _companyService.UpdateAsync(entity);
        }

        return Json(new { success = true });
    }

    // ================== DELETE ==================

    [HttpPost]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var result = await _companyService.DeleteAsync(id);

        if (result == -1)
            return Json(new { success = false, message = "Company is used. Cannot delete." });

        if (result == 0)
            return Json(new { success = false, message = "Company not found." });

        if (result == 1)
            return Json(new { success = true, message = "Deleted successfully." });

        return Json(new { success = false, message = "Something went wrong." });
    }

    // ================== DROPDOWN ==================

    public async Task<IActionResult> GetCompanyDropdown([DataSourceRequest] DataSourceRequest request)
    {
        Dictionary<string, (string, string)> filters = FilterBuilder.PrepareFilters(request);
        filters["IsActive"] = ("true", "=");

        var (data, totalCount) = await _companyService.GetAllAsync(filters);

        var result = new DataSourceResult
        {
            Data = data,
            Total = totalCount
        };

        return Json(result);
    }
}
