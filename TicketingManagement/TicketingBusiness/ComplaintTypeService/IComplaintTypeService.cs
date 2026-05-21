using TicketingData.EntityModel;
using TicketingModel.ComplaintType;
using TicketingModel.Item;

namespace TicketingBusiness.ComplaintTypeService
{
    public interface IComplaintTypeService
    {
        Task<(List<ComplaintTypeViewModel>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters);
        //Task<List<ComplaintType>> GetComplaintTypeAllAsync();
        Task<ComplaintType> GetByIdAsync(int id);
        Task<ComplaintType> GetByNameAsync(string Name);
        Task AddAsync(ComplaintType ComplaintType);
        Task UpdateAsync(ComplaintType ComplaintType);
        //Task<bool> DeleteAsync(int id);
        Task<int> DeleteAsync(int id);
        Task<bool> ExistsAsync(string ComplaintTypeName, int id);
        Task<string> GenerateCodeAsync();
        Task<List<BreakDownDto>> GetAllBreakdownAsync();

        Task<(List<BreakDownDto>, int TotalCount)> GetAllFilterAsync(Dictionary<string, (string, string)> filters, int machineId);
    }
}
