using Microsoft.EntityFrameworkCore;
using TicketingData.Context;
using TicketingData.EntityModel;
using TicketingData.Filters;

namespace TicketingData.PriorityRepository
{
    public class PriorityRepository : IPriorityRepository
    {
        private readonly ApplicationDbContext _context;

        public PriorityRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<(List<Priority>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters)
        {
            var query = _context.Priority
                .Where(e => e.IsDeleted == null).OrderByDescending(e => e.CreatedOn).AsNoTracking();
            query = QueryableExtensions.CreateLinqQueryWithApplyFilters(query, filters, out int totalCount);
            var data = await query.ToListAsync();
            return (data, totalCount);
        }
        public async Task<Priority> GetByIdAsync(int id)
        {
            return await _context.Priority.FindAsync(id);
        }
        public async Task<Priority?> GetByNameAsync(string name)
        {
            return await _context.Priority
                .FirstOrDefaultAsync(r => r.Name == name);
        }

        public async Task AddAsync(Priority Priority)
        {
            await _context.Priority.AddAsync(Priority);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateAsync(Priority Priority)
        {
            _context.Priority.Update(Priority);
            await _context.SaveChangesAsync();
        }
        public async Task<int> DeleteAsync(int id)
        {
            //bool isUsed = await _context.User
            //    .AnyAsync(x => x.Id == id && x.IsDeleted == null);
                
            //if (isUsed)
            //    return -1;

            var Priority = await _context.Priority.FindAsync(id);
            if (Priority == null)
                return 0;

            Priority.IsDeleted = DateTime.Now;
            _context.Priority.Update(Priority);

            return await _context.SaveChangesAsync() > 0 ? 1 : 0;
        }
        public async Task<bool> ExistsAsync(string PriorityName, int idToExclude)
        {
            if (string.IsNullOrWhiteSpace(PriorityName))
                return false;

            PriorityName = PriorityName.Trim().ToLower();

            return await _context.Priority
                .AnyAsync(r => r.Name != null &&
                               r.Name.ToLower() == PriorityName &&
                               r.Id != idToExclude &&
                               r.IsDeleted == null);
        }
    }
}
