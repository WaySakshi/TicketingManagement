using TicketingData.EntityModel;

namespace TicketingData.QualityRepository
{
    public interface IQualityRepository
    {
        Task<(List<Quality>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters);
        Task<Quality> GetByIdAsync(int id);
        Task<bool> ExistsAsync(string qualityName, int id);
        Task<string> GetQualityNextCode();
        Task AddAsync(Quality quality);
        Task UpdateAsync(Quality quality);
        Task<int> DeleteAsync(int id);
    }
}