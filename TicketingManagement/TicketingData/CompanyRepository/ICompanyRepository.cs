using TicketingData.EntityModel.Company;

namespace TicketingData.CompanyRepository
{
    public interface ICompanyRepository
    {
        Task<(List<Company>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters);
        Task<Company?> GetByIdAsync(int id);
        Task<Company?> GetByNameAsync(string name);
        Task AddAsync(Company company);
        Task UpdateAsync(Company company);
        Task<int> DeleteAsync(int id);
        Task<bool> ExistsAsync(string companyName, int idToExclude);
        Task<Company?> GetAsync();
    }
}
