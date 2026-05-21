using TicketingData.EntityModel;
using TicketingData.EntityModel.Admin;

namespace TicketingData.AdminRepository
{
    public interface IAdminRepository
    {
        Task<(List<Admin>, int TotalCount)> GetAllAsync(
            Dictionary<string, (string, string)> filters);

        Task<Admin?> GetByIdAsync(int id);

        Task<Admin?> GetByUsernameAsync(string username);

        Task<Admin?> GetByEmailAsync(string email);

        Task AddAsync(Admin admin);

        Task UpdateAsync(Admin admin);

        Task<int> DeleteAsync(int id);

        Task<bool> ExistsAsync(string username, int idToExclude);

        Task<bool> EmailExistsAsync(string email, int idToExclude);

        Task<bool> MobileExistsAsync(string mobileNumber, int idToExclude);
    }
}
