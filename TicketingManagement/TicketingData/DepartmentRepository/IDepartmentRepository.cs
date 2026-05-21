using TicketingData.EntityModel;

namespace TicketingData.DepartmentRepository
{
    public interface IDepartmentRepository
    {
        Task<(List<Department>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters);
        //Task<List<Department>> GetDepartmentAllAsync();
        Task<Department> GetByIdAsync(int id);
        Task<Department> GetByNameAsync(string Name);
        Task AddAsync(Department Department);
        Task UpdateAsync(Department Department);
        Task<int> DeleteAsync(int id);
        Task<bool> ExistsAsync(string DepartmentName, int id);
    }
}
