using AutoMapper;
using Barcode.Filters;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TicketingBusiness.AdditionalFieldService;
using TicketingData.EntityModel;
using TicketingModel.AdditionalField;

namespace Ticketing.Controllers
{
    public class AdditionalFieldsController : Controller
    {
        private readonly IAdditionalFieldService _additionalFieldsService;
        private readonly IMapper _mapper;
        public AdditionalFieldsController(IAdditionalFieldService additionalFieldsService, IMapper mapper)
        {
            _additionalFieldsService = additionalFieldsService;
            _mapper = mapper;
        }
        public IActionResult Index()
        {
            return View();
        }
        public async Task<IActionResult> GetAdditionalField([DataSourceRequest] DataSourceRequest request)
        {
            Dictionary<string, (string, string)> filters = FilterBuilder.PrepareFilters(request);
            var (data, totalCount) = await _additionalFieldsService.GetAllAsync(filters);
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
            AdditionalFieldViewModel model;

            if (id == 0)
            {
                model = new AdditionalFieldViewModel { IsActive = true };
            }
            else
            {
                var entity = await _additionalFieldsService.GetByIdAsync(id);
                if (entity == null)
                    return NotFound();

                model = _mapper.Map<AdditionalFieldViewModel>(entity);
            }
            return PartialView("AddOrEdit", model);
        }
        [HttpPost]
        public async Task<IActionResult> AddOrEdit(AdditionalFieldViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Invalid AdditionalField data."
                    });
                }

                bool isDuplicate = await _additionalFieldsService.ExistsAsync(model.Name, model.Id);
                if (isDuplicate)
                {
                    return Json(new
                    {
                        success = false,
                        message = "AdditionalField name already exists."
                    });
                }

                int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value); // Replace with logged-in user

                if (model.Id == 0)
                {
                    // CREATE
                    model.Code = await _additionalFieldsService.GetAdditionalFieldNextCode();

                    var entity = _mapper.Map<AdditionalField>(model);
                    entity.CreatedBy = userId;
                    entity.CreatedOn = DateTime.Now;
                    entity.IsActive = model.IsActive;
                    await _additionalFieldsService.AddAsync(entity);
                    model.Id = entity.Id;
                }
                else
                {
                    // UPDATE
                    var entity = await _additionalFieldsService.GetByIdAsync(model.Id);
                    if (entity == null)
                    {
                        return Json(new
                        {
                            success = false,
                            message = "AdditionalField not found."
                        });
                    }

                    _mapper.Map(model, entity);
                    entity.UpdatedBy = userId;
                    entity.UpdatedOn = DateTime.Now;

                    await _additionalFieldsService.UpdateAsync(entity);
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
            var result = await _additionalFieldsService.DeleteAsync(id);
            if (result == -1)
                return Json(new { success = false, message = "AdditionalField is used. Cannot delete." });

            if (result == 0)
                return Json(new { success = false, message = "AdditionalField not found." });

            if (result == 1)
                return Json(new { success = true, message = "deleted successfully." });

            return Json(new { success = false, message = "Something went wrong." });
        }
    }
}
