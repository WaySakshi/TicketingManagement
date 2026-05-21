using AutoMapper;
using Barcode.Filters;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TicketingBusiness.CategoryService;
using TicketingData.EntityModel;
using TicketingModel.Category;

namespace Ticketing.Controllers
{
    public class CategoryController : Controller
    {
        private readonly ICategoryService _categoryService;
        private readonly IMapper _mapper;

        public CategoryController(ICategoryService categoryService, IMapper mapper)
        {
            _categoryService = categoryService;
            _mapper = mapper;
        }
        public IActionResult Index()
        {
            return View();
        }
        public async Task<IActionResult> GetCategory([DataSourceRequest] DataSourceRequest request)
        {
            Dictionary<string, (string, string)> filters = FilterBuilder.PrepareFilters(request);
            var (data, totalCount) = await _categoryService.GetAllAsync(filters);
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
            CategoryViewModel model;

            if (id == 0)
            {
                model = new CategoryViewModel { IsActive = true };
            }
            else
            {
                var entity = await _categoryService.GetByIdAsync(id);
                if (entity == null)
                    return NotFound();

                model = _mapper.Map<CategoryViewModel>(entity);
            }
            return PartialView("AddOrEdit", model);
        }
        [HttpPost]
        public async Task<IActionResult> AddOrEdit(CategoryViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Invalid category data."
                    });
                }

                bool isDuplicate = await _categoryService.ExistsAsync(model.Name, model.Id);
                if (isDuplicate)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Category name already exists."
                    });
                }

                int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value); // Replace with logged-in user

                if (model.Id == 0)
                {
                    // CREATE
                    model.Code = await _categoryService.GetCategoryNextCode();

                    var entity = _mapper.Map<Category>(model);
                    entity.CreatedBy = userId;
                    entity.CreatedOn = DateTime.Now;
                    entity.IsActive = model.IsActive;
                    await _categoryService.AddAsync(entity);
                    model.Id = entity.Id;
                }
                else
                {
                    // UPDATE
                    var entity = await _categoryService.GetByIdAsync(model.Id);
                    if (entity == null)
                    {
                        return Json(new
                        {
                            success = false,
                            message = "Category not found."
                        });
                    }

                    _mapper.Map(model, entity);
                    entity.UpdatedBy = userId;
                    entity.UpdatedOn = DateTime.Now;

                    await _categoryService.UpdateAsync(entity);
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
            var result = await _categoryService.DeleteAsync(id);
            if (result == -1)
                return Json(new { success = false, message = "Category is used. Cannot delete." });

            if (result == 0)
                return Json(new { success = false, message = "Category not found." });

            if (result == 1)
                return Json(new { success = true, message = "deleted successfully." });

            return Json(new { success = false, message = "Something went wrong." });
        }

        public async Task<IActionResult> GetCategoryDropdown([DataSourceRequest] DataSourceRequest request)
        {
            Dictionary<string, (string, string)> filters = FilterBuilder.PrepareFilters(request);
            filters["IsActive"] = ("true", "=");
            var (data, totalCount) = await _categoryService.GetAllAsync(filters);
            var result = new DataSourceResult
            {
                Data = data,
                Total = totalCount
            };
            return Json(result);
        }
    }
}