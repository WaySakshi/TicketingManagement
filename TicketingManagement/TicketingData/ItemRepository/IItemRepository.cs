using TicketingData.EntityModel;
using TicketingData.EntityModel.Document;

namespace TicketingData.ItemRepository
{
    public interface IItemRepository
    {
        Task<(List<Item>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters, int? usertypeid, List<int>? departmentIds);
        Task<(List<Item>, int TotalCount)> GetAlldropdownAsync(Dictionary<string, (string, string)> filters);
        Task<(List<BarCodePrintingType>, int TotalCount)> GetAllBarcodePrintingTypeAsync(Dictionary<string, (string, string)> filters);
        Task<(List<ItemType>, int TotalCount)> GetAllItemTypeAsync(Dictionary<string, (string, string)> filters);
        //Task<Item> GetByIdAsync(int id);
        Task<string> GetItemNextCode();
        Task SaveAsync(Item model);
        Task<Item> GetByIdAsync(int id);
        Task DeleteChildrenAsync(int itemId);
        Task<bool> ExistsNameAsync(string ItemName, int id);
        Task<bool> ExistsBarcodeAsync(string barcodeName, int id);
        Task<bool> ExistsSapcodeAsync(string SapcodeName, int id);
        Task<bool> ExistsSkucodeAsync(string SkucodeName, int id);
        Task SaveDocumentAsync(Document document);
        Task<Document> GetItemDocumentAsync(int itemId);
        Task UpdateDocumentAsync(Document document);
        Task<int> DeleteAsync(int id);
        Task<int> DeleteDocumentAsync(int id);


        // Upload Excel Data Code 
        Task<int?> GetCategoryIdByNameAsync(string name);
        Task<int?> GetMouIdByNameAsync(string name);
        Task<int?> GetBrandIdByNameAsync(string name);
        Task<int?> GetColorIdByNameAsync(string name);
        Task<int?> GetSizeIdByNameAsync(string name);
        Task<int?> GetDepartmentIdByNameAsync(string name);
        Task<int?> GetBreakDownIdByNameAsync(string name);
        Task<bool> IsItemExistsAsync(string name,string barcode, int? categoryId, int? brandId,int? colorId,int? sizeId, int? departmentId, int? branchId, int companyId);
        Task AddAsync(Item item);

    }
}
