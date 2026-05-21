using TicketingData.EntityModel;

namespace TicketingData.DesignationRepository
{
    public interface IDesignationRepository
    {
        Task<(List<Designation>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters);
        //Task<List<Designation>> GetDesignationAllAsync();
        Task<Designation> GetByIdAsync(int id);
        Task<Designation> GetByNameAsync(string Name);
        Task AddAsync(Designation Designation);
        Task UpdateAsync(Designation Designation);
        Task<int> DeleteAsync(int id);
        Task<bool> ExistsAsync(string DesignationName, int id);
    }
}
