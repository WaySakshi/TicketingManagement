using AutoMapper;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Barcode.Filters;
using TicketingBusiness.BrandService;
using TicketingModel.Brand;
using TicketingData.EntityModel;

namespace Ticketing.Controllers
{
    public class BrandController : Controller
    {
        private readonly IBrandService _brandService;
        private readonly IMapper _mapper;

        public BrandController(IBrandService brandService, IMapper mapper)
        {
            _brandService = brandService;
            _mapper = mapper;
        }
        public IActionResult Index()
        {
            return View();
        }
        public async Task<IActionResult> GetBrand([DataSourceRequest] DataSourceRequest request)
        {
            Dictionary<string, (string, string)> filters = FilterBuilder.PrepareFilters(request);
            var (data, totalCount) = await _brandService.GetAllAsync(filters);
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
            BrandViewModel model;

            if (id == 0)
            {
                model = new BrandViewModel { IsActive = true };
            }
            else
            {
                var entity = await _brandService.GetByIdAsync(id);
                if (entity == null)
                    return NotFound();

                model = _mapper.Map<BrandViewModel>(entity);
            }
            return PartialView("AddOrEdit", model);
        }
        [HttpPost]
        public async Task<IActionResult> AddOrEdit(BrandViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Invalid Brand data."
                    });
                }

                bool isDuplicate = await _brandService.ExistsAsync(model.Name, model.Id);
                if (isDuplicate)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Brand name already exists."
                    });
                }

                int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value); // Replace with logged-in user

                if (model.Id == 0)
                {
                    // CREATE
                    model.Code = await _brandService.GetBrandNextCode();

                    var entity = _mapper.Map<Brand>(model);
                    entity.CreatedBy = userId;
                    entity.CreatedOn = DateTime.Now;
                    entity.IsActive = model.IsActive;
                    await _brandService.AddAsync(entity);
                    model.Id = entity.Id;
                }
                else
                {
                    // UPDATE
                    var entity = await _brandService.GetByIdAsync(model.Id);
                    if (entity == null)
                    {
                        return Json(new
                        {
                            success = false,
                            message = "Brand not found."
                        });
                    }

                    _mapper.Map(model, entity);
                    entity.UpdatedBy = userId;
                    entity.UpdatedOn = DateTime.Now;

                    await _brandService.UpdateAsync(entity);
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
            var result = await _brandService.DeleteAsync(id);
            if (result == -1)
                return Json(new { success = false, message = "Brand is used. Cannot delete." });

            if (result == 0)
                return Json(new { success = false, message = "Brand not found." });

            if (result == 1)
                return Json(new { success = true, message = "deleted successfully." });

            return Json(new { success = false, message = "Something went wrong." });
        }
        public async Task<IActionResult> GetBrandDropdown([DataSourceRequest] DataSourceRequest request)
        {
            Dictionary<string, (string, string)> filters = FilterBuilder.PrepareFilters(request);
            filters["IsActive"] = ("true", "=");
            var (data, totalCount) = await _brandService.GetAllAsync(filters);
            var result = new DataSourceResult
            {
                Data = data,
                Total = totalCount
            };
            return Json(result);
        }
    }
}
