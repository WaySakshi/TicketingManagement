using TicketingData.EntityModel;
using TicketingModel.Designation;

namespace TicketingBusiness.DesignationService
{
    public interface IDesignationService
    {
        Task<(List<DesignationViewModel>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters);
        //Task<List<Designation>> GetDesignationAllAsync();
        Task<Designation> GetByIdAsync(int id);
        Task<Designation> GetByNameAsync(string Name);
        Task AddAsync(Designation Designation);
        Task UpdateAsync(Designation Designation);
        //Task<bool> DeleteAsync(int id);
        Task<int> DeleteAsync(int id);
        Task<bool> ExistsAsync(string DesignationName, int id);
    }
}
