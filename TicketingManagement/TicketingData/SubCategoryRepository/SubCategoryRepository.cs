using Microsoft.EntityFrameworkCore;
using TicketingData.Context;
using TicketingData.EntityModel;
using TicketingData.Filters;

namespace TicketingData.SubCategoryRepository
{
    public class SubCategoryRepository: ISubCategoryRepository
    {
        private readonly ApplicationDbContext _context;
        public SubCategoryRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<(List<SubCategory>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters)
        {
            var query = _context.SubCategory
                .Where(e => e.IsDeleted == null)
                .OrderByDescending(e => e.CreatedOn)
                .Include(s => s.Category)
                .AsNoTracking();
            query = QueryableExtensions.CreateLinqQueryWithApplyFilters(query, filters, out int totalCount);

            var data = await query.ToListAsync();
            return (data, totalCount);
        }
        public async Task<SubCategory> GetByIdAsync(int id)
        {
            return await _context.SubCategory.FindAsync(id);
        }
        public async Task<bool> ExistsAsync(string subCategoryName, int categoryId, int idToExclude = 0)
        {
            if (string.IsNullOrWhiteSpace(subCategoryName))
                return false;

            subCategoryName = subCategoryName.Trim().ToLower();
            return await _context.SubCategory
                .AnyAsync(sc =>
                    sc.Name != null &&
                    sc.Name.ToLower() == subCategoryName &&  // same name
                    sc.CategoryId == categoryId &&           // same category
                    sc.Id != idToExclude &&                  // exclude current record (for edit)
                    sc.IsDeleted == null                      // only active records
                );
        }
        public async Task<string> GetSubCategoryNextCode()
        {
            string prefix = "S";
            string nextCode = "";

            // Begin a transaction for concurrency safety
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    // Get the last SubCategory code (locked during transaction)
                    var lastCode = await _context.SubCategory
                                                 .OrderByDescending(sc => sc.Code)
                                                 .Select(sc => sc.Code)
                                                 .FirstOrDefaultAsync();

                    int nextNumber = 1;

                    if (!string.IsNullOrEmpty(lastCode) && lastCode.StartsWith(prefix))
                    {
                        // Extract numeric part
                        string numberPart = lastCode.Substring(prefix.Length);
                        if (int.TryParse(numberPart, out int lastNumber))
                        {
                            nextNumber = lastNumber + 1;
                        }
                    }

                    // Format next code with leading zeros (6 digits)
                    nextCode = $"{prefix}{nextNumber:D6}";

                    // Commit the transaction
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
        public async Task AddAsync(SubCategory subCategory)
        {
            try
            {
                await _context.SubCategory.AddAsync(subCategory);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task UpdateAsync(SubCategory subCategory)
        {
            _context.SubCategory.Update(subCategory);
            await _context.SaveChangesAsync();
        }
        public async Task<int> DeleteAsync(int id)
        {
            var SubCategory = await _context.SubCategory.FindAsync(id);
            if (SubCategory == null)
                return 0;

            SubCategory.IsDeleted = DateTime.Now;
            _context.SubCategory.Update(SubCategory);

            return await _context.SaveChangesAsync() > 0 ? 1 : 0;
        }
        public async Task<(List<SubCategory>, int TotalCount)> GetSubCategorybyCategoryIdDropdown(Dictionary<string, (string, string)> filters,int categoryId)
        {
            var query = _context.SubCategory
                .Where(e => e.IsDeleted == null && e.CategoryId == categoryId)
                .OrderByDescending(e => e.CreatedOn)
                .AsNoTracking();
            //query = QueryableExtensions.CreateLinqQueryWithApplyFilters(query, filters, out int totalCount);
            var data = await query.ToListAsync();
            return (data, query.Count());
        }
    }
}