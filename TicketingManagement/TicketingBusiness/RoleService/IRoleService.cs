using TicketingData.EntityModel;
using TicketingModel.RoleModel;

namespace TicketingBusiness.RoleService
{
    public interface IRoleService
    {
        Task<(List<RoleViewModel>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters);
        //Task<List<Role>> GetRoleAllAsync();
        Task<Role> GetByIdAsync(int id);
        Task<Role> GetByNameAsync(string Name);
        Task AddAsync(Role role);
        Task UpdateAsync(Role role);
        //Task<bool> DeleteAsync(int id);
        Task<int> DeleteAsync(int id);
        Task<bool> ExistsAsync(string roleName, int id);
    }
}
