using AutoMapper;
using Barcode.Filters;
using ExcelDataReader;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Data;
using System.Security.Claims;
using TicketingBusiness.AdditionalFieldService;
using TicketingBusiness.CompanyService;
using TicketingBusiness.ItemService;
using TicketingData.Context;
using TicketingModel.AdditionalField;
using TicketingModel.Item;

namespace Ticketing.Controllers
{
    public class ItemController : Controller
    {
        private readonly IItemService _itemService;
        private readonly IAdditionalFieldService _additionalFieldsService;
        private readonly IMapper _mapper;
        private readonly ApplicationDbContext _context;
        private readonly ICompanyService _companyService;
        public ItemController(IItemService itemService, IAdditionalFieldService additionalFieldsService, ApplicationDbContext context, IMapper mapper, ICompanyService companyService)
        {
            _itemService = itemService;
            _additionalFieldsService = additionalFieldsService;
            _context = context;
            _mapper = mapper;
            _companyService = companyService;
        }
        public IActionResult Index()
        {
            return View();
        }
        public async Task<IActionResult> GetItem([DataSourceRequest] DataSourceRequest request)
        {
            int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            int usertypeid = _context.User.FirstOrDefault(x => x.Id == userId)?.UserTypeId ?? 0;
            //int departmentid = _context.User.FirstOrDefault(x => x.Id == userId)?.DepartmentId ?? 0;
            List<int> departmentIds =  _context.UserDepartment
                    .Where(x => x.UserId == userId && x.IsDeleted == null)
                    .Select(x => x.DepartmentId)
                    .ToList();

            Dictionary<string, (string, string)> filters = FilterBuilder.PrepareFilters(request);

            var (data, totalCount) = await _itemService.GetAllAsync(filters, usertypeid, departmentIds);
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
            ItemViewModel model;
            var additionalFields = await _additionalFieldsService.ListAdditionalfieldsAsync();
            if (id == 0)
            {
                model = new ItemViewModel
                {
                    IsActive = true,
                    ServiceType = "N",
                    StockAudit = "Y",
                    AdditionalFieldsList = _mapper.Map<List<AdditionalFieldViewModel>>(
                        additionalFields.OrderBy(x => x.Order)
                    ),

                    // 🔥 THIS IS THE KEY FIX
                    ItemAdditionalFieldsList = additionalFields
                        .OrderBy(x => x.Order)
                        .Select(x => new ItemAdditionalFieldViewModel
                        {
                            AdditionalDetailId = x.Id
                        })
                        .ToList()
                };
            }
            else
            {
                var entity = await _itemService.GetByIdAsync(id);
                entity.ItemAdditionalFieldsList = _context.ItemAdditionalFields.Where(x => x.ItemId == entity.Id).ToList();
                entity.Item_TaxCategoryList = _context.Item_TaxCategory.Where(x => x.ItemId == entity.Id).ToList();
                entity.Item_GSTSlabList = _context.Item_GSTSlab.Where(x => x.ItemId == entity.Id).ToList();
                             
                if (entity == null)
                    return NotFound();

                model = _mapper.Map<ItemViewModel>(entity);

                var doc = await _itemService.GetItemDocumentAsync(id);
                if (doc != null)
                {
                    model.DocumentId = doc.Id;
                    model.ExistingImageUrl =
                        $"{doc.ServerPath}/stock/item/{doc.UniqueName}{doc.Extention}";
                }

                model.AdditionalFieldsList = _mapper.Map<List<AdditionalFieldViewModel>>(
                        additionalFields.OrderBy(x => x.Order)
                    );
            }
            return PartialView("AddOrEdit", model);
        }

        [HttpPost]
        public async Task<IActionResult> AddOrEdit([FromForm] ItemViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                return Json(new { success = false, message = string.Join("; ", errors) });
            }

            bool isNameDuplicate = await _itemService.ExistsNameAsync(model.Name, model.Id);
            if (isNameDuplicate)
            {
                return Json(new
                {
                    success = false,
                    message = "Item name already exists."
                });
            }

            bool isBarcodeDuplicate = await _itemService.ExistsBarcodeAsync(model.BarCode, model.Id);
            if (isBarcodeDuplicate)
            {
                return Json(new
                {
                    success = false,
                    message = "Barcode name already exists."
                });
            }

            bool isSapCodeDuplicate = await _itemService.ExistsSapcodeAsync(model.SapCode, model.Id);
            if (isSapCodeDuplicate)
            {
                return Json(new
                {
                    success = false,
                    message = "Sapcode name already exists."
                });
            }

            bool isSkucodeDuplicate = await _itemService.ExistsSkucodeAsync(model.SkuCode, model.Id);
            if (isSkucodeDuplicate)
            {
                return Json(new
                {
                    success = false,
                    message = "Skucode name already exists."
                });
            }

            int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

            model.ItemAdditionalFieldsList = string.IsNullOrEmpty(model.ItemAdditionalFieldsListJson) ? new List<ItemAdditionalFieldViewModel>()
                : JsonConvert.DeserializeObject<List<ItemAdditionalFieldViewModel>>(model.ItemAdditionalFieldsListJson);

            model.Item_TaxCategoryList = string.IsNullOrEmpty(model.ItemTaxCategoryListJson) ? new List<ItemTaxCategoryViewModel>()
                : JsonConvert.DeserializeObject<List<ItemTaxCategoryViewModel>>(model.ItemTaxCategoryListJson);

            model.Item_GSTSlabList = string.IsNullOrEmpty(model.ItemGSTSlabListJson) ? new List<GSTSlabViewModel>()
                : JsonConvert.DeserializeObject<List<GSTSlabViewModel>>(model.ItemGSTSlabListJson);

            model.Item_BreakDownList = string.IsNullOrEmpty(model.ItemBreakDownListJson) ? new List<BreakDownViewModel>()
                : JsonConvert.DeserializeObject<List<BreakDownViewModel>>(model.ItemBreakDownListJson);

            await _itemService.AddOrEditAsync(model, userId);
            return Json(new { success = true });
        }
        public async Task<IActionResult> GetItemTypeDropDown([DataSourceRequest] DataSourceRequest request)
        {
            Dictionary<string, (string, string)> filters = FilterBuilder.PrepareFilters(request);
            filters["IsActive"] = ("true", "=");
            var (data, totalCount) = await _itemService.GetAllItemTypeAsync(filters);
            var result = new DataSourceResult
            {
                Data = data,
                Total = totalCount
            };
            return Json(result);
        }
        public async Task<IActionResult> GetBarcodePrintingTypeDropDown([DataSourceRequest] DataSourceRequest request)
        {
            Dictionary<string, (string, string)> filters = FilterBuilder.PrepareFilters(request);
            filters["IsActive"] = ("true", "=");
            var (data, totalCount) = await _itemService.GetAllBarcodePrintingTypeAsync(filters);
            var result = new DataSourceResult
            {
                Data = data,
                Total = totalCount
            };
            return Json(result);
        }
        public IActionResult GetGSTSlabByItem([DataSourceRequest] DataSourceRequest request, int itemId)
        {
            var slabs = _context.Item_GSTSlab.Where(x => x.ItemId == itemId && x.IsDeleted == null)
                .Select(x => new GSTSlabViewModel
                {
                    Id = x.Id,
                    ItemId = x.ItemId,
                    AmountFrom = x.AmountFrom,
                    AmountTo = x.AmountTo,
                    GSTPer = x.GSTPer
                })
                .ToList();

            return Json(slabs.ToDataSourceResult(request));
        }
        public IActionResult GetBreakDownTypeByItem([DataSourceRequest] DataSourceRequest request, int itemId)
        {
            var result = (
                from csp in _context.Item_BreakDown
                join u in _context.ComplaintType
                    on csp.BreakDownId equals u.Id
                where csp.ItemId == itemId  
                      && csp.IsDeleted == null && u.IsDeleted == null
                select new BreakDownViewModel
                {
                    Id = csp.Id,
                    ItemId= csp.ItemId,
                    BreakDownId = csp.BreakDownId,
                    Description = csp.Description,
                    BreakDownList = u != null ? new BreakDownDto
                    {
                        Id = u.Id,
                        Name = u.Name
                    } : null
                }
            ).ToList();
            return Json(result.ToDataSourceResult(request));
        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var result = await _itemService.DeleteAsync(id);
            var doc = await _itemService.GetItemDocumentAsync(id);
            if (doc != null)
            {
                _itemService.DeleteDocumentAsync(doc.Id);
            }
            if (result == 0)
                return Json(new { success = false, message = "item not found." });

            if (result == 1)
                return Json(new { success = true, message = "deleted successfully." });

            return Json(new { success = false, message = "Something went wrong." });
        }

        //public async Task<IActionResult> GetItemDropDown([DataSourceRequest] DataSourceRequest request)
        //{
        //    Dictionary<string, (string, string)> filters =
        //        FilterBuilder.PrepareFilters(request);
        //    filters["IsActive"] = ("true", "=");
        //    var (data, totalCount) = await _itemService.GetAllAsync(filters);
        //    var result = new DataSourceResult
        //    {
        //        Data = data,
        //        Total = totalCount
        //    };
        //    return Json(result);
        //}

        public async Task<IActionResult> GetItemdropdownList([DataSourceRequest] DataSourceRequest request)
        {
            Dictionary<string, (string, string)> filters = FilterBuilder.PrepareFilters(request);
            filters["IsActive"] = ("true", "=");
            var (data, totalCount) = await _itemService.GetAlldropdownAsync(filters);
            var result = new DataSourceResult
            {
                Data = data,
                Total = totalCount
            };
            return Json(result);
        }

        //// Upload Item Excel
        //[HttpPost]
        //public async Task<IActionResult> UploadItemExcel(IFormFile file)
        //{
        //    try
        //    {
        //        if (file == null || file.Length == 0)
        //            return Json(new { success = false, message = "Invalid file." });

        //        var company = await _companyService.GetAsync();

        //        if (company == null)
        //            return Json(new { success = false, message = "Company not found." });

        //        int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

        //        var list = new List<ItemExcelVM>();

        //        using (var stream = file.OpenReadStream())
        //        using (var reader = ExcelReaderFactory.CreateReader(stream))
        //        {
        //            var ds = reader.AsDataSet(new ExcelDataSetConfiguration
        //            {
        //                ConfigureDataTable = _ => new ExcelDataTableConfiguration
        //                {
        //                    UseHeaderRow = true
        //                }
        //            });

        //            if (ds.Tables.Count == 0)
        //                return Json(new { success = false, message = "Excel sheet not found." });

        //            var table = ds.Tables[0];

        //            foreach (DataRow row in table.Rows)
        //            {
        //                // Skip fully empty row
        //                if (row.ItemArray.All(x => x == null || string.IsNullOrWhiteSpace(x.ToString())))
        //                    continue;

        //                list.Add(new ItemExcelVM
        //                {
        //                    Name =
        //                        table.Columns.Contains("MachineName") &&
        //                        !string.IsNullOrWhiteSpace(row["MachineName"]?.ToString())
        //                            ? row["MachineName"].ToString().Trim()
        //                            : null,

        //                    Description =
        //                        table.Columns.Contains("Description") &&
        //                        !string.IsNullOrWhiteSpace(row["Description"]?.ToString())
        //                            ? row["Description"].ToString().Trim()
        //                            : null,

        //                    CategoryName =
        //                        table.Columns.Contains("CategoryName") &&
        //                        !string.IsNullOrWhiteSpace(row["CategoryName"]?.ToString())
        //                            ? row["CategoryName"].ToString().Trim()
        //                            : null,

        //                    BrandName =
        //                        table.Columns.Contains("BrandName") &&
        //                        !string.IsNullOrWhiteSpace(row["BrandName"]?.ToString())
        //                            ? row["BrandName"].ToString().Trim()
        //                            : null,

        //                    ColorName =
        //                        table.Columns.Contains("ColorName") &&
        //                        !string.IsNullOrWhiteSpace(row["ColorName"]?.ToString())
        //                            ? row["ColorName"].ToString().Trim()
        //                            : null,

        //                    SizeName =
        //                        table.Columns.Contains("SizeName") &&
        //                        !string.IsNullOrWhiteSpace(row["SizeName"]?.ToString())
        //                            ? row["SizeName"].ToString().Trim()
        //                            : null,

        //                    DepartmentName =
        //                        table.Columns.Contains("DepartmentName") &&
        //                        !string.IsNullOrWhiteSpace(row["DepartmentName"]?.ToString())
        //                            ? row["DepartmentName"].ToString().Trim()
        //                            : null,

        //                    BreakDownName =
        //                        table.Columns.Contains("BreakDownName") &&
        //                        !string.IsNullOrWhiteSpace(row["BreakDownName"]?.ToString())
        //                            ? row["BreakDownName"].ToString().Trim()
        //                            : null,

        //                    BranchName =
        //                        table.Columns.Contains("BranchName") &&
        //                        !string.IsNullOrWhiteSpace(row["BranchName"]?.ToString())
        //                            ? row["BranchName"].ToString().Trim()
        //                            : null,

        //                    BreakDownDescription =
        //                        table.Columns.Contains("BreakDownDescription") &&
        //                        !string.IsNullOrWhiteSpace(row["BreakDownDescription"]?.ToString())
        //                            ? row["BreakDownDescription"].ToString().Trim()
        //                            : null,

        //                    SapCode =
        //                        table.Columns.Contains("SapCode") &&
        //                        !string.IsNullOrWhiteSpace(row["SapCode"]?.ToString())
        //                            ? row["SapCode"].ToString().Trim()
        //                            : null,

        //                    BarCode =
        //                        table.Columns.Contains("BarCode") &&
        //                        !string.IsNullOrWhiteSpace(row["BarCode"]?.ToString())
        //                            ? row["BarCode"].ToString().Trim()
        //                            : null,

        //                    MOUName =
        //                        table.Columns.Contains("MOUName") &&
        //                        !string.IsNullOrWhiteSpace(row["MOUName"]?.ToString())
        //                            ? row["MOUName"].ToString().Trim()
        //                            : null,

        //                    SkuCode =
        //                        table.Columns.Contains("SkuCode") &&
        //                        !string.IsNullOrWhiteSpace(row["SkuCode"]?.ToString())
        //                            ? row["SkuCode"].ToString().Trim()
        //                            : null,
        //                    CompanyId = company.Id
        //                });
        //            }
        //        }

        //        if (!list.Any())
        //            return Json(new { success = false, message = "No valid data found in Excel." });

        //        await _itemService.UploadItemExcelAsync(list, userId);

        //        return Json(new { success = true, message = "Items uploaded successfully." });
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new
        //        {
        //            success = false,
        //            message = ex.Message
        //        });
        //    }
        //}

        // Upload Item Excel
        [HttpPost]
        public async Task<IActionResult> UploadItemExcel(IFormFile file)
        {
            try
            {
                if (file == null || file.Length == 0)
                    return Json(new { success = false, message = "Invalid file." });

                var company = await _companyService.GetAsync();
                if (company == null)
                    return Json(new { success = false, message = "Company not found." });

                int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

                var list = new List<ItemExcelVM>();
                var errors = new List<string>();

                using var stream = file.OpenReadStream();
                using var reader = ExcelReaderFactory.CreateReader(stream);

                var ds = reader.AsDataSet(new ExcelDataSetConfiguration
                {
                    ConfigureDataTable = _ => new ExcelDataTableConfiguration
                    {
                        UseHeaderRow = true
                    }
                });

                if (ds.Tables.Count == 0)
                    return Json(new { success = false, message = "Excel sheet not found." });

                var table = ds.Tables[0];

                // Helper function
                string GetValue(DataRow row, params string[] cols)
                {
                    foreach (var col in cols)
                    {
                        if (table.Columns.Contains(col) &&
                            !string.IsNullOrWhiteSpace(row[col]?.ToString()))
                        {
                            return row[col].ToString().Trim();
                        }
                    }
                    return null;
                }

                // 🔁 FIRST PASS → Duplicate tracking
                var itemTracker = new Dictionary<string, List<int>>(StringComparer.OrdinalIgnoreCase);

                int rowIndex = 2;
                foreach (DataRow row in table.Rows)
                {
                    var itemName = GetValue(row, "Item Name", "MachineName");

                    if (!string.IsNullOrWhiteSpace(itemName))
                    {
                        if (!itemTracker.ContainsKey(itemName))
                            itemTracker[itemName] = new List<int>();

                        itemTracker[itemName].Add(rowIndex);
                    }

                    rowIndex++;
                }

                var duplicates = itemTracker
                    .Where(x => x.Value.Count > 1)
                    .ToDictionary(x => x.Key, x => x.Value);

                // 🔁 SECOND PASS → Validation
                rowIndex = 2;

                foreach (DataRow row in table.Rows)
                {
                    if (row.ItemArray.All(x => x == null || string.IsNullOrWhiteSpace(x.ToString())))
                    {
                        rowIndex++;
                        continue;
                    }

                    var itemName = GetValue(row, "Item Name", "MachineName");
                    var brandName = GetValue(row, "Brand Name", "BrandName");

                    bool hasError = false;

                    // Item Name validation
                    if (string.IsNullOrWhiteSpace(itemName))
                    {
                        errors.Add($"Row {rowIndex}: Item Name is required.");
                        hasError = true;
                    }
                    else if (itemName.Length < 3 || itemName.Length > 80)
                    {
                        errors.Add($"Row {rowIndex}: Item Name must be between 3 and 80 characters.");
                        hasError = true;
                    }
                    else if (duplicates.ContainsKey(itemName))
                    {
                        errors.Add($"Row {rowIndex}: Duplicate Item Name '{itemName}'.");
                        hasError = true;
                    }

                    // Brand validation
                    if (string.IsNullOrWhiteSpace(brandName))
                    {
                        errors.Add($"Row {rowIndex}: Brand Name is required.");
                        hasError = true;
                    }
                    else if (brandName.Length < 2 || brandName.Length > 30)
                    {
                        errors.Add($"Row {rowIndex}: Brand Name must be between 2 and 30 characters.");
                        hasError = true;
                    }

                    if (!hasError)
                    {
                        list.Add(new ItemExcelVM
                        {
                            Name = itemName,
                            BrandName = brandName,
                            Description = GetValue(row, "Description"),
                            CategoryName = GetValue(row, "CategoryName"),
                            ColorName = GetValue(row, "ColorName"),
                            SizeName = GetValue(row, "SizeName"),
                            DepartmentName = GetValue(row, "DepartmentName"),
                            BreakDownName = GetValue(row, "BreakDownName"),
                            BranchName = GetValue(row, "BranchName"),
                            BreakDownDescription = GetValue(row, "BreakDownDescription"),
                            SapCode = GetValue(row, "SapCode"),
                            BarCode = GetValue(row, "BarCode"),
                            MOUName = GetValue(row, "MOUName"),
                            SkuCode = GetValue(row, "SkuCode"),
                            CompanyId = company.Id
                        });
                    }

                    rowIndex++;
                }

                // ❌ If errors → return Excel with RED HEADER ONLY
                if (errors.Any())
                {
                    using var errorStream = file.OpenReadStream();
                    using var workbook = new ClosedXML.Excel.XLWorkbook(errorStream);
                    var ws = workbook.Worksheet(1);

                    // Find headers
                    var itemHeader = ws.Row(1).Cells()
                        .FirstOrDefault(c => c.Value.ToString() == "Item Name" || c.Value.ToString() == "MachineName");

                    var brandHeader = ws.Row(1).Cells()
                        .FirstOrDefault(c => c.Value.ToString() == "Brand Name" || c.Value.ToString() == "BrandName");

                    // Apply RED color to headers
                    if (itemHeader != null)
                    {
                        itemHeader.Style.Fill.BackgroundColor = ClosedXML.Excel.XLColor.Red;
                        itemHeader.Style.Font.FontColor = ClosedXML.Excel.XLColor.White;
                        itemHeader.Style.Font.Bold = true;
                    }

                    if (brandHeader != null)
                    {
                        brandHeader.Style.Fill.BackgroundColor = ClosedXML.Excel.XLColor.Red;
                        brandHeader.Style.Font.FontColor = ClosedXML.Excel.XLColor.White;
                        brandHeader.Style.Font.Bold = true;
                    }

                    using var ms = new MemoryStream();
                    workbook.SaveAs(ms);

                    return File(
                        ms.ToArray(),
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        "UploadErrors.xlsx"
                    );
                }

                if (!list.Any())
                    return Json(new { success = false, message = "No valid data found." });

                await _itemService.UploadItemExcelAsync(list, userId);

                return Json(new { success = true, message = "Items uploaded successfully." });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }


    }
}
