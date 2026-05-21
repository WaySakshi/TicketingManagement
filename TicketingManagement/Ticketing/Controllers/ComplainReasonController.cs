using AutoMapper;
using Barcode.Filters;
using ExcelDataReader;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using Ticketing.Controllers;
using TicketingBusiness.CompanyService;
using TicketingBusiness.ComplainReasonService;
using TicketingData.EntityModel.ComplainReason;
using TicketingModel.ComplainReason;

public class ComplainReasonController : BaseController
{
    private readonly IComplainReasonService _complainReasonService;
    private readonly IMapper _mapper;
    private readonly ICompanyService _companyService;
    public ComplainReasonController(IComplainReasonService complainReasonService,IMapper mapper,ICompanyService companyService)
    {
        _complainReasonService = complainReasonService;
        _mapper = mapper;
        _companyService = companyService;
    }
    public IActionResult Index()
    {
        return View();
    }
    public async Task<IActionResult> GetComplainReasons([DataSourceRequest] DataSourceRequest request)
    {
        Dictionary<string, (string, string)> filters = FilterBuilder.PrepareFilters(request);
        var (data, totalCount) = await _complainReasonService.GetAllAsync(filters);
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
        ComplainReasonViewModel model;
        if (id == 0)
        {
            model = new ComplainReasonViewModel { IsActive = true };
        }
        else
        {
            var entity = await _complainReasonService.GetByIdAsync(id);
            if (entity == null)
                return NotFound();
            model = _mapper.Map<ComplainReasonViewModel>(entity);
        }
        return PartialView("AddOrEdit", model);
    }
    [HttpPost]
    public async Task<IActionResult> AddOrEdit(ComplainReasonViewModel model)
    {



        if (model.Id == 0)
        {
            bool isDuplicate = await _complainReasonService.ExistsAsync(model.Code, model.Id);
            if (isDuplicate)
            {
                return Json(new { success = false, message = "Complain Reason code already exists." });
            }

            // Create
            var entity = _mapper.Map<ComplainReason>(model);
            entity.Code = await _complainReasonService.GenerateComplainReasonCodeAsync((int)model.ComplaintTypeId); ;
            entity.CreatedOn = DateTime.Now;
            entity.CreatedBy = CurrentUserId;
            entity.IsActive = model.IsActive;

            await _complainReasonService.AddAsync(entity);
            model.Id = entity.Id;
        }
        else
        {
            // Update
            var entity = await _complainReasonService.GetByIdAsync(model.Id);
            if (entity == null)
                return Json(new { success = false, message = "ComplainReason not found." });

            entity.Desription = model.Desription;
            entity.StandardTimeHrs = model.StandardTimeHrs;
            entity.CompanyId = model.CompanyId;
            entity.BranchId = model.BranchId;
            entity.ComplaintTypeId = model.ComplaintTypeId;
            entity.IsActive = model.IsActive;
            entity.UpdatedBy = CurrentUserId;
            entity.DepartmentId = model.DepartmentId;
            entity.UpdatedOn = DateTime.Now;

            await _complainReasonService.UpdateAsync(entity);
        }

        return Json(new { success = true });
    }
    [HttpPost]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var result = await _complainReasonService.DeleteAsync(id);

        if (result == -1)
            return Json(new { success = false, message = "ComplainReason is used. Cannot delete." });

        if (result == 0)
            return Json(new { success = false, message = "ComplainReason not found." });

        if (result == 1)
            return Json(new { success = true, message = "Deleted successfully." });

        return Json(new { success = false, message = "Something went wrong." });
    }
    public async Task<IActionResult> GetComplainReasonsDropdown([DataSourceRequest] DataSourceRequest request, int complaintypeid, int machineId)
    {
        Dictionary<string, (string, string)> filters = FilterBuilder.PrepareFilters(request);
        filters["IsActive"] = ("true", "=");
        var (data, totalCount) = await _complainReasonService.GetComplainReasonsDropdown(filters, complaintypeid, machineId);

        return Json(new DataSourceResult
        {
            Data = data,
            Total = totalCount
        });
    }


    // Excel Upload and Sample Download Code
    public async Task<IActionResult> UploadExcel(IFormFile file)
    {
        try
        {
            if (file == null || file.Length == 0)
                return Json(new { success = false, message = "Invalid file." });

            var company = await _companyService.GetAsync();

            if (company == null)
                return Json(new { success = false, message = "Company not found." });

            var list = new List<ComplainReasonExcelVM>();

            using (var stream = file.OpenReadStream())
            using (var reader = ExcelReaderFactory.CreateReader(stream))
            {
                var dataSet = reader.AsDataSet(new ExcelDataSetConfiguration()
                {
                    ConfigureDataTable = _ => new ExcelDataTableConfiguration()
                    {
                        UseHeaderRow = true
                    }
                });

                if (dataSet.Tables.Count == 0)
                    return Json(new { success = false, message = "Excel sheet not found." });

                var table = dataSet.Tables[0];

                foreach (DataRow row in table.Rows)
                {
                    // Skip empty rows
                    if (row.ItemArray.All(x => x == null || string.IsNullOrWhiteSpace(x.ToString())))
                        continue;

                    list.Add(new ComplainReasonExcelVM
                    {
                        BranchName = row["BranchName"]?.ToString()?.Trim(),
                        DepartmentName = row["DepartmentName"]?.ToString()?.Trim(),
                        ComplaintTypeName = row["ComplaintTypeName"]?.ToString()?.Trim(),
                        Description = row["BreakDownReason"]?.ToString(),
                        StandardTimeHrs = row["StandardTimeHrs"] == DBNull.Value? 0 : Convert.ToDecimal(row["StandardTimeHrs"])
                    });
                }
            }

            if (!list.Any())
                return Json(new { success = false, message = "No valid records found in Excel." });

            // Duplicate validation and description and statnderd time hrs
            var duplicates = list
            .Select((x, index) => new { Row = index + 2, Data = x })
            .GroupBy(x => new
            {
                Description = x.Data.Description?.ToLower(),
                x.Data.StandardTimeHrs
            })
            .Where(g => g.Count() > 1)
            .ToList();

            if (duplicates.Any())
            {
                var rows = duplicates
                    .SelectMany(g => g.Select(x => x.Row))
                    .Distinct();

                return Json(new
                {
                    success = false,
                    message = $"Duplicate records found at Excel rows: {string.Join(", ", rows)}"
                });
            }


            await _complainReasonService.UploadExcelAsync(list, CurrentUserId, company.CompanyName);

            return Json(new { success = true, message = "Bulk upload completed successfully." });
        }
        catch (FormatException ex)
        {
            // Decimal / type conversion issue
            return Json(new
            {
                success = false,
                message = "Invalid data format in Excel. Please check numeric columns.",
                error = ex.Message
            });
        }
        catch (Exception ex)
        {
            // Log exception here (recommended)
            return Json(new
            {
                success = false,
                message = ex.Message,
            });
        }
    }


}