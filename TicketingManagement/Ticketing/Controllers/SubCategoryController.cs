using AutoMapper;
using Barcode.Filters;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TicketingBusiness.SubCategoryService;
using TicketingData.EntityModel;
using TicketingModel.SubCategory;

namespace Ticketing.Controllers
{
    public class SubCategoryController : Controller
    {
        private readonly ISubCategoryService _subCategoryService;
        private readonly IMapper _mapper;

        public SubCategoryController(ISubCategoryService subCategoryService, IMapper mapper)
        {
            _subCategoryService = subCategoryService;
            _mapper = mapper;
        }
        public IActionResult Index()
        {
            return View();
        }
        public async Task<IActionResult> GetSubCategory([DataSourceRequest] DataSourceRequest request)
        {
            Dictionary<string, (string, string)> filters = FilterBuilder.PrepareFilters(request);
            var (data, totalCount) = await _subCategoryService.GetAllAsync(filters);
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
            SubCategoryViewModel model;

            if (id == 0)
            {
                model = new SubCategoryViewModel { IsActive = true };
            }
            else
            {
                var entity = await _subCategoryService.GetByIdAsync(id);
                if (entity == null)
                    return NotFound();

                model = _mapper.Map<SubCategoryViewModel>(entity);
            }
            return PartialView("AddOrEdit", model);
        }
        [HttpPost]
        public async Task<IActionResult> AddOrEdit(SubCategoryViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Invalid Sub category data."
                    });
                }

                bool isDuplicate = await _subCategoryService.ExistsAsync(model.Name, (int)model.CategoryId, model.Id);
                if (isDuplicate)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Sub category name already exists selected category"
                    });
                }

                int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value); // Replace with logged-in user

                if (model.Id == 0)
                {
                    // CREATE
                    model.Code = await _subCategoryService.GetSubCategoryNextCode();

                    var entity = _mapper.Map<SubCategory>(model);
                    entity.CreatedBy = userId;
                    entity.CreatedOn = DateTime.Now;
                    entity.IsActive = model.IsActive;
                    await _subCategoryService.AddAsync(entity);
                    model.Id = entity.Id;
                }
                else
                {
                    // UPDATE
                    var entity = await _subCategoryService.GetByIdAsync(model.Id);
                    if (entity == null)
                    {
                        return Json(new
                        {
                            success = false,
                            message = "Sub category not found."
                        });
                    }

                    _mapper.Map(model, entity);
                    entity.UpdatedBy = userId;
                    entity.UpdatedOn = DateTime.Now;

                    await _subCategoryService.UpdateAsync(entity);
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
            var result = await _subCategoryService.DeleteAsync(id);
            if (result == -1)
                return Json(new { success = false, message = "Category is used. Cannot delete." });

            if (result == 0)
                return Json(new { success = false, message = "Category not found." });

            if (result == 1)
                return Json(new { success = true, message = "deleted successfully." });

            return Json(new { success = false, message = "Something went wrong." });
        }
        public async Task<IActionResult> GetSubCategorybyCategoryIdDropdown([DataSourceRequest] DataSourceRequest request,int categoryId)
        {
            Dictionary<string, (string, string)> filters = FilterBuilder.PrepareFilters(request);
            filters["IsActive"] = ("true", "=");
            var (data, totalCount) = await _subCategoryService.GetSubCategorybyCategoryIdDropdown(filters, categoryId);

            return Json(new DataSourceResult
            {
                Data = data,
                Total = totalCount
            });
        }
    }
}
