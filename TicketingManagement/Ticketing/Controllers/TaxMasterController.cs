using AutoMapper;
using Barcode.Filters;
using DocumentFormat.OpenXml.InkML;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TicketingBusiness.TaxMasterService;
using TicketingData.Context;
using TicketingData.EntityModel;
using TicketingModel.TaxMaster;

namespace Ticketing.Controllers
{
    public class TaxMasterController : Controller
    {
        private readonly ITaxMasterService _TaxMasterService;
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        public TaxMasterController(ITaxMasterService TaxMasterService, ApplicationDbContext context,IMapper mapper)
        {
            _TaxMasterService = TaxMasterService;
            _context = context;
            _mapper = mapper;
        }
        public IActionResult Index()
        {
            return View();
        }
        public async Task<IActionResult> GetTaxMaster([DataSourceRequest] DataSourceRequest request)
        {
            Dictionary<string, (string, string)> filters = FilterBuilder.PrepareFilters(request);
            var (data, totalCount) = await _TaxMasterService.GetAllAsync(filters);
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
            TaxMasterViewModel model;

            if (id == 0)
            {
                model = new TaxMasterViewModel { IsActive = true };
            }
            else
            {
                var entity = await _TaxMasterService.GetByIdAsync(id);
                if (entity == null)
                    return NotFound();

                model = _mapper.Map<TaxMasterViewModel>(entity);
            }
            return PartialView("AddOrEdit", model);
        }
        [HttpPost]
        public async Task<IActionResult> AddOrEdit(TaxMasterViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Invalid TaxMaster data."
                    });
                }

                bool isDuplicate = await _TaxMasterService.ExistsAsync(model.Name, model.Percentage, model.Id);
                if (isDuplicate)
                {
                    return Json(new
                    {
                        success = false,
                        message = "TaxMaster name already exists."
                    });
                }

                int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value); // Replace with logged-in user

                if (model.Id == 0)
                {
                    // CREATE
                    model.Code = await _TaxMasterService.GetTaxMasterNextCode();

                    var entity = _mapper.Map<TaxMaster>(model);
                    entity.CreatedBy = userId;
                    entity.CreatedOn = DateTime.Now;
                    entity.IsActive = model.IsActive;
                    await _TaxMasterService.AddAsync(entity);
                    model.Id = entity.Id;
                }
                else
                {
                    // UPDATE
                    var entity = await _TaxMasterService.GetByIdAsync(model.Id);
                    if (entity == null)
                    {
                        return Json(new
                        {
                            success = false,
                            message = "TaxMaster not found."
                        });
                    }

                    _mapper.Map(model, entity);
                    entity.UpdatedBy = userId;
                    entity.UpdatedOn = DateTime.Now;

                    await _TaxMasterService.UpdateAsync(entity);
                }

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                // Log exception
                return Json(new
                {
                    success = false,
                    message = "Something went wrong. Please try again."
                });
            }
        }
        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var result = await _TaxMasterService.DeleteAsync(id);
            if (result == -1)
                return Json(new { success = false, message = "TaxMaster is used. Cannot delete." });

            if (result == 0)
                return Json(new { success = false, message = "TaxMaster not found." });

            if (result == 1)
                return Json(new { success = true, message = "deleted successfully." });

            return Json(new { success = false, message = "Something went wrong." });
        }
        public class TaxGridVM
        {
            public int TaxCategoryId { get; set; }
            public string TaxName { get; set; }
            public decimal? SelectedPercentage { get; set; } // nullable
            public List<TaxPercentageVM> Percentages { get; set; }
        }
        public class TaxPercentageVM
        {
            public int TaxCategoryId { get; set; }   // or TaxMasterId
            public decimal Percentage { get; set; }
        }

        //public async Task<IActionResult> GetTaxGrid([DataSourceRequest] DataSourceRequest request)
        //{
        //    var data = await _context.TaxMaster
        //        .Where(x => x.IsDeleted == null)
        //        .GroupBy(x => x.Name)
        //        .Select(g => new TaxGridVM
        //        {
        //            TaxName = g.Key,
        //            Percentages = g
        //                .Select(x => new TaxPercentageVM
        //                {
        //                    TaxCategoryId = x.Id,   // ✅ ID INCLUDED
        //                    Percentage = x.Percentage
        //                })
        //                .OrderBy(x => x.Percentage)
        //                .ToList(),
        //            SelectedPercentage = null
        //        })
        //        .ToListAsync();
        //    return Json(data.ToDataSourceResult(request));
        //}
        public async Task<IActionResult> GetTaxGrid(
           [DataSourceRequest] DataSourceRequest request,
           int itemId = 0
       )
        {
            // 1️⃣ Fetch item tax selections (Edit mode)
            var itemTaxList = await _context.Item_TaxCategory
                .Where(x => x.ItemId == itemId)
                .ToListAsync();

            // 2️⃣ Fetch tax master grouped (SQL only)
            var taxGroups = await _context.TaxMaster
                .Where(x => x.IsDeleted == null)
                .GroupBy(x => x.Name)
                .Select(g => new
                {
                    TaxName = g.Key,
                    Percentages = g
                        .Select(x => new TaxPercentageVM
                        {
                            TaxCategoryId = x.Id,
                            Percentage = x.Percentage
                        })
                        .OrderBy(x => x.Percentage)
                        .ToList()
                })
                .ToListAsync();   // 🔥 EXECUTE SQL HERE

            // 3️⃣ MATCH DATA IN MEMORY (NO EF LIMITATION)
            var result = taxGroups.Select(g => new TaxGridVM
            {
                TaxName = g.TaxName,
                Percentages = g.Percentages,
                SelectedPercentage = itemTaxList
                    .Where(it => g.Percentages.Any(p => p.TaxCategoryId == it.TaxCategoryId))
                    .Select(it => (decimal?)it.Percentage)
                    .FirstOrDefault()
            });

            return Json(result.ToDataSourceResult(request));
        }



    }
}
