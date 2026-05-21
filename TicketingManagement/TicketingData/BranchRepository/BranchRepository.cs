using Microsoft.EntityFrameworkCore;
using TicketingData.Context;
using TicketingData.EntityModel;
using TicketingData.Filters;
using TicketingModel.Customer;

namespace TicketingData.BranchRepository
{
    public class BranchRepository : IBranchRepository
    {
        private readonly ApplicationDbContext _context;

        public BranchRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<(List<Branch>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters)
        {
            var query = _context.Branch
                .Where(e => e.IsDeleted == null).OrderByDescending(e => e.CreatedOn).AsNoTracking();
            query = QueryableExtensions.CreateLinqQueryWithApplyFilters(query, filters, out int totalCount);
            var data = await query.ToListAsync();
            return (data, totalCount);
        }
        public async Task<Branch> GetByIdAsync(int id)
        {
            return await _context.Branch.FindAsync(id);
        }
        public async Task<Branch?> GetByNameAsync(string name)
        {
            return await _context.Branch
                .FirstOrDefaultAsync(r => r.Name == name);
        }

        public async Task AddAsync(Branch Branch)
        {
            await _context.Branch.AddAsync(Branch);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateAsync(Branch Branch)
        {
            _context.Branch.Update(Branch);
            await _context.SaveChangesAsync();
        }
        public async Task<int> DeleteAsync(int id)
        {
            bool isUsed =
                await _context.User.AnyAsync(x => x.BranchId == id && x.IsDeleted == null)
                || await _context.Designation.AnyAsync(x => x.BranchId == id && x.IsDeleted == null)
                || await _context.Department.AnyAsync(x => x.BranchId == id && x.IsDeleted == null)
                || await _context.Priority.AnyAsync(x => x.BranchId == id && x.IsDeleted == null)
                || await _context.ComplaintType.AnyAsync(x => x.BranchId == id && x.IsDeleted == null)
                || await _context.Role.AnyAsync(x => x.BranchId == id && x.IsDeleted == null);

            if (isUsed)
                return -1;

            var branch = await _context.Branch.FindAsync(id);
            if (branch == null)
                return 0;

            branch.IsDeleted = DateTime.Now;
            _context.Branch.Update(branch);

            return await _context.SaveChangesAsync() > 0 ? 1 : 0;
        }

        public async Task<bool> ExistsAsync(string BranchName, int idToExclude)
        {
            if (string.IsNullOrWhiteSpace(BranchName))
                return false;

            BranchName = BranchName.Trim().ToLower();

            return await _context.Branch
                .AnyAsync(r => r.Name != null &&
                               r.Name.ToLower() == BranchName &&
                               r.Id != idToExclude &&
                               r.IsDeleted == null);
        }


        public async Task<List<BranchDropdownDto>> GetAllBranchesAsync()
        {
            return await _context.Branch
                .Where(x => x.IsActive == true && x.IsDeleted == null)
                .Select(x => new BranchDropdownDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    //Email = x.Email,
                    //ContactPerson = x.ContactPerson,
                    //Address = x.Address
                })
                .ToListAsync();
        }
    }
}
