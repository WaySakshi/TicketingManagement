using TicketingData.EntityModel;
using TicketingModel.SubCategory;

namespace TicketingBusiness.SubCategoryService
{
    public interface ISubCategoryService
    {
        Task<(List<SubCategoryViewModel>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters);
        Task<SubCategory> GetByIdAsync(int id);
        Task<bool> ExistsAsync(string SubCategoryName, int categoryId, int id);
        Task<string> GetSubCategoryNextCode();
        Task AddAsync(SubCategory subcategory);
        Task UpdateAsync(SubCategory subcategory);
        Task<int> DeleteAsync(int id);
        Task<(List<SubCategoryViewModel>, int TotalCount)> GetSubCategorybyCategoryIdDropdown(Dictionary<string, (string, string)> filters,int categoryId);
    }
}