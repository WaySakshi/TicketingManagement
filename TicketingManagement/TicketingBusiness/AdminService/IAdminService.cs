using TicketingData.EntityModel;
using TicketingData.EntityModel.Admin;
using TicketingModel.Admin;

namespace TicketingBusiness.AdminService
{
    public interface IAdminService
    {
        Task<(List<AdminViewModel>, int TotalCount)> GetAllAsync(
            Dictionary<string, (string, string)> filters);

        Task<Admin> GetByIdAsync(int id);

        Task<Admin> GetByEmailAsync(string email);

        Task AddAsync(Admin admin);

        Task UpdateAsync(Admin admin);

        Task<int> DeleteAsync(int id);

        Task<bool> ExistsAsync(string email, int id);
    }
}
