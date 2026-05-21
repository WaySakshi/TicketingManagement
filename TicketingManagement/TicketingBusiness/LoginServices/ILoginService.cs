using TicketingData.EntityModel;
using TicketingData.EntityModel.Company;
using TicketingModel.Company;
using TicketingModel.Login;
using TicketingModel.UserModel;

namespace TicketingBusiness.LoginServices
{
    public interface ILoginService
    {
        //Task<bool> LoginAsync(LoginViewModel loginModel);
        Task<User?> LoginAsync(LoginViewModel loginModel);
        Task<UserType?> GetUserTypeAsync(int userTypId);
    }
}
