using AutoMapper;
using Barcode.Filters;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Mvc;
using TicketingBusiness.CheckListService;
using TicketingData.Context;
using TicketingModel.CheckList;

namespace Ticketing.Controllers
{
    public class CheckListController : BaseController
    {
        private readonly ICheckListService _checkListService;
        private readonly IMapper _mapper;
        private readonly ApplicationDbContext _context;

        public CheckListController(
            ICheckListService checkListService,
            IMapper mapper,
            ApplicationDbContext context)
        {
            _checkListService = checkListService;
            _mapper = mapper;
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> GetCheckLists([DataSourceRequest] DataSourceRequest request)
        {
            Dictionary<string, (string, string)> filters = FilterBuilder.PrepareFilters(request);

            var (data, totalCount) = await _checkListService.GetAllAsync(filters);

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
            CheckListViewModel model;

            if (id == 0)
            {
                model = new CheckListViewModel();
            }
            else
            {
                var data = await _checkListService.GetByIdAsync(id);
                if (data == null)
                    return NotFound();

                model = data;
            }

            return PartialView("AddOrEdit", model);
        }

        //[HttpPost]
        //public async Task<IActionResult> AddOrEdit(CheckListViewModel model)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        return Json(new
        //        {
        //            success = false,
        //            message = "Invalid checklist data."
        //        });
        //    }

        //    bool isDuplicate = await _checkListService.ExistsAsync(model.Name, model.Id);
        //    if (isDuplicate)
        //    {
        //        return Json(new { success = false, message = "Checklist name already exists." });
        //    }

        //    if (model.Id == 0)
        //    {
        //        // Create
        //        await _checkListService.AddAsync(model);
        //    }
        //    else
        //    {
        //        // Update
        //        var existing = await _checkListService.GetByIdAsync(model.Id);
        //        if (existing == null)
        //            return Json(new { success = false, message = "Checklist not found." });

        //        await _checkListService.UpdateAsync(model);
        //    }

        //    return Json(new { success = true });
        //}

        [HttpPost]
        public async Task<IActionResult> AddOrEdit([FromBody] CheckListViewModel model)
        {
            if (!ModelState.IsValid)
                return Json(new { success = false, message = "Invalid checklist data." });

            bool isDuplicate = await _checkListService.ExistsAsync(model.Name, model.Id);
            if (isDuplicate)
                return Json(new { success = false, message = "Checklist name already exists." });

            if (model.Id == 0)
                await _checkListService.AddAsync(model);
            else
            {
                var existing = await _checkListService.GetByIdAsync(model.Id);
                if (existing == null)
                    return Json(new { success = false, message = "Checklist not found." });
                await _checkListService.UpdateAsync(model);
            }

            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var result = await _checkListService.DeleteAsync(id);

            if (result == 0)
                return Json(new { success = false, message = "Checklist not found." });

            if (result == 1)
                return Json(new { success = true, message = "Deleted successfully." });

            return Json(new { success = false, message = "Something went wrong." });
        }


        public async Task<IActionResult> GetCheckListDropdown([DataSourceRequest] DataSourceRequest request)
        {
            Dictionary<string, (string, string)> filters = FilterBuilder.PrepareFilters(request);
            filters["IsActive"] = ("true", "=");
            var (data, totalCount) = await _checkListService.GetAllAsync(filters);

            var result = new DataSourceResult
            {
                Data = data,
                Total = totalCount
            };

            return Json(result);
        }

        public IActionResult GetCheckListChild([DataSourceRequest] DataSourceRequest request, int checkListId)
        {
            var result = (
                from csp in _context.CheckListItem
                where csp.CheckListId == checkListId
                      && csp.IsDeleted == null 
                select new CheckListChildViewModel
                {
                    Id = csp.Id,
                    CheckListId = csp.CheckListId,
                    IsMandatory = csp.IsMandatory,
                    Name = csp.Name,
                }
            ).ToList();
            return Json(result.ToDataSourceResult(request));
        }
    }
}
