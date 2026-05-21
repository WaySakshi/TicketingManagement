using TicketingData.EntityModel;
using TicketingData.EntityModel.Document;

using TicketingModel.TicketDetails;
using TicketingModel.UserModel;

namespace TicketingData.TicketRepository
{
    public interface ITicketRepository
    {
        //Task<(List<TicketDetails>, int TotalCount)> GetAllAsync(
        //    Dictionary<string, (string, string)> filters);

        Task<(List<TicketListViewDto> Data, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters, string userType, int currentUserId);

        Task<TicketDetails?> GetByIdAsync(int id);

        //Task<TicketDetails?> GetByTicketNoAsync(string ticketNo);
        Task<TicketListViewDto?> GetByTicketNoAsync(string ticketNo);

        Task AddAsync(TicketDetails ticket);

        Task UpdateAsync(TicketDetails ticket);

        Task<int> DeleteAsync(int id);

        //Task<int> GetNextTicketSequenceAsync();
        Task<string> GetNextTicketNoAsync();

        Task SaveDocumentAsync(Document document);
        List<UserViewModel> GetServiceEngineersByCustomer(int customerId);

        List<TicketDocumentViewModel> GetTicketDocuments(int ticketId, string source);
        Task<int?> AutoAssignIdByMachineId(int? machineId ,int userId, int complaintTypeId);

        Task AddStatusLogAsync(TicketStatusLog log);

        Task<TicketDashboardStatsDto> GetDashboardStatsAsync(string userType, int userId);
        Task<List<TicketStatusChartDto>> GetTicketStatusAsync(DateTime fromDate, DateTime toDate);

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
        Task SaveChecklistItemsAsync(int ticketId, List<ChecklistItemSaveDto> items);
        Task SaveElectricalEngineersAsync(int ticketId, List<SupportiveElectricalEngineerSaveDto> items);
        Task SaveMechanicalEngineersAsync(int ticketId, List<SupportiveElectricalEngineerSaveDto> items);
        Task<List<int>> GetExistingSupportiveEngineerIds(int ticketId);
    }
}
