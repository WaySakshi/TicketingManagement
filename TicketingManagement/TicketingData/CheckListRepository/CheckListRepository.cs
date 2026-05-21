
using Microsoft.EntityFrameworkCore;
using TicketingData.Context;
using TicketingData.EntityModel.CheckList;
using TicketingData.Filters;


namespace TicketingData.CheckListRepository
{
    public class CheckListRepository : ICheckListRepository
    {
        private readonly ApplicationDbContext _context;

        public CheckListRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<(List<CheckList>, int TotalCount)> GetAllAsync(
            Dictionary<string, (string, string)> filters)
        {
            var query = _context.CheckList
                .Where(e => e.IsDeleted == null)
                .OrderByDescending(e => e.CreatedOn)
                .AsNoTracking();

            query = QueryableExtensions.CreateLinqQueryWithApplyFilters(
                query, filters, out int totalCount);

            var data = await query.ToListAsync();
            return (data, totalCount);
        }

        public async Task<CheckList?> GetByIdAsync(int id)
        {
            return await _context.CheckList.FindAsync(id);
        }

        public async Task<CheckList?> GetByNameAsync(string name)
        {
            return await _context.CheckList
                .FirstOrDefaultAsync(c => c.Name == name && c.IsDeleted == null);
        }

        //public async Task UpdateAsync(CheckList checklist)
        //{
        //    _context.CheckList.Update(checklist);
        //    await _context.SaveChangesAsync();
        //}

        //public async Task AddAsync(CheckList checklist)
        //{
        //    await _context.CheckList.AddAsync(checklist);
        //    await _context.SaveChangesAsync();
        //}


        //public async Task UpdateAsync(CheckList checklist)
        //{
        //    var existing = await _context.CheckList.FindAsync(checklist.Id);

        //    if (existing == null)
        //        return;

        //    existing.Name = checklist.Name;
        //    existing.Description = checklist.Description;
        //    existing.IsMandatory = checklist.IsMandatory;
        //    existing.UpdatedBy = checklist.UpdatedBy;
        //    existing.UpdatedOn = DateTime.Now;

        //    await _context.SaveChangesAsync();
        //} 

        public async Task AddAsync(CheckList checklist)
        {
            await _context.CheckList.AddAsync(checklist);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(CheckList checklist)
        {
            var existing = await _context.CheckList
                .Include(x => x.CheckListChildren)  // Children bhi load karo
                .FirstOrDefaultAsync(x => x.Id == checklist.Id);

            if (existing == null) return;

            // ── Parent fields update ──────────────────────────────
            existing.Name = checklist.Name;
            existing.Description = checklist.Description;
            existing.IsMandatory = checklist.IsMandatory;
            existing.UpdatedOn = DateTime.Now;

            // ── Purane children DELETE karo ───────────────────────
            _context.CheckListItem.RemoveRange(existing.CheckListChildren);

            // ── Naye children ADD karo ────────────────────────────
            if (checklist.CheckListChildren != null && checklist.CheckListChildren.Any())
            {
                foreach (var child in checklist.CheckListChildren)
                {
                    existing.CheckListChildren.Add(new CheckListItem
                    {
                        CheckListId = existing.Id,
                        Name = child.Name,
                        IsMandatory = child.IsMandatory,
                        CreatedOn = DateTime.Now
                    });
                }
            }

            await _context.SaveChangesAsync();
        }

        //public async Task<int> DeleteAsync(int id)
        //{
        //    var checklist = await _context.CheckList.FindAsync(id);
        //    if (checklist == null)
        //        return 0;

        //    checklist.IsDeleted = DateTime.Now;
        //    _context.CheckList.Update(checklist);

        //    return await _context.SaveChangesAsync() > 0 ? 1 : 0;
        //}

        public async Task<int> DeleteAsync(int id)
        {
            var checklist = await _context.CheckList
                .Include(x => x.CheckListChildren) 
                .FirstOrDefaultAsync(x => x.Id == id);

            if (checklist == null)
                return 0;

            // Parent soft delete
            checklist.IsDeleted = DateTime.Now;

            // Children soft delete
            if (checklist.CheckListChildren != null && checklist.CheckListChildren.Any())
            {
                foreach (var child in checklist.CheckListChildren)
                {
                    child.IsDeleted = DateTime.Now;
                }
            }

            return await _context.SaveChangesAsync() > 0 ? 1 : 0;
        }

        public async Task<bool> ExistsAsync(string name, int idToExclude)
        {
            if (string.IsNullOrWhiteSpace(name))
                return false;

            name = name.Trim().ToLower();

            return await _context.CheckList
                .AnyAsync(c => c.Name != null &&
                               c.Name.ToLower() == name &&
                               c.Id != idToExclude &&
                               c.IsDeleted == null);
        }
    }
}
