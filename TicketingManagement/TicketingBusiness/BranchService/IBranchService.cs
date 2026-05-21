using TicketingData.EntityModel;
using TicketingModel.Branch;
using TicketingModel.Customer;

namespace TicketingBusiness.BranchService
{
    public interface IBranchService
    {
        Task<(List<BranchViewModel>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters);
        //Task<List<Branch>> GetBranchAllAsync();
        Task<Branch> GetByIdAsync(int id);
        Task<Branch> GetByNameAsync(string Name);
        Task AddAsync(Branch Branch);
        Task UpdateAsync(Branch Branch);
        //Task<bool> DeleteAsync(int id);
        Task<int> DeleteAsync(int id);
        Task<bool> ExistsAsync(string BranchName, int id);
        Task<List<BranchDropdownDto>> GetAllBranchesAsync();
    }
}
