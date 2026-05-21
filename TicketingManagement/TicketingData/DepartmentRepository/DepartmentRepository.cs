using Microsoft.EntityFrameworkCore;
using TicketingData.Context;
using TicketingData.EntityModel;
using TicketingData.Filters;

namespace TicketingData.DepartmentRepository
{
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly ApplicationDbContext _context;

        public DepartmentRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<(List<Department>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters)
        {
            var query = _context.Department
                .Where(e => e.IsDeleted == null).OrderByDescending(e => e.CreatedOn).AsNoTracking();
            query = QueryableExtensions.CreateLinqQueryWithApplyFilters(query, filters, out int totalCount);
            var data = await query.ToListAsync();
            return (data, totalCount);
        }
        public async Task<Department> GetByIdAsync(int id)
        {
            return await _context.Department.FindAsync(id);
        }
        public async Task<Department?> GetByNameAsync(string name)
        {
            return await _context.Department
                .FirstOrDefaultAsync(r => r.Name == name);
        }

        public async Task AddAsync(Department Department)
        {
            await _context.Department.AddAsync(Department);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateAsync(Department Department)
        {
            _context.Department.Update(Department);
            await _context.SaveChangesAsync();
        }
        public async Task<int> DeleteAsync(int id)
        {
            bool isUsed = await _context.User
                .AnyAsync(x => x.DepartmentId == id && x.IsDeleted == null);

            if (isUsed)
                return -1;

            var Department = await _context.Department.FindAsync(id);
            if (Department == null)
                return 0;

            Department.IsDeleted = DateTime.Now;
            _context.Department.Update(Department);

            return await _context.SaveChangesAsync() > 0 ? 1 : 0;
        }
        public async Task<bool> ExistsAsync(string DepartmentName, int idToExclude)
        {
            if (string.IsNullOrWhiteSpace(DepartmentName))
                return false;

            DepartmentName = DepartmentName.Trim().ToLower();

            return await _context.Department
                .AnyAsync(r => r.Name != null &&
                               r.Name.ToLower() == DepartmentName &&
                               r.Id != idToExclude &&
                               r.IsDeleted == null);
        }
    }
}
