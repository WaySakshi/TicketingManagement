using DocumentFormat.OpenXml.ExtendedProperties;
using TicketingData.EntityModel;
using TicketingData.LoginRepository;
using TicketingModel.Company;
using TicketingModel.Login;
using TicketingModel.UserModel;

namespace TicketingBusiness.LoginServices
{
    public class LoginService : ILoginService
    {
        private readonly ILoginRepository _loginRepository;

        public LoginService(ILoginRepository loginRepository)
        {
            _loginRepository = loginRepository;
        }
        //public async Task<bool> LoginAsync(LoginViewModel loginModel)
        //{
        //    return await _loginRepository.ValidateUserAsync(loginModel);
        //}
        public async Task<User?> LoginAsync(LoginViewModel loginModel)
        {
            return await _loginRepository.ValidateUserAsync(loginModel);
        }
        public async Task<UserType?> GetUserTypeAsync(int userTypId)
        {
            return await _loginRepository.GetUserTypeAsync(userTypId);
        }
    }
}

