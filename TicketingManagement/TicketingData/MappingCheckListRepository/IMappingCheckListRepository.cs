using TicketingData.EntityModel.MappingCheckList;

namespace TicketingData.MappingCheckListRepository
{
    public interface IMappingCheckListRepository
    {
        Task<(List<MappingCheckList>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters);
        Task<MappingCheckList> GetByIdAsync(int id);
        Task AddAsync(MappingCheckList mappingCheckList);
        Task UpdateAsync(MappingCheckList mappingCheckList);
        Task<int> DeleteAsync(int id);
        Task<bool> ExistsAsync(int checkListId, int machineId, int idToExclude);
    }
}
