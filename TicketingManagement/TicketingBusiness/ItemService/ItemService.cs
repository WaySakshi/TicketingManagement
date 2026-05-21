using AutoMapper;
using DocumentFormat.OpenXml.Bibliography;
using Microsoft.AspNetCore.Http;
using TicketingData.ComplainReasonRepository;
using TicketingData.EntityModel;
using TicketingData.EntityModel.Document;
using TicketingData.ItemRepository;
using TicketingModel.Item;

namespace TicketingBusiness.ItemService
{
    public class ItemService : IItemService
    {
        private readonly IItemRepository _itemRepository;
        private readonly IMapper _mapper;
        private readonly Microsoft.AspNetCore.Hosting.IHostingEnvironment _hostingEnvironment;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IComplainReasonRepository _complainReasonRepository;
        public ItemService(IItemRepository itemRepository, IMapper mapper,
            Microsoft.AspNetCore.Hosting.IHostingEnvironment hostingEnvironment, IHttpContextAccessor httpContextAccessor, IComplainReasonRepository complainReasonRepository)
        {
            _itemRepository = itemRepository;
            _mapper = mapper;
            _hostingEnvironment = hostingEnvironment;
            _httpContextAccessor = httpContextAccessor;
            _complainReasonRepository = complainReasonRepository;
        }
        public async Task<(List<ItemViewModel>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters, int? usertypeid, List<int>? departmentIds)
        {
            var (data, totalCount) = await _itemRepository.GetAllAsync(filters, usertypeid, departmentIds);
            var result = _mapper.Map<List<ItemViewModel>>(data);
            return (result, totalCount);
        }
        public async Task<(List<ItemViewModel>, int TotalCount)> GetAlldropdownAsync(Dictionary<string, (string, string)> filters)
        {
            var (data, totalCount) = await _itemRepository.GetAlldropdownAsync(filters);
            var result = _mapper.Map<List<ItemViewModel>>(data);
            return (result, totalCount);
        }
        public async Task<(List<BarCodePrintingTypeViewModel>, int TotalCount)> GetAllBarcodePrintingTypeAsync(Dictionary<string, (string, string)> filters)
        {
            var (data, totalCount) = await _itemRepository.GetAllBarcodePrintingTypeAsync(filters);
            var result = _mapper.Map<List<BarCodePrintingTypeViewModel>>(data);
            return (result, totalCount);
        }
        public async Task<(List<ItemTypeViewModel>, int TotalCount)> GetAllItemTypeAsync(Dictionary<string, (string, string)> filters)
        {
            var (data, totalCount) = await _itemRepository.GetAllItemTypeAsync(filters);
            var result = _mapper.Map<List<ItemTypeViewModel>>(data);
            return (result, totalCount);
        }
        public async Task<Item> GetByIdAsync(int id)
        {
            return await _itemRepository.GetByIdAsync(id);
        }
        public async Task<string> GetItemNextCode()
        {
            return await _itemRepository.GetItemNextCode();
        }
        public async Task AddOrEditAsync(ItemViewModel model, int userId)
        {
            Item entity;
            if (model.Id == 0)
            {
                entity = _mapper.Map<Item>(model);
                entity.Code = await _itemRepository.GetItemNextCode();
                entity.SapCode = entity.SapCode ?? entity.Code;
                entity.SkuCode = entity.SkuCode ?? entity.Code;
                entity.BarCode = entity.BarCode ?? entity.Code;
                entity.CreatedBy = userId;
                entity.CreatedOn = DateTime.Now;
                entity.IsActive = model.IsActive;
            }
            else
            {
                entity = await _itemRepository.GetByIdAsync(model.Id);
                _mapper.Map(model, entity);
                entity.UpdatedBy = userId;
                entity.UpdatedOn = DateTime.Now;

                // Clear old children
                await _itemRepository.DeleteChildrenAsync(entity.Id);
            }

            // ---------------- DOCUMENT SAVE ----------------
            //if (model.ItemImage != null && model.ItemImage.Length > 0)
            //{
            //    var directory = Path.Combine(_hostingEnvironment.WebRootPath, "stock/item");

            //    if (!Directory.Exists(directory))
            //        Directory.CreateDirectory(directory);

            //    var uniqueName = Guid.NewGuid();
            //    var extension = Path.GetExtension(model.ItemImage.FileName);
            //    var filePath = Path.Combine(directory, uniqueName + extension);

            //    using (var stream = new FileStream(filePath, FileMode.Create))
            //    {
            //        await model.ItemImage.CopyToAsync(stream);
            //    }

            //    string serverPath = $"{_httpContextAccessor.HttpContext.Request.Scheme}://{_httpContextAccessor.HttpContext.Request.Host}";

            //    Document document = new Document
            //    {
            //        Directory = directory,
            //        UniqueName = uniqueName,
            //        Name = model.ItemImage.FileName,
            //        ContentType = model.ItemImage.ContentType,
            //        Extention = extension,
            //        Size = (int)model.ItemImage.Length,
            //        CreatedBy = userId,
            //        SourceId = entity.Id,
            //        Source = "Item",
            //        ServerPath = serverPath,
            //        CreatedOn = DateTime.Now
            //    };
            //    await _itemRepository.SaveDocumentAsync(document);
            //}


            // ---------------- DOCUMENT SAVE / UPDATE ----------------
            if (model.ItemImage != null && model.ItemImage.Length > 0)
            {
                var directory = Path.Combine(_hostingEnvironment.WebRootPath, "stock/item");

                if (!Directory.Exists(directory))
                    Directory.CreateDirectory(directory);

                var extension = Path.GetExtension(model.ItemImage.FileName);
                var uniqueName = Guid.NewGuid();
                var filePath = Path.Combine(directory, uniqueName + extension);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await model.ItemImage.CopyToAsync(stream);
                }

                string serverPath =
                    $"{_httpContextAccessor.HttpContext.Request.Scheme}://{_httpContextAccessor.HttpContext.Request.Host}";

                // 🔹 CHECK EXISTING DOCUMENT
                var existingDoc = await _itemRepository.GetItemDocumentAsync(entity.Id);

                if (existingDoc != null)
                {
                    // OPTIONAL: delete old physical file
                    var oldFile = Path.Combine(
                        directory,
                        existingDoc.UniqueName + existingDoc.Extention);

                    if (File.Exists(oldFile))
                        File.Delete(oldFile);

                    // UPDATE DOCUMENT
                    existingDoc.UniqueName = uniqueName;
                    existingDoc.Name = model.ItemImage.FileName;
                    existingDoc.Extention = extension;
                    existingDoc.ContentType = model.ItemImage.ContentType;
                    existingDoc.Size = (int)model.ItemImage.Length;
                    existingDoc.UpdatedBy = userId;
                    existingDoc.UpdatedOn = DateTime.Now;

                    await _itemRepository.UpdateDocumentAsync(existingDoc);
                }
                else
                {
                    // INSERT DOCUMENT (NEW ITEM)
                    Document document = new Document
                    {
                        Directory = directory,
                        UniqueName = uniqueName,
                        Name = model.ItemImage.FileName,
                        ContentType = model.ItemImage.ContentType,
                        Extention = extension,
                        Size = (int)model.ItemImage.Length,
                        CreatedBy = userId,
                        SourceId = entity.Id,
                        Source = "Item",
                        ServerPath = serverPath,
                        CreatedOn = DateTime.Now
                    };

                    await _itemRepository.SaveDocumentAsync(document);
                }
            }

            // ------------------------------------------------

            // CHILDREN (manual mapping — CORRECT WAY)
            entity.ItemAdditionalFieldsList = model.ItemAdditionalFieldsList
                .Select(x => new ItemAdditionalFields
                {
                    AdditionalDetailId = x.AdditionalDetailId,
                    Value = x.Value
                }).ToList();

            entity.Item_TaxCategoryList = model.Item_TaxCategoryList
                .Select(x => new Item_TaxCategory
                {
                    TaxCategoryId = x.TaxCategoryId,
                    Percentage = x.Percentage
                }).ToList();

            entity.Item_GSTSlabList = model.Item_GSTSlabList
                .Select(x => new Item_GSTSlab
                {
                    AmountFrom = x.AmountFrom,
                    AmountTo = x.AmountTo,
                    GSTPer = x.GSTPer
                }).ToList();

            entity.Item_BreakDownList = model.Item_BreakDownList
                .Select(x => new Item_BreakDown
                {
                    BreakDownId = x.BreakDownId,
                    Description = x.Description
                }).ToList();

            await _itemRepository.SaveAsync(entity);
        }
        public async Task<bool> ExistsNameAsync(string ItemName, int id)
        {
            return await _itemRepository.ExistsNameAsync(ItemName, id);
        }
        public async Task<bool> ExistsBarcodeAsync(string barcodeName, int id)
        {
            return await _itemRepository.ExistsBarcodeAsync(barcodeName, id);
        }
        public async Task<bool> ExistsSapcodeAsync(string SapcodeName, int id)
        {
            return await _itemRepository.ExistsSapcodeAsync(SapcodeName, id);
        }
        public async Task<bool> ExistsSkucodeAsync(string SkucodeName, int id)
        {
            return await _itemRepository.ExistsSkucodeAsync(SkucodeName, id);
        }
        public async Task<Document> GetItemDocumentAsync(int id)
        {
            return await _itemRepository.GetItemDocumentAsync(id);
        }
        public async Task<int> DeleteAsync(int id)
        {
            return await _itemRepository.DeleteAsync(id);
        }
        public async Task<int> DeleteDocumentAsync(int id)
        {
            return await _itemRepository.DeleteDocumentAsync(id);
        }


        // Upload Item Excel
        public async Task UploadItemExcelAsync(List<ItemExcelVM> data, int userId)
        {
            if (data.Any(x => string.IsNullOrWhiteSpace(x.Name)))
                throw new Exception("Item Name is required");

            var groupedItems = data.GroupBy(x => new
            {
                Name = x.Name?.Trim().ToUpper(),
                Description = x.Description,
                SapCode = x.SapCode,
                SkuCode = x.SkuCode,
                BarCode = x.BarCode,

                Category = x.CategoryName?.Trim().ToUpper(),
                Brand = x.BrandName?.Trim().ToUpper(),
                Color = x.ColorName?.Trim().ToUpper(),
                Size = x.SizeName?.Trim().ToUpper(),
                Department = x.DepartmentName?.Trim().ToUpper(),
                Branch = x.BranchName?.Trim().ToUpper(),
                CompanyId = x.CompanyId,
                MOUName = x.MOUName,
            });



            foreach (var group in groupedItems)
            {
                // ---------- FK LOOKUPS (ONLY IF VALUE EXISTS) ----------

                int? categoryId = null;
                if (!string.IsNullOrWhiteSpace(group.Key.Category))
                {
                    categoryId = await _itemRepository.GetCategoryIdByNameAsync(group.Key.Category)
                        ?? throw new Exception($"Invalid Category: {group.Key.Category}");
                }

                int? mouId = null;
                if (!string.IsNullOrWhiteSpace(group.Key.MOUName))
                {
                    mouId = await _itemRepository.GetMouIdByNameAsync(group.Key.MOUName)
                        ?? throw new Exception($"Invalid MOUName: {group.Key.MOUName}");
                }

                int? brandId = null;
                if (!string.IsNullOrWhiteSpace(group.Key.Brand))
                {
                    brandId = await _itemRepository.GetBrandIdByNameAsync(group.Key.Brand)
                        ?? throw new Exception($"Invalid Brand: {group.Key.Brand}");
                }

                int? colorId = null;
                if (!string.IsNullOrWhiteSpace(group.Key.Color))
                {
                    colorId = await _itemRepository.GetColorIdByNameAsync(group.Key.Color)
                        ?? throw new Exception($"Invalid Color: {group.Key.Color}");
                }

                int? sizeId = null;
                if (!string.IsNullOrWhiteSpace(group.Key.Size))
                {
                    sizeId = await _itemRepository.GetSizeIdByNameAsync(group.Key.Size)
                        ?? throw new Exception($"Invalid Size: {group.Key.Size}");
                }

                int? departmentId = null;
                if (!string.IsNullOrWhiteSpace(group.Key.Department))
                {
                    departmentId = await _itemRepository.GetDepartmentIdByNameAsync(group.Key.Department)
                        ?? throw new Exception($"Invalid Department: {group.Key.Department}");
                }

                int branchId = 0;
                if (!string.IsNullOrWhiteSpace(group.Key.Branch))
                {
                    branchId = await _complainReasonRepository.GetBranchIdByNameAsync(group.Key.Branch)
                        ?? throw new Exception($"Invalid Branch: {group.Key.Branch}");
                }


                // ---------- ITEM CODE ----------
                string itemCode = await _itemRepository.GetItemNextCode();

                var item = new Item
                {
                    Code = itemCode,
                    SapCode = group.Key.SapCode ?? itemCode,
                    SkuCode = group.Key.SkuCode ?? itemCode,
                    BarCode = group.Key.BarCode ?? itemCode,
                    Name = group.Key.Name,
                    Description = group.Key.Description,

                    CategoryId = categoryId,
                    BrandId = brandId,
                    ColorId = colorId,
                    SizeId = sizeId,
                    DepartmentId = departmentId,
                    BranchId = branchId,
                    CompanyId = group.Key.CompanyId,


                    MouId = mouId,
                    IsUnique = null,
                    IsActive = true,
                    CreatedBy = userId,
                    CreatedOn = DateTime.Now,
                    Item_BreakDownList = new List<Item_BreakDown>()
                };

                // ---------- DUPLICATE CHECK (NULL SAFE) ----------
                bool exists = await _itemRepository.IsItemExistsAsync(
                    group.Key.Name,
                    group.Key.BarCode,
                    categoryId,
                    brandId,
                    colorId,
                    sizeId,
                    departmentId,
                    branchId,
                    group.Key.CompanyId
                );

                if (exists)
                    throw new Exception($"Item already exists: {group.Key.Name}");


                // ---------- CHILD (BREAKDOWN) ----------
                foreach (var row in group)
                {
                    if (string.IsNullOrWhiteSpace(row.BreakDownName))
                        continue;

                    int breakDownId = await _itemRepository.GetBreakDownIdByNameAsync(row.BreakDownName.Trim())
                        ?? throw new Exception($"Invalid Breakdown: {row.BreakDownName}");

                    if (item.Item_BreakDownList.Any(x => x.BreakDownId == breakDownId))
                        continue;

                    item.Item_BreakDownList.Add(new Item_BreakDown
                    {     
                        BreakDownId = breakDownId,
                        Description = string.IsNullOrWhiteSpace(row.BreakDownDescription)
                                    ? string.Empty
                                    : row.BreakDownDescription
                    });
                }

                await _itemRepository.AddAsync(item);
            }
        }

    }
}
