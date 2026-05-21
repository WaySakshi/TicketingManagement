
using AutoMapper;
using TicketingData.EntityModel.Setting;
using TicketingData.SettingRepository;
using TicketingModel.Setting;

namespace TicketingBusiness.setting
{
    public class SettingService : ISettingService
    {
        private readonly ISettingRepository _repo;
        private readonly IMapper _mapper;

        public SettingService(ISettingRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }



        public async Task<bool> UpdateAsync(SettingViewModel model)
        {
            var entity = _mapper.Map<Setting>(model);

            return await _repo.UpdateAsync(entity) > 0;
        }

        public async Task<List<SettingViewModel>> GetAllAsync()
        {
            var settings = await _repo.GetAllAsync() ?? new List<Setting>();

            var result = _mapper.Map<List<SettingViewModel>>(settings)
                         ?? new List<SettingViewModel>();

            return result;



        }
    }
}
