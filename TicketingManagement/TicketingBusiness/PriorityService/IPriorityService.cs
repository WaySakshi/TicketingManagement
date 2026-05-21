using TicketingData.EntityModel;
using TicketingModel.Priority;

namespace TicketingBusiness.PriorityService
{
    public interface IPriorityService
    {
        Task<(List<PriorityViewModel>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters);
        //Task<List<Priority>> GetPriorityAllAsync();
        Task<Priority> GetByIdAsync(int id);
        Task<Priority> GetByNameAsync(string Name);
        Task AddAsync(Priority Priority);
        Task UpdateAsync(Priority Priority);
        //Task<bool> DeleteAsync(int id);
        Task<int> DeleteAsync(int id);
        Task<bool> ExistsAsync(string PriorityName, int id);
    }
}
