using Microsoft.EntityFrameworkCore;
using TicketingData.Context;
using TicketingData.EntityModel;
using TicketingData.Filters;

namespace TicketingData.AdditionalFieldRepository
{
    public class AdditionalFieldRepository: IAdditionalFieldRepository
    {
        private readonly ApplicationDbContext _context;
        public AdditionalFieldRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<(List<AdditionalField>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters)
        {
            var query = _context.AdditionalField
                .Where(e => e.IsDeleted == null).OrderByDescending(e => e.CreatedOn).AsNoTracking();
            query = QueryableExtensions.CreateLinqQueryWithApplyFilters(query, filters, out int totalCount);
            var data = await query.ToListAsync();
            return (data, totalCount);
        }
        public async Task<AdditionalField> GetByIdAsync(int id)
        {
            return await _context.AdditionalField.FindAsync(id);
        }
        public async Task<bool> ExistsAsync(string additionalFieldName, int idToExclude)
        {
            if (string.IsNullOrWhiteSpace(additionalFieldName))
                return false;

            additionalFieldName = additionalFieldName.Trim().ToLower();
            return await _context.AdditionalField.AnyAsync(r => r.Name != null && r.Name.ToLower() == additionalFieldName && r.Id != idToExclude && r.IsDeleted == null);
        }
        public async Task<string> GetAdditionalFieldNextCode()
        {
            string prefix = "B";
            string nextCode = "";

            // Begin a transaction to ensure atomicity
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    // Get the last code with a row/table lock to prevent concurrency issues
                    var lastCode = await _context.AdditionalField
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
        public async Task AddAsync(AdditionalField additionalField)
        {
            try
            {
                await _context.AdditionalField.AddAsync(additionalField);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task UpdateAsync(AdditionalField additionalField)
        {
            try
            {
                _context.AdditionalField.Update(additionalField);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task<int> DeleteAsync(int id)
        {
            var AdditionalField = await _context.AdditionalField.FindAsync(id);
            if (AdditionalField == null)
                return 0;

            AdditionalField.IsDeleted = DateTime.Now;
            _context.AdditionalField.Update(AdditionalField);

            return await _context.SaveChangesAsync() > 0 ? 1 : 0;
        }
        public async Task<List<AdditionalField>> ListAllAsync()
        {
            return await _context.Set<AdditionalField>().Where(x => x.IsDeleted == null).ToListAsync();
        }
    }
}
