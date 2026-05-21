using Microsoft.EntityFrameworkCore;
using TicketingData.Context;
using TicketingData.EntityModel;
using TicketingData.EntityModel.Company;
using TicketingModel.Login;
using TicketingModel.UserModel;

namespace TicketingData.LoginRepository
{
    public class LoginRepository : ILoginRepository
    {
        private readonly ApplicationDbContext _context;

        public LoginRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        //public async Task<bool> ValidateUserAsync(LoginViewModel model)
        //{
        //    var user = await _context.User
        //        .FirstOrDefaultAsync(u =>
        //            (u.UserName == model.UserName || u.PhoneNumber == model.UserName) &&
        //            u.Password == model.Password &&
        //            u.IsActive == true);

        //    return user != null;
        //}

        public async Task<User?> ValidateUserAsync(LoginViewModel model)
        {
            return await _context.User
                .AsNoTracking()
                .FirstOrDefaultAsync(u =>
                    (u.UserName == model.UserName || u.PhoneNumber == model.UserName) &&
                    u.Password == model.Password &&
                    u.IsActive);
        }
        public async Task<UserType?> GetUserTypeAsync(int userTypeId)
        {
            return await _context.UserType
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == userTypeId);
        }
    }
}
