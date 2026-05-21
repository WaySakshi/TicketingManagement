using AutoMapper;
using TicketingData.CategoryRepository;
using TicketingData.EntityModel;
using TicketingModel.Category;

namespace TicketingBusiness.CategoryService
{
    public class CategoryService : ICategoryService
    {

        private readonly ICategoryRepository _categoryRepository;
        private readonly IMapper _mapper;
        public CategoryService(ICategoryRepository categoryRepository, IMapper mapper)
        {
            _categoryRepository = categoryRepository;
            _mapper = mapper;
        }
        public async Task<(List<CategoryViewModel>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters)
        {
            var (data, totalCount) = await _categoryRepository.GetAllAsync(filters);
            var result = _mapper.Map<List<CategoryViewModel>>(data);
            return (result, totalCount);
        }
        public async Task<Category> GetByIdAsync(int id)
        {
            return await _categoryRepository.GetByIdAsync(id);
        }
        public async Task<bool> ExistsAsync(string CategoryName, int id)
        {
            return await _categoryRepository.ExistsAsync(CategoryName, id);
        }
        public async Task<string> GetCategoryNextCode()
        {
            return await _categoryRepository.GetCategoryNextCode();
        }
        public async Task AddAsync(Category category)
        {
            await _categoryRepository.AddAsync(category);
        }
        public async Task UpdateAsync(Category category)
        {
            await _categoryRepository.UpdateAsync(category);
        }
        public async Task<int> DeleteAsync(int id)
        {
            return await _categoryRepository.DeleteAsync(id);
        }      
    }
}