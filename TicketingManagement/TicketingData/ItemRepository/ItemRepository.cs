using Microsoft.EntityFrameworkCore;
using TicketingData.Context;
using TicketingData.EntityModel;
using TicketingData.EntityModel.Document;
using TicketingData.Filters;

namespace TicketingData.ItemRepository
{
    public class ItemRepository: IItemRepository
    {
        private readonly ApplicationDbContext _context;
        public ItemRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        //public async Task<(List<Item>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters,int? departmentid)
        //{
        //    var query = _context.Item.Where(e => e.IsDeleted == null).OrderByDescending(e => e.CreatedOn).Select(x => new Item              
        //    {
        //        Id = x.Id,
        //        Name = x.Name,
        //        Code= x.Code,
        //        IsActive=x.IsActive,

        //        CategoryId= x.CategoryId,
        //        CategoryName = x.Category.Name,

        //        SubCategoryId = x.SubCategoryId,
        //        SubCategoryName = x.SubCategory.Name,

        //        BrandId = x.BrandId,
        //        BrandName = x.Brand.Name,

        //        SizeId = x.SizeId,
        //        SizeName = x.Size.Name,

        //        ColorId = x.ColorId,
        //        ColorName = x.Color.Name,

        //        QualityId = x.QualityId,
        //        QualityName = x.Quality.Name,

        //        DepartmentId = x.DepartmentId,
        //        DepartmentName = x.Department.Name,

        //        Mrp = x.Mrp,
        //        Sellprice= x.Sellprice,
        //        Costprice=x.Costprice
        //    });

        //    query = QueryableExtensions.CreateLinqQueryWithApplyFilters(query, filters, out int totalCount);
        //    var data = await query.AsNoTracking().ToListAsync();
        //    return (data, totalCount);
        //}

        //public async Task<(List<Item>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters,int? usertypeid,List<int>? departmentIds)
        //{
        //    IQueryable<Item> query;

        //    // Normal user + no department → NO RECORDS
        //    if (usertypeid == 0 && (!departmentid.HasValue || departmentid == 0))
        //    {
        //        query = _context.Item.Where(x => false); // returns zero rows
        //    }
        //    else
        //    {
        //        query = _context.Item
        //        .Where(e => e.IsDeleted == null)
        //        .OrderByDescending(e => e.CreatedOn)
        //        .Select(x => new Item
        //        {
        //            Id = x.Id,
        //            Name = x.Name,
        //            Code = x.Code,
        //            IsActive = x.IsActive,
        //            BarCode = x.BarCode,

        //            CategoryId = x.CategoryId,
        //            CategoryName = x.Category.Name,

        //            SubCategoryId = x.SubCategoryId,
        //            SubCategoryName = x.SubCategory.Name,

        //            BrandId = x.BrandId,
        //            BrandName = x.Brand.Name,

        //            SizeId = x.SizeId,
        //            SizeName = x.Size.Name,

        //            ColorId = x.ColorId,
        //            ColorName = x.Color.Name,

        //            QualityId = x.QualityId,
        //            QualityName = x.Quality.Name,

        //            DepartmentId = x.DepartmentId,
        //            DepartmentName = x.Department.Name,

        //            Mrp = x.Mrp,
        //            Sellprice = x.Sellprice,
        //            Costprice = x.Costprice
        //        });

        //        // 🔵 Case 2 & 3: Department-based filtering
        //        if (departmentid.HasValue && departmentid > 0)
        //        {
        //            query = query.Where(x => x.DepartmentId == departmentid.Value);
        //        }
        //        // 🟢 Admin + no department → all records (do nothing)
        //    }

        //    query = QueryableExtensions.CreateLinqQueryWithApplyFilters(
        //    query, filters, out int totalCount);

        //    var data = await query.AsNoTracking().ToListAsync();

        //    return (data, totalCount);
        //}

        public async Task<(List<Item>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters, int? usertypeid, List<int>? departmentIds)  // ✅ List<int>
        {
            IQueryable<Item> query;

            // CASE 1: Normal user + no departments → NO RECORDS
            if (usertypeid == 0 && (departmentIds == null || departmentIds.Count == 0))
            {
                query = _context.Item.Where(x => false);
            }
            else
            {
                query = _context.Item
                    .Where(e => e.IsDeleted == null)
                    .OrderByDescending(e => e.CreatedOn)
                    .Select(x => new Item
                    {
                        Id = x.Id,
                        Name = x.Name,
                        Code = x.Code,
                        IsActive = x.IsActive,
                        BarCode = x.BarCode,
                        CategoryId = x.CategoryId,
                        CategoryName = x.Category.Name,
                        SubCategoryId = x.SubCategoryId,
                        SubCategoryName = x.SubCategory.Name,
                        BrandId = x.BrandId,
                        BrandName = x.Brand.Name,
                        SizeId = x.SizeId,
                        SizeName = x.Size.Name,
                        ColorId = x.ColorId,
                        ColorName = x.Color.Name,
                        QualityId = x.QualityId,
                        QualityName = x.Quality.Name,
                        DepartmentId = x.DepartmentId,
                        DepartmentName = x.Department.Name,
                        Mrp = x.Mrp,
                        Sellprice = x.Sellprice,
                        Costprice = x.Costprice
                    });

                // CASE 2: Department user → filter by assigned departments
                if (departmentIds != null && departmentIds.Count > 0)
                {
                    query = query.Where(x => departmentIds.Contains(x.DepartmentId.Value));
                }
                // CASE 3: Admin + no departments → all records (do nothing)
            }

            query = QueryableExtensions.CreateLinqQueryWithApplyFilters(
                query, filters, out int totalCount);

            var data = await query.AsNoTracking().ToListAsync();
            return (data, totalCount);
        }

        public async Task<(List<Item>, int TotalCount)> GetAlldropdownAsync(Dictionary<string, (string, string)> filters)
        {
            var query = _context.Item.Where(e => e.IsDeleted == null).OrderByDescending(e => e.CreatedOn).AsNoTracking();
            query = QueryableExtensions.CreateLinqQueryWithApplyFilters(query, filters, out int totalCount);
            var data = await query.ToListAsync();
            return (data, totalCount);
        }

        public async Task<(List<BarCodePrintingType>, int TotalCount)> GetAllBarcodePrintingTypeAsync(Dictionary<string, (string, string)> filters)
        {
            var query = _context.BarCodePrintingType.AsNoTracking();
            query = QueryableExtensions.CreateLinqQueryWithApplyFilters(query, filters, out int totalCount);
            var data = await query.ToListAsync();
            return (data, totalCount);
        }
        public async Task<(List<ItemType>, int TotalCount)> GetAllItemTypeAsync(Dictionary<string, (string, string)> filters)
        {
            var query = _context.ItemType.AsNoTracking();
            query = QueryableExtensions.CreateLinqQueryWithApplyFilters(query, filters, out int totalCount);
            var data = await query.ToListAsync();
            return (data, totalCount);
        }
        //public async Task<Item> GetByIdAsync(int id)
        //{
        //    return await _context.Item.FindAsync(id);
        //}

        public async Task<Item> GetByIdAsync(int id)
        {
            return await _context.Item
                .Include(x => x.Department)
                .FirstOrDefaultAsync(x => x.Id == id);
        }
        public async Task<string> GetItemNextCode()
        {
            string prefix = "I";
            string nextCode = "";

            // Begin a transaction to ensure atomicity
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    // Get the last code with a row/table lock to prevent concurrency issues
                    var lastCode = await _context.Item.OrderByDescending(c => c.Code).Select(c => c.Code).FirstOrDefaultAsync();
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
        public async Task SaveAsync(Item model)
        {
            using var tx = await _context.Database.BeginTransactionAsync();

            if (model.Id == 0)
                _context.Item.Add(model);
            else
                _context.Item.Update(model);

            await _context.SaveChangesAsync();
            await tx.CommitAsync();
        }
        public async Task DeleteChildrenAsync(int itemId)
        {
            _context.ItemAdditionalFields.RemoveRange(
                _context.ItemAdditionalFields.Where(x => x.ItemId == itemId));

            _context.Item_TaxCategory.RemoveRange(
                _context.Item_TaxCategory.Where(x => x.ItemId == itemId));

            _context.Item_GSTSlab.RemoveRange(
                _context.Item_GSTSlab.Where(x => x.ItemId == itemId));

            _context.Item_BreakDown.RemoveRange(
                _context.Item_BreakDown.Where(x => x.ItemId == itemId));

            await _context.SaveChangesAsync();
        }
        public async Task<bool> ExistsNameAsync(string ItemName, int idToExclude)
        {
            if (string.IsNullOrWhiteSpace(ItemName))
                return false;

            ItemName = ItemName.Trim().ToLower();
            return await _context.Item.AnyAsync(r => r.Name != null && r.Name.ToLower() == ItemName && r.Id != idToExclude && r.IsDeleted == null);
        }
        public async Task<bool> ExistsBarcodeAsync(string barcodeName, int idToExclude)
        {
            if (string.IsNullOrWhiteSpace(barcodeName))
                return false;

            barcodeName = barcodeName.Trim().ToLower();
            return await _context.Item.AnyAsync(r => r.BarCode != null && r.BarCode.ToLower() == barcodeName && r.Id != idToExclude && r.IsDeleted == null);
        }
        public async Task<bool> ExistsSapcodeAsync(string SapcodeName, int idToExclude)
        {
            if (string.IsNullOrWhiteSpace(SapcodeName))
                return false;

            SapcodeName = SapcodeName.Trim().ToLower();
            return await _context.Item.AnyAsync(r => r.SapCode != null && r.SapCode.ToLower() == SapcodeName && r.Id != idToExclude && r.IsDeleted == null);
        }
        public async Task<bool> ExistsSkucodeAsync(string SkucodeName, int idToExclude)
        {
            if (string.IsNullOrWhiteSpace(SkucodeName))
                return false;

            SkucodeName = SkucodeName.Trim().ToLower();
            return await _context.Item.AnyAsync(r => r.SkuCode != null && r.SkuCode.ToLower() == SkucodeName && r.Id != idToExclude && r.IsDeleted == null);
        }
        public async Task SaveDocumentAsync(Document document)
        {
            _context.Document.Add(document);
            await _context.SaveChangesAsync();
        }
        public async Task<Document> GetItemDocumentAsync(int itemId)
        {
            return await _context.Document.FirstOrDefaultAsync(x => x.Source == "Item" && x.SourceId == itemId);
        }
        public async Task UpdateDocumentAsync(Document document)
        {
            _context.Document.Update(document);
            await _context.SaveChangesAsync();
        }
        public async Task<int> DeleteAsync(int id)
        {
            var item = await _context.Item.FindAsync(id);
            if (item == null)
                return 0;

            item.IsDeleted = DateTime.Now;
            _context.Item.Update(item);
            return await _context.SaveChangesAsync() > 0 ? 1 : 0;
        }
        public async Task<int> DeleteDocumentAsync(int id)
        {
            var document = await _context.Document.FindAsync(id);
            if (document == null)
                return 0;
            document.IsDeleted = DateTime.Now;
            _context.Document.Update(document);
            return await _context.SaveChangesAsync() > 0 ? 1 : 0;
        }


        
        // Upload Item Excel Code
        public async Task<int?> GetCategoryIdByNameAsync(string name)
        {
            return await _context.Category
                .Where(x => x.Name.ToUpper() == name && x.IsDeleted == null && x.IsActive == true)
                .Select(x => (int?)x.Id)
                .FirstOrDefaultAsync();
        }
        public async Task<int?> GetMouIdByNameAsync(string name)
        {
            return await _context.MeasurementUnit
                .Where(x => x.Name.ToUpper() == name && x.IsDeleted == null && x.IsActive == true)
                .Select(x => (int?)x.Id)
                .FirstOrDefaultAsync();
        }

        public async Task<int?> GetBrandIdByNameAsync(string name)
        {
            return await _context.Brand
                .Where(x => x.Name.ToUpper() == name && x.IsDeleted == null && x.IsActive == true)
                .Select(x => (int?)x.Id)
                .FirstOrDefaultAsync();
        }

        public async Task<int?> GetColorIdByNameAsync(string name)
        {
            return await _context.Color
                .Where(x => x.Name.ToUpper() == name && x.IsDeleted == null && x.IsActive == true)
                .Select(x => (int?)x.Id)
                .FirstOrDefaultAsync();
        }

        public async Task<int?> GetSizeIdByNameAsync(string name)
        {
            return await _context.Size
                .Where(x => x.Name.ToUpper() == name && x.IsDeleted == null && x.IsActive == true)
                .Select(x => (int?)x.Id)
                .FirstOrDefaultAsync();
        }

        public async Task<int?> GetDepartmentIdByNameAsync(string name)
        {
            return await _context.Department
                .Where(x => x.Name.ToUpper() == name && x.IsDeleted == null && x.IsActive == true)
                .Select(x => (int?)x.Id)
                .FirstOrDefaultAsync();
        }

        public async Task<int?> GetBreakDownIdByNameAsync(string name)
        {
            return await _context.ComplaintType
                .Where(x => x.Name.ToUpper() == name && x.IsDeleted == null && x.IsActive == true)
                .Select(x => (int?)x.Id)
                .FirstOrDefaultAsync();
        }

        public async Task<bool> IsItemExistsAsync( string name,string barcode, int? categoryId,int? brandId,int? colorId,int? sizeId,int? departmentId,int? branchId, int companyId)
        {
            return await _context.Item.AnyAsync(x =>
                x.Name == name &&
                x.BarCode == barcode &&
                x.CategoryId == categoryId &&
                x.BrandId == brandId &&
                x.ColorId == colorId &&
                x.SizeId == sizeId &&
                x.DepartmentId == departmentId &&
                x.CompanyId == companyId &&
                x.BrandId == brandId &&
                x.IsDeleted == null
            );
        }

        public async Task AddAsync(Item item)
        {
            await _context.Item.AddAsync(item);
            await _context.SaveChangesAsync();
        }

    }
}