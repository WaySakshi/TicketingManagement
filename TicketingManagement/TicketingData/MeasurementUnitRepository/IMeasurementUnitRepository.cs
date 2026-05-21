using TicketingData.EntityModel;

namespace TicketingData.MeasurementUnitRepository
{
    public interface IMeasurementUnitRepository
    {
        Task<(List<MeasurementUnit>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters);
        Task<MeasurementUnit> GetByIdAsync(int id);
        Task<bool> ExistsAsync(string measurementUnitName, int id);
        Task<string> GetMeasurementUnitNextCode();
        Task AddAsync(MeasurementUnit measurementUnit);
        Task UpdateAsync(MeasurementUnit measurementUnit);
        Task<int> DeleteAsync(int id);
    }
}