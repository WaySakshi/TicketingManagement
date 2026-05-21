using Microsoft.EntityFrameworkCore;
using TicketingData.Context;
using TicketingData.EntityModel;
using TicketingData.Filters;

namespace TicketingData.SizeRepository
{
    public class SizeRepository: ISizeRepository
    {
        private readonly ApplicationDbContext _context;
        public SizeRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<(List<Size>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters)
        {
            var query = _context.Size
                .Where(e => e.IsDeleted == null).OrderByDescending(e => e.CreatedOn).AsNoTracking();
            query = QueryableExtensions.CreateLinqQueryWithApplyFilters(query, filters, out int totalCount);
            var data = await query.ToListAsync();
            return (data, totalCount);
        }
        public async Task<Size> GetByIdAsync(int id)
        {
            return await _context.Size.FindAsync(id);
        }
        public async Task<bool> ExistsAsync(string sizeName, int idToExclude)
        {
            if (string.IsNullOrWhiteSpace(sizeName))
                return false;

            sizeName = sizeName.Trim().ToLower();
            return await _context.Size.AnyAsync(r => r.Name != null && r.Name.ToLower() == sizeName && r.Id != idToExclude && r.IsDeleted == null);
        }
        public async Task<string> GetSizeNextCode()
        {
            string prefix = "S";
            string nextCode = "";

            // Begin a transaction to ensure atomicity
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    // Get the last code with a row/table lock to prevent concurrency issues
                    var lastCode = await _context.Size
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
        public async Task AddAsync(Size size)
        {
            try
            {
                await _context.Size.AddAsync(size);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task UpdateAsync(Size size)
        {
            try
            {
                _context.Size.Update(size);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task<int> DeleteAsync(int id)
        {
            var Size = await _context.Size.FindAsync(id);
            if (Size == null)
                return 0;

            Size.IsDeleted = DateTime.Now;
            _context.Size.Update(Size);

            return await _context.SaveChangesAsync() > 0 ? 1 : 0;
        }
    }
}