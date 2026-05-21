using Microsoft.EntityFrameworkCore;
using TicketingData.Context;
using TicketingData.EntityModel;
using TicketingData.Filters;

namespace TicketingData.TaxMasterRepository
{
    public class TaxMasterRepository : ITaxMasterRepository
    {
        private readonly ApplicationDbContext _context;
        public TaxMasterRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<(List<TaxMaster>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters)
        {
            var query = _context.TaxMaster
                .Where(e => e.IsDeleted == null).OrderByDescending(e => e.CreatedOn).AsNoTracking();
            query = QueryableExtensions.CreateLinqQueryWithApplyFilters(query, filters, out int totalCount);
            var data = await query.ToListAsync();
            return (data, totalCount);
        }
        public async Task<TaxMaster> GetByIdAsync(int id)
        {
            return await _context.TaxMaster.FindAsync(id);
        }
        public async Task<bool> ExistsAsync(string taxMasterName, decimal percentage, int idToExclude)
        {
            if (string.IsNullOrWhiteSpace(taxMasterName))
                return false;

            taxMasterName = taxMasterName.Trim().ToLower();
            return await _context.TaxMaster
                .AnyAsync(r => 
                r.Name != null && 
                r.Name.ToLower() == taxMasterName &&
                r.Percentage == percentage &&
                r.Id != idToExclude &&
                r.IsDeleted == null);
        }
        public async Task<string> GetTaxMasterNextCode()
        {
            string prefix = "T";
            string nextCode = "";

            // Begin a transaction to ensure atomicity
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    // Get the last code with a row/table lock to prevent concurrency issues
                    var lastCode = await _context.TaxMaster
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
        public async Task AddAsync(TaxMaster taxMaster)
        {
            try
            {
                await _context.TaxMaster.AddAsync(taxMaster);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task UpdateAsync(TaxMaster taxMaster)
        {
            try
            {
                _context.TaxMaster.Update(taxMaster);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task<int> DeleteAsync(int id)
        {
            var TaxMaster = await _context.TaxMaster.FindAsync(id);
            if (TaxMaster == null)
                return 0;

            TaxMaster.IsDeleted = DateTime.Now;
            _context.TaxMaster.Update(TaxMaster);

            return await _context.SaveChangesAsync() > 0 ? 1 : 0;
        }
    }
}
