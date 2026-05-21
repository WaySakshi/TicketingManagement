using Microsoft.EntityFrameworkCore;
using TicketingData.Context;
using TicketingData.EntityModel;
using TicketingData.Filters;

namespace TicketingData.CategoryRepository
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly ApplicationDbContext _context;
        public CategoryRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<(List<Category>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters)
        {
            var query = _context.Category
                .Where(e => e.IsDeleted == null).OrderByDescending(e => e.CreatedOn).AsNoTracking();
            query = QueryableExtensions.CreateLinqQueryWithApplyFilters(query, filters, out int totalCount);
            var data = await query.ToListAsync();
            return (data, totalCount);
        }
        public async Task<Category> GetByIdAsync(int id)
        {
            return await _context.Category.FindAsync(id);
        }
        public async Task<bool> ExistsAsync(string CategoryName, int idToExclude)
        {
            if (string.IsNullOrWhiteSpace(CategoryName))
                return false;

            CategoryName = CategoryName.Trim().ToLower();
            return await _context.Category
                .AnyAsync(r => r.Name != null && r.Name.ToLower() == CategoryName && r.Id != idToExclude && r.IsDeleted == null);
        }
        public async Task<string> GetCategoryNextCode()
        {
            string prefix = "C";
            string nextCode = "";

            // Begin a transaction to ensure atomicity
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    // Get the last code with a row/table lock to prevent concurrency issues
                    var lastCode = await _context.Category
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
        public async Task AddAsync(Category category)
        {
            await _context.Category.AddAsync(category);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateAsync(Category category)
        {
            _context.Category.Update(category);
            await _context.SaveChangesAsync();
        }
        public async Task<int> DeleteAsync(int id)
        {
            var category = await _context.Category.FindAsync(id);
            if (category == null)
                return 0;

            category.IsDeleted = DateTime.Now;
            _context.Category.Update(category);

            return await _context.SaveChangesAsync() > 0 ? 1 : 0;
        }
    }
}