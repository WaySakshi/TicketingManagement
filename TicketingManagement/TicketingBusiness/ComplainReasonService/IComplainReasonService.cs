using TicketingData.EntityModel.ComplainReason;
using TicketingModel.ComplainReason;

namespace TicketingBusiness.ComplainReasonService
{
    public interface IComplainReasonService
    {
        Task<(List<ComplainReasonViewModel>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters);
        Task<ComplainReason?> GetByIdAsync(int id);
        Task<ComplainReason?> GetByCodeAsync(string code);
        Task AddAsync(ComplainReason complainReason);
        Task UpdateAsync(ComplainReason complainReason);
        Task<int> DeleteAsync(int id);
        Task<bool> ExistsAsync(string code, int id);
        //Task<string> GenerateCodeAsync();
        Task<string> GenerateComplainReasonCodeAsync(int complaintTypeId);
        Task<(List<ComplainReasonViewModel>, int TotalCount)> GetComplainReasonsDropdown(Dictionary<string, (string, string)> filters, int complaintypeid, int machineId);
        Task UploadExcelAsync(List<ComplainReasonExcelVM> data, int userId, string companyName);
    }
}