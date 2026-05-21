using TicketingData.EntityModel.Customer;
using TicketingModel.Customer;

namespace TicketingBusiness.CustomerService
{
    public interface ICustomerService
    {
        Task<(List<CustomerViewModel>, int TotalCount)> GetAllAsync(
            Dictionary<string, (string, string)> filters);

        Task<Customer?> GetByIdAsync(int id);
        Task<Customer?> GetByEmailAsync(string email);

        Task AddAsync(Customer customer);
        Task UpdateAsync(Customer customer);
        Task<int> DeleteAsync(int id);
        Task<bool> ExistsAsync(string email, int id);

        Task<int> CreateCustomerAsync(CustomerViewModel model);
        Task<int> UpdateCustomerAsync(CustomerViewModel model);

        List<SalesmanAssignViewModel> GetSalesManById(int id);
        List<ServiceEngineerAssignViewModel> GetServiceEnginnerById(int id);
        List<CustomerBranchViewModel> GetCustomerBranchById(int id);
    }
}
