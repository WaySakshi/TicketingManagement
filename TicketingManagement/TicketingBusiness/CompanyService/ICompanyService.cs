using TicketingData.EntityModel.Company;
using TicketingModel.Company;

namespace TicketingBusiness.CompanyService
{
    public interface ICompanyService
    {
        Task<(List<CompanyViewModel>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters);
        Task<Company> GetByIdAsync(int id);
        Task<Company> GetAsync();
        Task<Company> GetByNameAsync(string name);
        Task AddAsync(Company company);
        Task UpdateAsync(Company company);
        Task<int> DeleteAsync(int id);
        Task<bool> ExistsAsync(string companyName, int id);
    }
}
