using TicketingData.EntityModel.Status;

namespace TicketingData.StatusRepository
{
    public interface IStatusRepository
    {
        Task<(List<Status>, int TotalCount)> GetAllAsync(
            Dictionary<string, (string, string)> filters);

        Task<Status?> GetByIdAsync(int id);

        Task<Status?> GetByNameAsync(string name);

        Task AddAsync(Status status);

        Task UpdateAsync(Status status);

        Task<int> DeleteAsync(int id);

        Task<bool> ExistsAsync(string statusName, int idToExclude);
    }
}
