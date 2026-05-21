using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TicketingModel.CheckList;

namespace TicketingBusiness.CheckListService
{
    public interface ICheckListService
    {
        Task<(List<CheckListViewModel>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters);
        Task<CheckListViewModel?> GetByIdAsync(int id);
        Task<CheckListViewModel?> GetByNameAsync(string name);
        Task AddAsync(CheckListViewModel model);
        Task UpdateAsync(CheckListViewModel model);
        Task<int> DeleteAsync(int id);
        Task<bool> ExistsAsync(string name, int id);
    }
}
