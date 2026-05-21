using TicketingData.EntityModel;

namespace TicketingData.SubCategoryRepository
{
    public interface ISubCategoryRepository
    {
        Task<(List<SubCategory>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters);
        Task<SubCategory> GetByIdAsync(int id);
        Task<bool> ExistsAsync(string SubCategoryName,int CategoryId, int id);
        Task<string> GetSubCategoryNextCode();
        Task AddAsync(SubCategory subCategory);
        Task UpdateAsync(SubCategory subCategory);
        Task<int> DeleteAsync(int id);
        Task<(List<SubCategory>, int TotalCount)> GetSubCategorybyCategoryIdDropdown(Dictionary<string, (string, string)> filters, int categoryId);
    }
}
