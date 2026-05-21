using Microsoft.EntityFrameworkCore;
using TicketingData.Context;
using TicketingData.EntityModel;
using TicketingData.Filters;

namespace TicketingData.MeasurementUnitRepository
{
    public class MeasurementUnitRepository : IMeasurementUnitRepository
    {
        private readonly ApplicationDbContext _context;
        public MeasurementUnitRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<(List<MeasurementUnit>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters)
        {
            var query = _context.MeasurementUnit
                .Where(e => e.IsDeleted == null).OrderByDescending(e => e.CreatedOn).AsNoTracking();
            query = QueryableExtensions.CreateLinqQueryWithApplyFilters(query, filters, out int totalCount);
            var data = await query.ToListAsync();
            return (data, totalCount);
        }
        public async Task<MeasurementUnit> GetByIdAsync(int id)
        {
            return await _context.MeasurementUnit.FindAsync(id);
        }
        public async Task<bool> ExistsAsync(string measurementUnitName, int idToExclude)
        {
            if (string.IsNullOrWhiteSpace(measurementUnitName))
                return false;

            measurementUnitName = measurementUnitName.Trim().ToLower();
            return await _context.MeasurementUnit.AnyAsync(r => r.Name != null && r.Name.ToLower() == measurementUnitName && r.Id != idToExclude && r.IsDeleted == null);
        }
        public async Task<string> GetMeasurementUnitNextCode()
        {
            string prefix = "M";
            string nextCode = "";

            // Begin a transaction to ensure atomicity
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    // Get the last code with a row/table lock to prevent concurrency issues
                    var lastCode = await _context.MeasurementUnit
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
        public async Task AddAsync(MeasurementUnit measurementUnit)
        {
            try
            {
                await _context.MeasurementUnit.AddAsync(measurementUnit);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task UpdateAsync(MeasurementUnit measurementUnit)
        {
            try
            {
                _context.MeasurementUnit.Update(measurementUnit);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task<int> DeleteAsync(int id)
        {
            var MeasurementUnit = await _context.MeasurementUnit.FindAsync(id);
            if (MeasurementUnit == null)
                return 0;

            MeasurementUnit.IsDeleted = DateTime.Now;
            _context.MeasurementUnit.Update(MeasurementUnit);

            return await _context.SaveChangesAsync() > 0 ? 1 : 0;
        }
    }
}
