using TicketingData.EntityModel.Holiday;

namespace TicketingData.HolidayRepository
{
    public interface IHolidayRepository
    {      
        Task<List<HolidayMaster>> GetAllQueryable();
        Task<HolidayMaster> GetByIdAsync(int id);
        Task<HolidayMaster> CreateAsync(HolidayMaster entity);
        Task<HolidayMaster> UpdateAsync(HolidayMaster entity);
        Task<bool> DeleteAsync(int id);
        Task<List<HolidayDepartment>> GetDepartmentsByHolidayIdAsync(int holidayId);
        // Task SaveDepartmentsAsync(int holidayId, List<int> departmentIds);
        Task SaveDepartmentsAsync(int holidayId, List<int> departmentIds);
    }
}
