using AutoMapper;
using Barcode.Filters;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TicketingBusiness.QualityService;
using TicketingData.EntityModel;
using TicketingModel.Quality;

namespace Ticketing.Controllers
{
    public class QualityController : Controller
    {
        private readonly IQualityService _QualityService;
        private readonly IMapper _mapper;

        public QualityController(IQualityService QualityService, IMapper mapper)
        {
            _QualityService = QualityService;
            _mapper = mapper;
        }
        public IActionResult Index()
        {
            return View();
        }
        public async Task<IActionResult> GetQuality([DataSourceRequest] DataSourceRequest request)
        {
            Dictionary<string, (string, string)> filters = FilterBuilder.PrepareFilters(request);
            var (data, totalCount) = await _QualityService.GetAllAsync(filters);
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
            QualityViewModel model;

            if (id == 0)
            {
                model = new QualityViewModel { IsActive = true };
            }
            else
            {
                var entity = await _QualityService.GetByIdAsync(id);
                if (entity == null)
                    return NotFound();

                model = _mapper.Map<QualityViewModel>(entity);
            }
            return PartialView("AddOrEdit", model);
        }
        [HttpPost]
        public async Task<IActionResult> AddOrEdit(QualityViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Invalid Quality data."
                    });
                }

                bool isDuplicate = await _QualityService.ExistsAsync(model.Name, model.Id);
                if (isDuplicate)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Quality name already exists."
                    });
                }

                int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value); // Replace with logged-in user

                if (model.Id == 0)
                {
                    // CREATE
                    model.Code = await _QualityService.GetQualityNextCode();

                    var entity = _mapper.Map<Quality>(model);
                    entity.CreatedBy = userId;
                    entity.CreatedOn = DateTime.Now;
                    entity.IsActive = model.IsActive;
                    await _QualityService.AddAsync(entity);
                    model.Id = entity.Id;
                }
                else
                {
                    // UPDATE
                    var entity = await _QualityService.GetByIdAsync(model.Id);
                    if (entity == null)
                    {
                        return Json(new
                        {
                            success = false,
                            message = "Quality not found."
                        });
                    }

                    _mapper.Map(model, entity);
                    entity.UpdatedBy = userId;
                    entity.UpdatedOn = DateTime.Now;

                    await _QualityService.UpdateAsync(entity);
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
            var result = await _QualityService.DeleteAsync(id);
            if (result == -1)
                return Json(new { success = false, message = "Quality is used. Cannot delete." });

            if (result == 0)
                return Json(new { success = false, message = "Quality not found." });

            if (result == 1)
                return Json(new { success = true, message = "deleted successfully." });

            return Json(new { success = false, message = "Something went wrong." });
        }
        public async Task<IActionResult> GetQualityDropdown([DataSourceRequest] DataSourceRequest request)
        {
            Dictionary<string, (string, string)> filters = FilterBuilder.PrepareFilters(request);
            filters["IsActive"] = ("true", "=");
            var (data, totalCount) = await _QualityService.GetAllAsync(filters);
            var result = new DataSourceResult
            {
                Data = data,
                Total = totalCount
            };
            return Json(result);
        }
    }
}
