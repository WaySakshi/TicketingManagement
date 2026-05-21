using TicketingData.EntityModel;

namespace TicketingData.SizeRepository
{
    public interface ISizeRepository
    {
        Task<(List<Size>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters);
        Task<Size> GetByIdAsync(int id);
        Task<bool> ExistsAsync(string sizeName, int id);
        Task<string> GetSizeNextCode();
        Task AddAsync(Size size);
        Task UpdateAsync(Size size);
        Task<int> DeleteAsync(int id);
    }
}
