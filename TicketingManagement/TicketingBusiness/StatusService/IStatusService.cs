using TicketingData.EntityModel;
using TicketingData.EntityModel.Status;
using TicketingModel.Status;

namespace TicketingBusiness.StatusService
{
    public interface IStatusService
    {
        Task<(List<StatusViewModel>, int TotalCount)> GetAllAsync(
            Dictionary<string, (string, string)> filters);

        Task<Status?> GetByIdAsync(int id);

        Task<Status?> GetByNameAsync(string name);

        Task AddAsync(Status status);

        Task UpdateAsync(Status status);

        Task<int> DeleteAsync(int id);

        Task<bool> ExistsAsync(string name, int id);
    }
}
