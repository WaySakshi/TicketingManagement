using TicketingData.EntityModel;
using TicketingModel.Item;

namespace TicketingData.ComplaintTypeRepository
{
    public interface IComplaintTypeRepository
    {
        Task<(List<ComplaintType>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters);
        //Task<List<ComplaintType>> GetComplaintTypeAllAsync();
        Task<ComplaintType> GetByIdAsync(int id);
        Task<ComplaintType> GetByNameAsync(string Name);
        Task AddAsync(ComplaintType ComplaintType);
        Task UpdateAsync(ComplaintType ComplaintType);
        Task<int> DeleteAsync(int id);
        Task<bool> ExistsAsync(string ComplaintTypeName, int id);
        Task<string> GetLastCodeAsync();
        Task<List<BreakDownDto>> GetAllBreakdownAsync();
        Task<(List<BreakDownDto>, int TotalCount)> GetAllFilterAsync(Dictionary<string, (string, string)> filters, int machineId);
    }
}
