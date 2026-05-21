using TicketingData.EntityModel.Customer;
using TicketingModel.Customer;

namespace TicketingData.CustomerRepository
{
    public interface ICustomerRepository
    {
        Task<(List<Customer>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters);
        Task<Customer?> GetByIdAsync(int id);
        Task<Customer?> GetByEmailAsync(string email);
        Task AddAsync(Customer customer);
        Task UpdateAsync(Customer customer);
        Task<int> DeleteAsync(int id);
        Task<bool> ExistsAsync(string email, int idToExclude);
        List<SalesmanAssignViewModel> GetSalesManById(int id);
        List<ServiceEngineerAssignViewModel> GetServiceEnginnerById(int userId);
        List<CustomerBranchViewModel> GetCustomerBranchById(int custId);

    }
}
