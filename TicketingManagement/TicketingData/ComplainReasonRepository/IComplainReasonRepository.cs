using TicketingData.EntityModel.ComplainReason;
using TicketingModel.ComplainReason;

namespace TicketingData.ComplainReasonRepository
{
    public interface IComplainReasonRepository
    {
        Task<(List<ComplainReasonViewModel>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters);
        Task<ComplainReason?> GetByIdAsync(int id);
        Task<ComplainReason?> GetByCodeAsync(string code);
        Task AddAsync(ComplainReason complainReason);
        Task UpdateAsync(ComplainReason complainReason);
        Task<int> DeleteAsync(int id);
        Task<bool> ExistsAsync(string code, int idToExclude);
        //Task<string?> GetLastCodeAsync();
        Task<string?> GetLastCodeByComplaintTypeAsync(int complaintTypeId);
        Task<(List<ComplainReason>, int TotalCount)> GetComplainReasonsDropdown(Dictionary<string, (string, string)> filters, int complaintypeid, int machineId);


        Task<int?> GetCompanyIdByNameAsync(string name);
        Task<int?> GetBranchIdByNameAsync(string name);
        Task<int?> GetDepartmentIdByNameAsync(string name);
        Task<int?> GetComplaintTypeIdByNameAsync(string name);
        Task AddRangeAsync(List<ComplainReason> entities);
        Task<bool> IsComplainReasonExistsAsync(int companyId, int branchId, int departmentId, int complaintTypeId, string description, decimal standardTimeHrs);
    }
}