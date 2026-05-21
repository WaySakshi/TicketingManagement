using AutoMapper;
using Barcode.Filters;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TicketingBusiness.MeasurementUnitService;
using TicketingData.EntityModel;
using TicketingModel.MeasurementUnit;

namespace Ticketing.Controllers
{
    public class MeasurementUnitController : Controller
    {
        private readonly IMeasurementUnitService _measurementUnitService;
        private readonly IMapper _mapper;
        public MeasurementUnitController(IMeasurementUnitService measurementUnitService, IMapper mapper)
        {
            _measurementUnitService = measurementUnitService;
            _mapper = mapper;
        }
        public IActionResult Index()
        {
            return View();
        }
        public async Task<IActionResult> GetMeasurementUnit([DataSourceRequest] DataSourceRequest request)
        {
            Dictionary<string, (string, string)> filters = FilterBuilder.PrepareFilters(request);
            var (data, totalCount) = await _measurementUnitService.GetAllAsync(filters);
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
            MeasurementUnitViewModel model;

            if (id == 0)
            {
                model = new MeasurementUnitViewModel { IsActive = true,IsAutoManual=true };
            }
            else
            {
                var entity = await _measurementUnitService.GetByIdAsync(id);
                if (entity == null)
                    return NotFound();

                model = _mapper.Map<MeasurementUnitViewModel>(entity);
            }
            return PartialView("AddOrEdit", model);
        }
        [HttpPost]
        public async Task<IActionResult> AddOrEdit(MeasurementUnitViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Invalid MeasurementUnit data."
                    });
                }

                bool isDuplicate = await _measurementUnitService.ExistsAsync(model.Name, model.Id);
                if (isDuplicate)
                {
                    return Json(new
                    {
                        success = false,
                        message = "MeasurementUnit name already exists."
                    });
                }

                int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value); // Replace with logged-in user

                if (model.Id == 0)
                {
                    // CREATE
                    model.Code = await _measurementUnitService.GetMeasurementUnitNextCode();

                    var entity = _mapper.Map<MeasurementUnit>(model);
                    entity.CreatedBy = userId;
                    entity.CreatedOn = DateTime.Now;
                    entity.IsActive = model.IsActive;
                    await _measurementUnitService.AddAsync(entity);
                    model.Id = entity.Id;
                }
                else
                {
                    // UPDATE
                    var entity = await _measurementUnitService.GetByIdAsync(model.Id);
                    if (entity == null)
                    {
                        return Json(new
                        {
                            success = false,
                            message = "MeasurementUnit not found."
                        });
                    }

                    _mapper.Map(model, entity);
                    entity.UpdatedBy = userId;
                    entity.UpdatedOn = DateTime.Now;

                    await _measurementUnitService.UpdateAsync(entity);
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
            var result = await _measurementUnitService.DeleteAsync(id);
            if (result == -1)
                return Json(new { success = false, message = "MeasurementUnit is used. Cannot delete." });

            if (result == 0)
                return Json(new { success = false, message = "MeasurementUnit not found." });

            if (result == 1)
                return Json(new { success = true, message = "deleted successfully." });

            return Json(new { success = false, message = "Something went wrong." });
        }
        public async Task<IActionResult> GetMouDropdown([DataSourceRequest] DataSourceRequest request)
        {
            Dictionary<string, (string, string)> filters = FilterBuilder.PrepareFilters(request);
            filters["IsActive"] = ("true", "=");
            var (data, totalCount) = await _measurementUnitService.GetAllAsync(filters);
            var result = new DataSourceResult
            {
                Data = data,
                Total = totalCount
            };
            return Json(result);
        }
    }
}
