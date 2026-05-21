using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TicketingData.Context;
using TicketingData.EntityModel;
using TicketingData.EntityModel.ComplainReason;
using TicketingData.Filters;
using TicketingModel.Item;

namespace TicketingData.ComplaintTypeRepository
{
    public class ComplaintTypeRepository : IComplaintTypeRepository
    {
        private readonly ApplicationDbContext _context;

        public ComplaintTypeRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<(List<ComplaintType>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters)
        {
            var query = _context.ComplaintType
                .Where(e => e.IsDeleted == null).OrderByDescending(e => e.CreatedOn).AsNoTracking();
            query = QueryableExtensions.CreateLinqQueryWithApplyFilters(query, filters, out int totalCount);
            var data = await query.ToListAsync();
            return (data, totalCount);
        }
        public async Task<ComplaintType> GetByIdAsync(int id)
        {
            return await _context.ComplaintType.FindAsync(id);
        }
        public async Task<ComplaintType?> GetByNameAsync(string name)
        {
            return await _context.ComplaintType
                .FirstOrDefaultAsync(r => r.Name == name);
        }

        public async Task AddAsync(ComplaintType ComplaintType)
        {
            await _context.ComplaintType.AddAsync(ComplaintType);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateAsync(ComplaintType ComplaintType)
        {
            _context.ComplaintType.Update(ComplaintType);
            await _context.SaveChangesAsync();
        }
        public async Task<int> DeleteAsync(int id)
        {
            //bool isUsed = await _context.User
            //    .AnyAsync(x => x.Id == id && x.IsDeleted == null);

            //if (isUsed)
            //    return -1;

            var ComplaintType = await _context.ComplaintType.FindAsync(id);
            if (ComplaintType == null)
                return 0;

            ComplaintType.IsDeleted = DateTime.Now;
            _context.ComplaintType.Update(ComplaintType);

            return await _context.SaveChangesAsync() > 0 ? 1 : 0;
        }
        public async Task<bool> ExistsAsync(string ComplaintTypeName, int idToExclude)
        {
            if (string.IsNullOrWhiteSpace(ComplaintTypeName))
                return false;

            ComplaintTypeName = ComplaintTypeName.Trim().ToLower();

            return await _context.ComplaintType
                .AnyAsync(r => r.Name != null &&
                               r.Name.ToLower() == ComplaintTypeName &&
                               r.Id != idToExclude &&
                               r.IsDeleted == null);
        }

        public async Task<string> GetLastCodeAsync()
        {
            return await _context.ComplaintType.Where(x=>x.IsDeleted == null)
                .OrderByDescending(x => x.Id)
                .Select(x => x.Code)
                .FirstOrDefaultAsync();
        }
        public async Task<List<BreakDownDto>> GetAllBreakdownAsync()
        {
            return await _context.ComplaintType.Where(x => x.IsActive == true && x.IsDeleted == null).Select(x => new BreakDownDto
            {
                Id = x.Id,
                Name = x.Name
            })
                .ToListAsync();
        }

        public async Task<(List<BreakDownDto>, int TotalCount)> GetAllFilterAsync(Dictionary<string, (string, string)> filters, int machineId)
        {
            var query =
            from ib in _context.Item_BreakDown.AsNoTracking()
            join ct in _context.ComplaintType.AsNoTracking()
                on ib.BreakDownId equals ct.Id
            where ib.IsDeleted == null && ct.IsDeleted == null && ib.ItemId == machineId
            select new BreakDownDto
            {
                Id = ct.Id,
                Name = ct.Name
            };

            var data = await query.ToListAsync();
            return (data, query.Count());
        }
    }
}
