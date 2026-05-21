using TicketingData.EntityModel;
using TicketingModel.Brand;

namespace TicketingBusiness.BrandService
{
    public interface IBrandService
    {
        Task<(List<BrandViewModel>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters);
        Task<Brand> GetByIdAsync(int id);
        Task<bool> ExistsAsync(string brandName, int id);
        Task<string> GetBrandNextCode();
        Task AddAsync(Brand brand);
        Task UpdateAsync(Brand brand);
        Task<int> DeleteAsync(int id);
    }
}