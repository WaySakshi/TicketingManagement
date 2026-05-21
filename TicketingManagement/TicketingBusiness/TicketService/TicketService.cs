using AutoMapper;
using DocumentFormat.OpenXml.Bibliography;
using TicketingData.EntityModel;
using TicketingData.EntityModel.Document;
using TicketingData.TicketRepository;
using TicketingModel.Item;
using TicketingModel.TicketDetails;
using TicketingModel.UserModel;

namespace TicketingBusiness.TicketService
{
    public class TicketService : ITicketService
    {
        private readonly ITicketRepository _ticketRepository;
        private readonly IMapper _mapper;

        public TicketService(ITicketRepository ticketRepository, IMapper mapper)
        {
            _ticketRepository = ticketRepository;
            _mapper = mapper;
        }

        public async Task<(List<TicketDetailsViewModel>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters,string CurrentUserType,int CurrentUserId)
        {
            var (data, totalCount) = await _ticketRepository.GetAllAsync(filters,CurrentUserType,CurrentUserId);

            var result = _mapper.Map<List<TicketDetailsViewModel>>(data);

            return (result, totalCount);
        }

        public async Task<TicketDetails?> GetByIdAsync(int id)
        {
            return await _ticketRepository.GetByIdAsync(id);
        }

        public async Task<TicketDetailsViewModel?> GetByTicketNoAsync(string ticketNo)
        {
            var data = await _ticketRepository.GetByTicketNoAsync(ticketNo);
            var result = _mapper.Map<TicketDetailsViewModel>(data);
            return result;
        }

        public async Task AddAsync(TicketDetails ticket)
        {
            await _ticketRepository.AddAsync(ticket);
        }

        public async Task UpdateAsync(TicketDetails ticket)
        {
            await _ticketRepository.UpdateAsync(ticket);
        }

        public async Task<int> DeleteAsync(int id)
        {
            return await _ticketRepository.DeleteAsync(id);
        }
        //public async Task<string> GenerateTicketNoAsync()
        //{
        //    int nextSequence = await _ticketRepository.GetNextTicketSequenceAsync();

        //    return $"T{nextSequence.ToString().PadLeft(4, '0')}";
        //}
        public async Task<string> GenerateTicketNoAsync()
        {
            return await _ticketRepository.GetNextTicketNoAsync();
        }

        // SAVE TICKET DOCUMENT
        public async Task SaveDocumentAsync(Document document)
        {
            await _ticketRepository.SaveDocumentAsync(document);
        }

        // Get Service Engineer By CustomerID
        public List<UserViewModel> GetServiceEngineersByCustomer(int customerId)
        {
            return _ticketRepository.GetServiceEngineersByCustomer(customerId);
        }

        public List<TicketDocumentViewModel> GetTicketDocuments(int ticketId, string source)
        {
            return _ticketRepository.GetTicketDocuments(ticketId,source);
        }

        public Task<int?> AutoAssignIdByMachineId(int? machineId ,int userId, int complaintTypeId)
        {
            return _ticketRepository.AutoAssignIdByMachineId(machineId , userId,complaintTypeId);
        }

        public async Task AddTicketStatusLogAsync(TicketStatusLog log)
        {
            await _ticketRepository.AddStatusLogAsync(log);
        }
        public Task<TicketDashboardStatsDto> GetDashboardStatsAsync(string userType, int userId)
        {
            return _ticketRepository.GetDashboardStatsAsync(userType, userId);
        }

        public async Task<List<TicketStatusChartDto>> GetTicketStatusAsync(string fromDate, string toDate)
        {
            DateTime from = DateTime.Parse(fromDate);
            DateTime to = DateTime.Parse(toDate);

            return await _ticketRepository.GetTicketStatusAsync(from, to);
        }


        public async Task<int> InsertTicketLogAsync(Cpl_TicketLog ticketLog)
        {
            return await _ticketRepository.InsertTicketLogAsync(ticketLog);
        }

        public List<TicketLog> GetTicketLogAsync(int ticketId, bool? isPrivate)
        {
            return _ticketRepository.GetTicketLogAsync(ticketId, isPrivate);
        }

        public string? GetComplaintImageIdAsync(int logId)
        {
            return _ticketRepository.GetComplaintImageIdAsync(logId);
        }

        public async Task<Item> GetItemByIdAsync(int id)
        {
            return await _ticketRepository.GetItemByIdAsync(id);
        }

        public async Task<List<PendingTicketByTypeDto>> GetPendingTicketsByTypeAsync()
            => await _ticketRepository.GetPendingTicketsByTypeAsync();

        public async Task<List<PendingDepartmentByTypeDto>> GetPendingDepartmentsByTypeAsync(string complainType)
            => await _ticketRepository.GetPendingDepartmentsByTypeAsync(complainType);

        public async Task<List<Top5BreakdownDto>> GetTop5BreakdownsAsync(DateTime fromDate, DateTime toDate)
            => await _ticketRepository.GetTop5BreakdownsAsync(fromDate, toDate);

        public async Task<List<MachineDowntimeDto>> GetMachineWiseDowntimeAsync(DateTime fromDate, DateTime toDate)
            => await _ticketRepository.GetMachineWiseDowntimeAsync(fromDate, toDate);

        public async Task<List<EquipmentAvailabilityDto>> GetEquipmentAvailabilityAsync(DateTime fromDate, DateTime toDate)
            => await _ticketRepository.GetEquipmentAvailabilityAsync(fromDate, toDate);

        public async Task<List<EngineerDto>> GetAllEngineers(int? leadEngineerId)
        {
            return await _ticketRepository.GetAllEngineers(leadEngineerId);
        }
        public async Task<List<EngineerDto>> GetAllMechanicalEngineers(int? leadEngineerId)
        {
            return await _ticketRepository.GetAllMechanicalEngineers(leadEngineerId);
        }


        public (bool isValid, string errorMessage) ValidateMandatoryChecklist(List<ChecklistItemSaveDto> items)
        {
            var pendingMandatory = items
                .Where(x => x.IsMandatory == true && !x.IsDone)
                .ToList();

            if (!pendingMandatory.Any())
                return (true, string.Empty);

            var names = string.Join(", ",
                pendingMandatory.Select((x, i) => $"Item {i + 1}"));

            return (false,
                $"Ticket cannot be closed! " +
                $"These mandatory checklist items are still pending: {names}");
        }

        public async Task SaveChecklistItemsAsync(
            int ticketId, List<ChecklistItemSaveDto> items)
            => await _ticketRepository.SaveChecklistItemsAsync(ticketId, items);

        public async Task SaveElectricalEngineersAsync(
            int ticketId, List<SupportiveElectricalEngineerSaveDto> items)
            => await _ticketRepository.SaveElectricalEngineersAsync(ticketId, items);

        public async Task SaveMechanicalEngineersAsync(
            int ticketId, List<SupportiveElectricalEngineerSaveDto> items)
            => await _ticketRepository.SaveMechanicalEngineersAsync(ticketId, items);

        public async Task<List<int>> GetExistingSupportiveEngineerIds(int ticketId)
        {
            return await _ticketRepository.GetExistingSupportiveEngineerIds(ticketId);
        }

    }
}
