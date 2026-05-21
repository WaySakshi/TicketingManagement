using TicketingData.EntityModel.Holiday;
using TicketingModel.Holiday;

namespace TicketingBusiness.HolidayService
{
    public interface IHolidayService
    {
        Task<HolidaySchedulerViewModel> CreateAsync(HolidaySchedulerViewModel model, int userId, string? ip);
        Task<bool> DeleteAsync(int id);
        Task<IList<HolidaySchedulerViewModel>> GetAllForScheduler();
        Task<HolidayMaster> GetByIdAsync(int id);
        Task<List<int>> GetDepartmentsByHolidayIdAsync(int holidayId);
        Task<HolidaySchedulerViewModel> UpdateAsync(HolidaySchedulerViewModel model, int userId, string ip);
    }
}
