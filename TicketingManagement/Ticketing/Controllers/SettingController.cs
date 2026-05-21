using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using TicketingBusiness.setting;
namespace TicketingModel.Setting;

    public class SettingController : Controller
    { 
        private readonly IMapper _mapper;
        private readonly ISettingService _settingService;
        public SettingController( IMapper mapper, ISettingService settingService)
        {
            _mapper = mapper;
            _settingService = settingService;
        }
        public async Task<IActionResult> Edit()
        {
            var settings = await _settingService.GetAllAsync();
            var setting = settings.FirstOrDefault(); 
            return View(setting);
        }
        [HttpPost]
        public async Task<IActionResult>Update(SettingViewModel model)
        {
            if (!ModelState.IsValid)
                return Json(new { success = false });

            
                await _settingService.UpdateAsync(model);

            return Json(new { success = true });
        }




    }

