using TicketingData.EntityModel.Setting;

namespace TicketingData.SettingRepository
{
    public interface ISettingRepository 
    {
      public Task<List<Setting>> GetAllAsync();

        //Task<IEnumerable<SubCategory>> GetAllAsync();
    
        Task<int> UpdateAsync(Setting entity);
   

    }
}
