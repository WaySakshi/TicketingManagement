using Microsoft.EntityFrameworkCore;
using TicketingData.Context;
using TicketingData.EntityModel;
using TicketingData.Filters;

namespace TicketingData.DesignationRepository
{
    public class DesignationRepository : IDesignationRepository
    {
        private readonly ApplicationDbContext _context;

        public DesignationRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<(List<Designation>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters)
        {
            var query = _context.Designation
                .Where(e => e.IsDeleted == null).OrderByDescending(e => e.CreatedOn).AsNoTracking();
            query = QueryableExtensions.CreateLinqQueryWithApplyFilters(query, filters, out int totalCount);
            var data = await query.ToListAsync();
            return (data, totalCount);
        }
        public async Task<Designation> GetByIdAsync(int id)
        {
            return await _context.Designation.FindAsync(id);
        }
        public async Task<Designation?> GetByNameAsync(string name)
        {
            return await _context.Designation
                .FirstOrDefaultAsync(r => r.Name == name);
        }

        public async Task AddAsync(Designation Designation)
        {
            await _context.Designation.AddAsync(Designation);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateAsync(Designation Designation)
        {
            _context.Designation.Update(Designation);
            await _context.SaveChangesAsync();
        }
        public async Task<int> DeleteAsync(int id)
        {
            bool isUsed = await _context.User
                .AnyAsync(x => x.DesignationId == id && x.IsDeleted == null);
                
            if (isUsed)
                return -1;

            var Designation = await _context.Designation.FindAsync(id);
            if (Designation == null)
                return 0;

            Designation.IsDeleted = DateTime.Now;
            _context.Designation.Update(Designation);

            return await _context.SaveChangesAsync() > 0 ? 1 : 0;
        }
        public async Task<bool> ExistsAsync(string DesignationName, int idToExclude)
        {
            if (string.IsNullOrWhiteSpace(DesignationName))
                return false;

            DesignationName = DesignationName.Trim().ToLower();

            return await _context.Designation
                .AnyAsync(r => r.Name != null &&
                               r.Name.ToLower() == DesignationName &&
                               r.Id != idToExclude &&
                               r.IsDeleted == null);
        }
    }
}
