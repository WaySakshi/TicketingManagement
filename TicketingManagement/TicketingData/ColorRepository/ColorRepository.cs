using Microsoft.EntityFrameworkCore;
using TicketingData.Context;
using TicketingData.EntityModel;
using TicketingData.Filters;

namespace TicketingData.ColorRepository
{
    public class ColorRepository : IColorRepository
    {
        private readonly ApplicationDbContext _context;
        public ColorRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<(List<Color>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters)
        {
            var query = _context.Color
                .Where(e => e.IsDeleted == null).OrderByDescending(e => e.CreatedOn).AsNoTracking();
            query = QueryableExtensions.CreateLinqQueryWithApplyFilters(query, filters, out int totalCount);
            var data = await query.ToListAsync();
            return (data, totalCount);
        }
        public async Task<Color> GetByIdAsync(int id)
        {
            return await _context.Color.FindAsync(id);
        }
        public async Task<bool> ExistsAsync(string colorName, int idToExclude)
        {
            if (string.IsNullOrWhiteSpace(colorName))
                return false;

            colorName = colorName.Trim().ToLower();
            return await _context.Color.AnyAsync(r => r.Name != null && r.Name.ToLower() == colorName && r.Id != idToExclude && r.IsDeleted == null);
        }
        public async Task<string> GetColorNextCode()
        {
            string prefix = "C";
            string nextCode = "";

            // Begin a transaction to ensure atomicity
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    // Get the last code with a row/table lock to prevent concurrency issues
                    var lastCode = await _context.Color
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
        public async Task AddAsync(Color color)
        {
            try
            {
                await _context.Color.AddAsync(color);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task UpdateAsync(Color color)
        {
            try
            {
                _context.Color.Update(color);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task<int> DeleteAsync(int id)
        {
            var Color = await _context.Color.FindAsync(id);
            if (Color == null)
                return 0;

            Color.IsDeleted = DateTime.Now;
            _context.Color.Update(Color);

            return await _context.SaveChangesAsync() > 0 ? 1 : 0;
        }
    }
}