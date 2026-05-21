using TicketingData.EntityModel;
using TicketingModel.Category;

namespace TicketingBusiness.CategoryService
{
    public interface ICategoryService
    {
        Task<(List<CategoryViewModel>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters);
        Task<Category> GetByIdAsync(int id);
        Task<bool> ExistsAsync(string CategoryName, int id);
        Task<string> GetCategoryNextCode();
        Task AddAsync(Category category);
        Task UpdateAsync(Category category);
        Task<int> DeleteAsync(int id);
    }
}
