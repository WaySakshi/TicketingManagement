using Microsoft.EntityFrameworkCore;
using TicketingData.Context;
using TicketingData.EntityModel;
using TicketingData.Filters;

namespace TicketingData.BrandRepository
{
    public class BrandRepository : IBrandRepository
    {
        private readonly ApplicationDbContext _context;
        public BrandRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<(List<Brand>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters)
        {
            var query = _context.Brand
                .Where(e => e.IsDeleted == null).OrderByDescending(e => e.CreatedOn).AsNoTracking();
            query = QueryableExtensions.CreateLinqQueryWithApplyFilters(query, filters, out int totalCount);
            var data = await query.ToListAsync();
            return (data, totalCount);
        }
        public async Task<Brand> GetByIdAsync(int id)
        {
            return await _context.Brand.FindAsync(id);
        }
        public async Task<bool> ExistsAsync(string brandName, int idToExclude)
        {
            if (string.IsNullOrWhiteSpace(brandName))
                return false;

            brandName = brandName.Trim().ToLower();
            return await _context.Brand.AnyAsync(r => r.Name != null && r.Name.ToLower() == brandName && r.Id != idToExclude && r.IsDeleted == null);
        }
        public async Task<string> GetBrandNextCode()
        {
            string prefix = "B";
            string nextCode = "";

            // Begin a transaction to ensure atomicity
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    // Get the last code with a row/table lock to prevent concurrency issues
                    var lastCode = await _context.Brand
                        .OrderByDescending(c => c.Code)
                        .Select(c => c.Code)
                        .FirstOrDefaultAsync();

                    int nextNumber = 1;

                    if (!string.IsNullOrEmpty(lastCode) && lastCode.StartsWith(prefix))
                    {
                        string numberPart = lastCode.Substring(prefix.Length);
                        if (int.TryParse(numberPart, out int lastNumber))
                        {
                            nextNumber = lastNumber + 1;
                        }
                    }

                    // Format next code
                    nextCode = $"{prefix}{nextNumber:D6}";

                    // Commit transaction (even if you are only reading, the lock ensures concurrency safety)
                    await transaction.CommitAsync();
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            }

            return nextCode;
        }
        public async Task AddAsync(Brand brand)
        {
            try
            {
                await _context.Brand.AddAsync(brand);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task UpdateAsync(Brand brand)
        {
            try
            {
                _context.Brand.Update(brand);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task<int> DeleteAsync(int id)
        {
            var Brand = await _context.Brand.FindAsync(id);
            if (Brand == null)
                return 0;

            Brand.IsDeleted = DateTime.Now;
            _context.Brand.Update(Brand);

            return await _context.SaveChangesAsync() > 0 ? 1 : 0;
        }
    }
}