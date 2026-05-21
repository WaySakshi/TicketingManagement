using TicketingData.EntityModel;
using TicketingData.EntityModel.Document;
using TicketingModel.Category;
using TicketingModel.Item;

namespace TicketingBusiness.ItemService
{
    public interface IItemService
    {
        Task<(List<ItemViewModel>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters, int? usertypeid, List<int>? departmentIds);
        Task<(List<ItemViewModel>, int TotalCount)> GetAlldropdownAsync(Dictionary<string, (string, string)> filters);
        Task<(List<BarCodePrintingTypeViewModel>, int TotalCount)> GetAllBarcodePrintingTypeAsync(Dictionary<string, (string, string)> filters);
        Task<(List<ItemTypeViewModel>, int TotalCount)> GetAllItemTypeAsync(Dictionary<string, (string, string)> filters);
        Task<Item> GetByIdAsync(int id);
        Task<string> GetItemNextCode();
        Task AddOrEditAsync(ItemViewModel model, int userId);
        Task<bool> ExistsNameAsync(string ItemName, int id);
        Task<bool> ExistsBarcodeAsync(string BarcodeName, int id);
        Task<bool> ExistsSapcodeAsync(string SapcodeName, int id);
        Task<bool> ExistsSkucodeAsync(string SkucodeName, int id);
        Task<Document> GetItemDocumentAsync(int id);
        Task<int> DeleteAsync(int id);
        Task<int> DeleteDocumentAsync(int id);

        // Item Excel Upload
        Task UploadItemExcelAsync(List<ItemExcelVM> data, int userId);
    }
}
