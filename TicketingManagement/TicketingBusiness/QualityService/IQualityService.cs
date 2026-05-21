using TicketingData.EntityModel;
using TicketingModel.Quality;

namespace TicketingBusiness.QualityService
{
    public interface IQualityService
    {
        Task<(List<QualityViewModel>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters);
        Task<Quality> GetByIdAsync(int id);
        Task<bool> ExistsAsync(string qualityName, int id);
        Task<string> GetQualityNextCode();
        Task AddAsync(Quality quality);
        Task UpdateAsync(Quality quality);
        Task<int> DeleteAsync(int id);
    }
}
