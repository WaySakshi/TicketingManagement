
using TicketingData.EntityModel;
using TicketingData.EntityModel.Company;
using TicketingModel.Login;
using TicketingModel.UserModel;

namespace TicketingData.LoginRepository
{
    public interface ILoginRepository
    {
        //Task<bool> ValidateUserAsync(LoginViewModel model);
        Task<User?> ValidateUserAsync(LoginViewModel model);
        Task<UserType?> GetUserTypeAsync(int userTypeId);
    }
}
