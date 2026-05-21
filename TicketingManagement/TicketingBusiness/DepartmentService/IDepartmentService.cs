using TicketingData.EntityModel;
using TicketingModel.Department;

namespace TicketingBusiness.DepartmentService
{
    public interface IDepartmentService
    {
        Task<(List<DepartmentViewModel>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters);
        //Task<List<Department>> GetDepartmentAllAsync();
        Task<Department> GetByIdAsync(int id);
        Task<Department> GetByNameAsync(string Name);
        Task AddAsync(Department Department);
        Task UpdateAsync(Department Department);
        //Task<bool> DeleteAsync(int id);
        Task<int> DeleteAsync(int id);
        Task<bool> ExistsAsync(string DepartmentName, int id);
    }
}
