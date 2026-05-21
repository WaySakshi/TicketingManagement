using TicketingData.EntityModel;
using TicketingModel.UserModel;

namespace TicketingBusiness.UserService
{
    public interface IUserService
    {
        Task<(List<UserViewModel>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters, int UserTypeId);
        Task<UserViewModel> GetByIdAsync(int id);
        Task<List<UserViewModel>> GetUserTypeByIdAsync(int id);
        Task<string> GetUserTypeName(int id);
        Task<int> CreateAsync(UserViewModel model);
        Task<int> UpdateAsync(UserViewModel model);
        Task<int> DeleteAsync(int id);
        Task<List<UserAssignDropdownDto>> GetAllUserForAssign(int userId);
        Task<List<SalesmanDropdownDto>> GetSalesmanUsersAsync();
        Task<List<ServiceEngineerDpDto>> GetServiceEngineerUserAsync();
        List<SalesmanAssignViewModel> GetSalesManById(int id);
        List<ServiceEngineerAssignViewModel> GetServiceEnginnerById(int id);
        List<UserAssignViewModel> GetAllAssignUserById(int id);
        Task<User?> GetUserByUserNameAsync(string userName);
        Task<string?> GetEmailByRoleAsync(string roleName);
        Task<List<UserTypeViewModel>> GetAllUserType();
        List<CustomerBranchViewModel> GetCustomerBranchById(int id);
        Task<(List<UserViewModel>, int TotalCount)> GetAllCustomerAsync(Dictionary<string, (string, string)> filters,int usertypeid);

        Task<bool> IsUserNameTakenAsync(string userName, int userId);
        Task<bool> IsEmailTakenAsync(string email, int userId);
        Task<bool> IsPhoneNumberTakenAsync(string phoneNumber, int userId);

    }
}
