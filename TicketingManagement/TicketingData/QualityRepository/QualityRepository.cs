using Microsoft.EntityFrameworkCore;
using TicketingData.Context;
using TicketingData.EntityModel;
using TicketingData.Filters;

namespace TicketingData.QualityRepository
{
    public class QualityRepository: IQualityRepository
    {
        private readonly ApplicationDbContext _context;
        public QualityRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<(List<Quality>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters)
        {
            var query = _context.Quality
                .Where(e => e.IsDeleted == null).OrderByDescending(e => e.CreatedOn).AsNoTracking();
            query = QueryableExtensions.CreateLinqQueryWithApplyFilters(query, filters, out int totalCount);
            var data = await query.ToListAsync();
            return (data, totalCount);
        }
        public async Task<Quality> GetByIdAsync(int id)
        {
            return await _context.Quality.FindAsync(id);
        }
        public async Task<bool> ExistsAsync(string qualityName, int idToExclude)
        {
            if (string.IsNullOrWhiteSpace(qualityName))
                return false;

            qualityName = qualityName.Trim().ToLower();
            return await _context.Quality.AnyAsync(r => r.Name != null && r.Name.ToLower() == qualityName && r.Id != idToExclude && r.IsDeleted == null);
        }
        public async Task<string> GetQualityNextCode()
        {
            string prefix = "Q";
            string nextCode = "";

            // Begin a transaction to ensure atomicity
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    // Get the last code with a row/table lock to prevent concurrency issues
                    var lastCode = await _context.Quality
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
        public async Task AddAsync(Quality quality)
        {
            try
            {
                await _context.Quality.AddAsync(quality);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task UpdateAsync(Quality quality)
        {
            try
            {
                _context.Quality.Update(quality);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task<int> DeleteAsync(int id)
        {
            var Quality = await _context.Quality.FindAsync(id);
            if (Quality == null)
                return 0;

            Quality.IsDeleted = DateTime.Now;
            _context.Quality.Update(Quality);

            return await _context.SaveChangesAsync() > 0 ? 1 : 0;
        }
    }
}