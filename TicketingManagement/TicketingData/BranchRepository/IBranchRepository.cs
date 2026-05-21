using TicketingData.EntityModel;
using TicketingModel.Customer;

namespace TicketingData.BranchRepository
{
    public interface IBranchRepository
    {
        Task<(List<Branch>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters);
        //Task<List<Branch>> GetBranchAllAsync();
        Task<Branch> GetByIdAsync(int id);
        Task<Branch> GetByNameAsync(string Name);
        Task AddAsync(Branch Branch);
        Task UpdateAsync(Branch Branch);
        Task<int> DeleteAsync(int id);
        Task<bool> ExistsAsync(string BranchName, int id);
        Task<List<BranchDropdownDto>> GetAllBranchesAsync();
    }
}
