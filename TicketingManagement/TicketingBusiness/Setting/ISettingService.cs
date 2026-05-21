using TicketingModel.Setting;

namespace TicketingBusiness.setting
{
    public interface ISettingService
    {
        public Task<List<SettingViewModel>> GetAllAsync();
        Task<bool> UpdateAsync(SettingViewModel model);

    }
}
