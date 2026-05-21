using Microsoft.EntityFrameworkCore;
using TicketingData.Context;
using TicketingData.EntityModel.Company;
using TicketingData.Filters;

namespace TicketingData.CompanyRepository
{
    public class CompanyRepository : ICompanyRepository
    {
        private readonly ApplicationDbContext _context;

        public CompanyRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<(List<Company>, int TotalCount)> GetAllAsync(
            Dictionary<string, (string, string)> filters)
        {
            var query = _context.Company
                .Where(e => e.IsDeleted == null)
                .OrderByDescending(e => e.CreatedOn)
                .AsNoTracking();

            query = QueryableExtensions
                .CreateLinqQueryWithApplyFilters(query, filters, out int totalCount);

            var data = await query.ToListAsync();
            return (data, totalCount);
        }

        public async Task<Company?> GetByIdAsync(int id)
        {
            return await _context.Company.FindAsync(id);
        }
        public async Task<Company?> GetAsync()
        {
            var firstOrDefault = await _context.Company.FirstOrDefaultAsync();

            return firstOrDefault;
        }

        public async Task<Company?> GetByNameAsync(string name)
        {
            return await _context.Company
                .FirstOrDefaultAsync(c => c.CompanyName == name && c.IsDeleted == null);
        }

        public async Task AddAsync(Company company)
        {
            company.CreatedBy = 1;
            company.CreatedOn = DateTime.Now;
            await _context.Company.AddAsync(company);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Company company)
        {
            _context.Company.Update(company);
            await _context.SaveChangesAsync();
        }

        public async Task<int> DeleteAsync(int id)
        {
            bool isUsed =
                    await _context.User.AnyAsync(x => x.CompanyId == id && x.IsDeleted == null)
                    || await _context.Designation.AnyAsync(x => x.CompanyId == id && x.IsDeleted == null)
                    || await _context.Department.AnyAsync(x => x.CompanyId == id && x.IsDeleted == null)
                    || await _context.Priority.AnyAsync(x => x.CompanyId == id && x.IsDeleted == null)
                    || await _context.ComplaintType.AnyAsync(x => x.CompanyId == id && x.IsDeleted == null)
                    || await _context.Role.AnyAsync(x => x.CompanyId == id && x.IsDeleted == null);


            if (isUsed)
                return -1;

            var company = await _context.Company.FindAsync(id);
            if (company == null)
                return 0;

            company.IsDeleted = DateTime.Now;
            _context.Company.Update(company);

            return await _context.SaveChangesAsync() > 0 ? 1 : 0;
        }

        public async Task<bool> ExistsAsync(string companyName, int idToExclude)
        {
            if (string.IsNullOrWhiteSpace(companyName))
                return false;

            companyName = companyName.Trim().ToLower();

            return await _context.Company
                .AnyAsync(c =>
                    c.CompanyName != null &&
                    (c.CompanyName.ToLower() == companyName || c.CompanyCode == companyName) &&
                    c.Id != idToExclude &&
                    c.IsDeleted == null);
        }
    }
}
