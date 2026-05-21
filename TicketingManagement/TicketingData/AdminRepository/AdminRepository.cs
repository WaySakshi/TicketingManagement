using Microsoft.EntityFrameworkCore;
using TicketingData.Context;
using TicketingData.EntityModel;
using TicketingData.EntityModel.Admin;
using TicketingData.Filters;
using TicketingModel.Admin;

namespace TicketingData.AdminRepository
{
    public class AdminRepository : IAdminRepository
    {
        private readonly ApplicationDbContext _context;

        public AdminRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<(List<Admin>, int TotalCount)> GetAllAsync(
            Dictionary<string, (string, string)> filters)
        {
            var query = _context.Admin
                .Where(a => a.IsDeleted == null)
                .OrderByDescending(a => a.CreatedOn)
                .AsNoTracking();

            query = QueryableExtensions.CreateLinqQueryWithApplyFilters(
                query, filters, out int totalCount);

            var data = await query.ToListAsync();
            return (data, totalCount);
        }

        public async Task<Admin?> GetByIdAsync(int id)
        {
            return await _context.Admin.FindAsync(id);
        }

        public async Task<Admin?> GetByUsernameAsync(string username)
        {
            return await _context.Admin
                .FirstOrDefaultAsync(a =>
                    a.Username == username &&
                    a.IsDeleted == null);
        }

        public async Task<Admin?> GetByEmailAsync(string email)
        {
            return await _context.Admin
                .FirstOrDefaultAsync(a =>
                    a.Email == email &&
                    a.IsDeleted == null);
        }

        public async Task AddAsync(Admin admin)
        {
            await _context.Admin.AddAsync(admin);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Admin admin)
        {
            _context.Admin.Update(admin);
            await _context.SaveChangesAsync();
        }

        public async Task<int> DeleteAsync(int id)
        {
            var admin = await _context.Admin.FindAsync(id);
            if (admin == null)
                return 0;

            admin.IsDeleted = DateTime.Now;
            _context.Admin.Update(admin);

            return await _context.SaveChangesAsync() > 0 ? 1 : 0;
        }

        public async Task<bool> ExistsAsync(string username, int idToExclude)
        {
            if (string.IsNullOrWhiteSpace(username))
                return false;

            username = username.Trim().ToLower();

            return await _context.Admin.AnyAsync(a =>
                a.Username != null &&
                a.Username.ToLower() == username &&
                a.Id != idToExclude &&
                a.IsDeleted == null);
        }

        public async Task<bool> EmailExistsAsync(string email, int idToExclude)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            email = email.Trim().ToLower();

            return await _context.Admin.AnyAsync(a =>
                a.Email != null &&
                a.Email.ToLower() == email &&
                a.Id != idToExclude &&
                a.IsDeleted == null);
        }

        public async Task<bool> MobileExistsAsync(string mobileNumber, int idToExclude)
        {
            if (string.IsNullOrWhiteSpace(mobileNumber))
                return false;

            mobileNumber = mobileNumber.Trim();

            return await _context.Admin.AnyAsync(a =>
                a.MobileNumber == mobileNumber &&
                a.Id != idToExclude &&
                a.IsDeleted == null);
        }
    }
}
