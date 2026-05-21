using TicketingData.EntityModel;
using TicketingModel.UserModel;

namespace TicketingData.UserRepository
{
    public interface IUserRepository
    {
        Task<(List<User>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters, int UserTypeId);
        Task<User> GetByIdAsync(int id);
        Task<List<User>> GetUserTypeByIdAsync(int id);
        Task AddAsync(User entity);
        void Update(User entity);
        Task<int> SaveChangesAsync();
        Task<List<UserAssignDropdownDto>> GetAllUserForAssignAsync(int userId);
        Task<List<SalesmanDropdownDto>> GetSalesmanUsersAsync();
        Task<List<ServiceEngineerDpDto>> GetServiceEngineerUserAsync();
        List<SalesmanAssignViewModel> GetSalesManById(int id);
        List<ServiceEngineerAssignViewModel> GetServiceEnginnerById(int userId);
        List<UserAssignViewModel> GetAllAssignUserById(int userId);
        Task<User?> GetByUserNameAsync(string userName);
        Task<string?> GetEmailByRoleAsync(string roleName);
        Task<List<UserTypeViewModel>> GetAllUserType();
        Task<string> GetUserTypeName(int id);
        List<CustomerBranchViewModel> GetCustomerBranchById(int custId);
        Task<(List<User?>, int TotalCount)> GetAllCustomerAsync(Dictionary<string, (string, string)> filters , int usertypeid);
        Task<bool> UserNameExistsAsync(string userName, int userId);
        Task<bool> EmailExistsAsync(string email, int userId);
        Task<bool> PhoneNumberExistsAsync(string phoneNumber, int userId);

    }
}
