using TicketingData.EntityModel;

namespace TicketingData.ColorRepository
{
    public interface IColorRepository
    {
        Task<(List<Color>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters);
        Task<Color> GetByIdAsync(int id);
        Task<bool> ExistsAsync(string colorName, int id);
        Task<string> GetColorNextCode();
        Task AddAsync(Color color);
        Task UpdateAsync(Color color);
        Task<int> DeleteAsync(int id);
    }
}
