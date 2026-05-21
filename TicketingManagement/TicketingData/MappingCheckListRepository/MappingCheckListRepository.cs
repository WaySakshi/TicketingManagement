using Microsoft.EntityFrameworkCore;
using TicketingData.Context;
using TicketingData.EntityModel.MappingCheckList;
using TicketingData.Filters;

namespace TicketingData.MappingCheckListRepository
{
    public class MappingCheckListRepository : IMappingCheckListRepository
    {
        private readonly ApplicationDbContext _context;

        public MappingCheckListRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        //public async Task<(List<MappingCheckList>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters)
        //{
        //    var query = _context.MappingCheckList
        //        .Where(e => e.IsDeleted == null)
        //        .OrderByDescending(e => e.CreatedOn)
        //        .AsNoTracking();

        //    query = QueryableExtensions.CreateLinqQueryWithApplyFilters(query, filters, out int totalCount);
        //    var data = await query.ToListAsync();
        //    return (data, totalCount);
        //}

        public async Task<(List<MappingCheckList>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters)
        {
            var query = _context.MappingCheckList
                .Where(e => e.IsDeleted == null)
                .OrderByDescending(e => e.CreatedOn)
                .AsNoTracking()
                .Select(e => new MappingCheckList
                {
                    Id = e.Id,
                    CheckListId = e.CheckListId,
                    MachineId = e.MachineId,
                    CreatedBy = e.CreatedBy,
                    CreatedOn = e.CreatedOn,
                    UpdatedBy = e.UpdatedBy,
                    UpdatedOn = e.UpdatedOn,
                    IsDeleted = e.IsDeleted,
                    CheckListName = _context.CheckList
                        .Where(c => c.Id == e.CheckListId && c.IsDeleted == null)
                        .Select(c => c.Name)
                        .FirstOrDefault(),
                    MachineName = _context.Item
                        .Where(i => i.Id == e.MachineId && i.IsDeleted == null)
                        .Select(i => i.Name)
                        .FirstOrDefault()
                });

            query = QueryableExtensions.CreateLinqQueryWithApplyFilters(query, filters, out int totalCount);
            var data = await query.ToListAsync();
            return (data, totalCount);
        }

        public async Task<MappingCheckList> GetByIdAsync(int id)
        {
            return await _context.MappingCheckList.FindAsync(id);
        }

        public async Task AddAsync(MappingCheckList mappingCheckList)
        {
            await _context.MappingCheckList.AddAsync(mappingCheckList);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(MappingCheckList mappingCheckList)
        {
            _context.MappingCheckList.Update(mappingCheckList);
            await _context.SaveChangesAsync();
        }

        public async Task<int> DeleteAsync(int id)
        {
            var mappingCheckList = await _context.MappingCheckList.FindAsync(id);
            if (mappingCheckList == null)
                return 0;

            mappingCheckList.IsDeleted = DateTime.Now;
            _context.MappingCheckList.Update(mappingCheckList);
            return await _context.SaveChangesAsync() > 0 ? 1 : 0;
        }

        public async Task<bool> ExistsAsync(int checkListId, int machineId, int idToExclude)
        {
            return await _context.MappingCheckList
                .AnyAsync(r => r.CheckListId == checkListId &&
                               r.MachineId == machineId &&
                               r.Id != idToExclude &&
                               r.IsDeleted == null);
        }
    }

}
