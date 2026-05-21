using TicketingData.EntityModel;

namespace TicketingData.PriorityRepository
{
    public interface IPriorityRepository
    {
        Task<(List<Priority>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters);
        //Task<List<Priority>> GetPriorityAllAsync();
        Task<Priority> GetByIdAsync(int id);
        Task<Priority> GetByNameAsync(string Name);
        Task AddAsync(Priority Priority);
        Task UpdateAsync(Priority Priority);
        Task<int> DeleteAsync(int id);
        Task<bool> ExistsAsync(string PriorityName, int id);
    }
}
