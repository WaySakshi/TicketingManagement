using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TicketingData.EntityModel.MappingCheckList;
using TicketingModel.MappingCheckList;

namespace TicketingBusiness.MappingCheckListService
{
    public interface IMappingCheckListService
    {
        Task<(List<MappingCheckListViewModel>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters);
        Task<MappingCheckList> GetByIdAsync(int id);
        Task AddAsync(MappingCheckList mappingCheckList);
        Task UpdateAsync(MappingCheckList mappingCheckList);
        Task<int> DeleteAsync(int id);
        Task<bool> ExistsAsync(int checkListId, int machineId, int idToExclude);
    }
}
