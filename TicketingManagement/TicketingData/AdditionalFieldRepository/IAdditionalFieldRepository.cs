using TicketingData.EntityModel;

namespace TicketingData.AdditionalFieldRepository
{
    public interface IAdditionalFieldRepository
    {
        Task<(List<AdditionalField>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters);
        Task<AdditionalField> GetByIdAsync(int id);
        Task<bool> ExistsAsync(string additionalFieldName, int id);
        Task<string> GetAdditionalFieldNextCode();
        Task AddAsync(AdditionalField additionalField);
        Task UpdateAsync(AdditionalField additionalField);
        Task<int> DeleteAsync(int id);
        Task<List<AdditionalField>> ListAllAsync();
    }
}