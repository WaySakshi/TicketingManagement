using AutoMapper;
using Barcode.Filters;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Mvc;
using TicketingBusiness.MappingCheckListService;
using TicketingData.EntityModel.MappingCheckList;
using TicketingModel.MappingCheckList;

namespace Ticketing.Controllers
{

    public class MappingCheckListController : Controller
    {
        private readonly IMappingCheckListService _mappingCheckListService;
        private readonly IMapper _mapper;

        public MappingCheckListController(IMappingCheckListService mappingCheckListService, IMapper mapper)
        {
            _mappingCheckListService = mappingCheckListService;
            _mapper = mapper;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> GetMappingCheckLists([DataSourceRequest] DataSourceRequest request)
        {
            Dictionary<string, (string, string)> filters = FilterBuilder.PrepareFilters(request);
            var (data, totalCount) = await _mappingCheckListService.GetAllAsync(filters);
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
            MappingCheckListViewModel model;
            if (id == 0)
            {
                model = new MappingCheckListViewModel();
            }
            else
            {
                var entity = await _mappingCheckListService.GetByIdAsync(id);
                if (entity == null)
                    return NotFound();
                model = _mapper.Map<MappingCheckListViewModel>(entity);
            }
            return PartialView("AddOrEdit", model);
        }

        [HttpPost]
        public async Task<IActionResult> AddOrEdit(MappingCheckListViewModel model)
        {
            bool isDuplicate = await _mappingCheckListService.ExistsAsync((int)model.CheckListId, (int)model.MachineId, model.Id);
            if (isDuplicate)
            {
                return Json(new { success = false, message = "This CheckList and Machine mapping already exists." });
            }

            if (model.Id == 0)
            {
                // Create
                var entity = _mapper.Map<MappingCheckList>(model);
                entity.CreatedOn = DateTime.Now;
                await _mappingCheckListService.AddAsync(entity);
                model.Id = entity.Id;
            }
            else
            {
                // Update
                var entity = await _mappingCheckListService.GetByIdAsync(model.Id);
                if (entity == null)
                    return Json(new { success = false, message = "MappingCheckList not found." });

                entity.CheckListId = (int)model.CheckListId;
                entity.MachineId = (int)model.MachineId;
                entity.UpdatedOn = DateTime.Now;
                await _mappingCheckListService.UpdateAsync(entity);
            }

            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var result = await _mappingCheckListService.DeleteAsync(id);
            if (result == -1)
                return Json(new { success = false, message = "MappingCheckList is in use. Cannot delete." });
            if (result == 0)
                return Json(new { success = false, message = "MappingCheckList not found." });
            if (result == 1)
                return Json(new { success = true, message = "Deleted successfully." });

            return Json(new { success = false, message = "Something went wrong." });
        }

        public async Task<IActionResult> GetMappingCheckListDropdown([DataSourceRequest] DataSourceRequest request)
        {
            Dictionary<string, (string, string)> filters = FilterBuilder.PrepareFilters(request);
            var (data, totalCount) = await _mappingCheckListService.GetAllAsync(filters);
            var result = new DataSourceResult
            {
                Data = data,
                Total = totalCount
            };
            return Json(result);
        }
    }
}
