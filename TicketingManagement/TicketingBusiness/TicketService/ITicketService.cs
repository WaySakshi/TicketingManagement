using TicketingData.EntityModel;
using TicketingData.EntityModel.Document;
using TicketingModel.TicketDetails;
using TicketingModel.UserModel;

namespace TicketingBusiness.TicketService
{
    public interface ITicketService
    {
        Task<(List<TicketDetailsViewModel>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters, string CurrentUserType, int CurrentUserId);
        Task<TicketDetails?> GetByIdAsync(int id);
        Task<TicketDetailsViewModel?> GetByTicketNoAsync(string ticketNo);
        Task AddAsync(TicketDetails ticket);
        Task UpdateAsync(TicketDetails ticket);
        Task<int> DeleteAsync(int id);
        Task<string> GenerateTicketNoAsync();
        Task SaveDocumentAsync(Document document);
        List<UserViewModel> GetServiceEngineersByCustomer(int customerId);
        List<TicketDocumentViewModel> GetTicketDocuments(int ticketId, string source);
        Task<int?> AutoAssignIdByMachineId(int? machineId, int userId, int complaintTypeId);
        Task AddTicketStatusLogAsync(TicketStatusLog log);
        Task<TicketDashboardStatsDto> GetDashboardStatsAsync(string userType, int userId);
        Task<List<TicketStatusChartDto>> GetTicketStatusAsync(string fromDate, string toDate);

        Task<int> InsertTicketLogAsync(Cpl_TicketLog ticketLog);
        List<TicketLog> GetTicketLogAsync(int ticketId, bool? isPrivate);
        string? GetComplaintImageIdAsync(int logId);
        Task<Item> GetItemByIdAsync(int id);
        Task<List<Top5BreakdownDto>> GetTop5BreakdownsAsync(DateTime fromDate, DateTime toDate);
        Task<List<MachineDowntimeDto>> GetMachineWiseDowntimeAsync(DateTime fromDate, DateTime toDate);
        Task<List<EquipmentAvailabilityDto>> GetEquipmentAvailabilityAsync(DateTime fromDate, DateTime toDate);
        Task<List<PendingTicketByTypeDto>> GetPendingTicketsByTypeAsync();
        Task<List<PendingDepartmentByTypeDto>> GetPendingDepartmentsByTypeAsync(string complainType);
        Task<List<EngineerDto>> GetAllEngineers(int? leadEngineerId);
        Task<List<EngineerDto>> GetAllMechanicalEngineers(int? leadEngineerId);
        (bool isValid, string errorMessage) ValidateMandatoryChecklist(List<ChecklistItemSaveDto> items);
        Task SaveChecklistItemsAsync(int ticketId, List<ChecklistItemSaveDto> items);
        Task SaveElectricalEngineersAsync(int ticketId, List<SupportiveElectricalEngineerSaveDto> items);
        Task SaveMechanicalEngineersAsync(int ticketId, List<SupportiveElectricalEngineerSaveDto> items);
        Task<List<int>> GetExistingSupportiveEngineerIds(int ticketId);
    }
}
