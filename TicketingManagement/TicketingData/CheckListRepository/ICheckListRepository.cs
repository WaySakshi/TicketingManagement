using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TicketingData.EntityModel.CheckList;

namespace TicketingData.CheckListRepository
{
    public interface ICheckListRepository
    {
        Task AddAsync(CheckList checklist);
        Task<int> DeleteAsync(int id);
        Task<bool> ExistsAsync(string name, int idToExclude);
        Task<(List<CheckList>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters);
        Task<CheckList?> GetByIdAsync(int id);
        Task<CheckList?> GetByNameAsync(string name);
        Task UpdateAsync(CheckList checklist);
    }
}
