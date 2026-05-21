using Microsoft.EntityFrameworkCore;
using TicketingData.Context;
using TicketingData.EntityModel;
using TicketingData.Filters;

namespace TicketingData.RoleRepository
{
    public class RoleRepository : IRoleRepository
    {
        private readonly ApplicationDbContext _context;

        public RoleRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<(List<Role>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters)
        {
            var query = _context.Role
                .Where(e => e.IsDeleted == null).OrderByDescending(e => e.CreatedDate).AsNoTracking();
            query = QueryableExtensions.CreateLinqQueryWithApplyFilters(query, filters, out int totalCount);
            var data = await query.ToListAsync();
            return (data, totalCount);
        }
        public async Task<Role> GetByIdAsync(int id)
        {
            return await _context.Role.FindAsync(id);
        }
        public async Task<Role?> GetByNameAsync(string name)
        {
            return await _context.Role
                .FirstOrDefaultAsync(r => r.RoleName == name);
        }

        public async Task AddAsync(Role role)
        {
            await _context.Role.AddAsync(role);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateAsync(Role role)
        {
            _context.Role.Update(role);
            await _context.SaveChangesAsync();
        }
        public async Task<int> DeleteAsync(int id)
        {
            bool isUsed = await _context.User
                .AnyAsync(x => x.RoleId == id && x.IsDeleted == null);

            if (isUsed)
                return -1;

            var role = await _context.Role.FindAsync(id);
            if (role == null)
                return 0;

            role.IsDeleted = DateTime.Now;
            _context.Role.Update(role);

            return await _context.SaveChangesAsync() > 0 ? 1 : 0;
        }
        public async Task<bool> ExistsAsync(string roleName, int idToExclude)
        {
            if (string.IsNullOrWhiteSpace(roleName))
                return false;

            roleName = roleName.Trim().ToLower();

            return await _context.Role
                .AnyAsync(r => r.RoleName != null &&
                               r.RoleName.ToLower() == roleName &&
                               r.Id != idToExclude &&
                               r.IsDeleted == null);
        }
    }
}
