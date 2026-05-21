using Microsoft.EntityFrameworkCore;
using TicketingData.Context;
using TicketingData.EntityModel;
using TicketingData.EntityModel.Status;
using TicketingData.Filters;

namespace TicketingData.StatusRepository
{
    public class StatusRepository : IStatusRepository
    {
        private readonly ApplicationDbContext _context;

        public StatusRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<(List<Status>, int TotalCount)> GetAllAsync(
            Dictionary<string, (string, string)> filters)
        {
            var query = _context.Status
                .Where(e => e.IsDeleted == null)
                .OrderByDescending(e => e.CreatedOn)
                .AsNoTracking();

            query = QueryableExtensions.CreateLinqQueryWithApplyFilters(
                query, filters, out int totalCount);

            var data = await query.ToListAsync();
            return (data, totalCount);
        }

        public async Task<Status?> GetByIdAsync(int id)
        {
            return await _context.Status.FindAsync(id);
        }

        public async Task<Status?> GetByNameAsync(string name)
        {
            return await _context.Status
                .FirstOrDefaultAsync(s => s.Name == name && s.IsDeleted == null);
        }

        public async Task AddAsync(Status status)
        {
            await _context.Status.AddAsync(status);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Status status)
        {
            _context.Status.Update(status);
            await _context.SaveChangesAsync();
        }

        public async Task<int> DeleteAsync(int id)
        {
            var status = await _context.Status.FindAsync(id);
            if (status == null)
                return 0;

            status.IsDeleted = DateTime.Now;
            _context.Status.Update(status);

            return await _context.SaveChangesAsync() > 0 ? 1 : 0;
        }

        public async Task<bool> ExistsAsync(string statusName, int idToExclude)
        {
            if (string.IsNullOrWhiteSpace(statusName))
                return false;

            statusName = statusName.Trim().ToLower();

            return await _context.Status
                .AnyAsync(s => s.Name != null &&
                               s.Name.ToLower() == statusName &&
                               s.Id != idToExclude &&
                               s.IsDeleted == null);
        }
    }
}
