using Microsoft.EntityFrameworkCore;
using TicketingData.Context;
using TicketingData.EntityModel.Setting;
using TicketingData.SettingRepository;

namespace TicketingData.SubCategoryRepository
{
    public class SettingRepository : ISettingRepository
    {
        private readonly ApplicationDbContext _context;

        public SettingRepository(ApplicationDbContext context)  
        {
            _context = context;
        }



        public async Task<int> UpdateAsync(Setting entity)
        {
           
            _context.Setting.Update(entity);    
            return await _context.SaveChangesAsync();
        }
        public async Task<List<Setting>> GetAllAsync()
        {
            return await _context.Setting
                .Select(s => new Setting
                {
                    Id = s.Id,
                    SKUCode = s.SKUCode,
                    BrandName = s.BrandName,
                    Size = s.Size,
                    Quality = s.Quality,
                    SAPCode = s.SAPCode,    
                    MaterialDetail = s.MaterialDetail,
                    MOU=s.MOU,
                })
                .ToListAsync();
        }
    }


}


