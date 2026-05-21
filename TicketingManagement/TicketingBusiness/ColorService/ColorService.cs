using AutoMapper;
using TicketingData.ColorRepository;
using TicketingModel.Color;
using TicketingData.EntityModel;

namespace TicketingBusiness.ColorService
{
    public class ColorService : IColorService
    {
        private readonly IColorRepository _colorRepository;
        private readonly IMapper _mapper;
        public ColorService(IColorRepository colorRepository, IMapper mapper)
        {
            _colorRepository = colorRepository;
            _mapper = mapper;
        }
        public async Task<(List<ColorViewModel>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters)
        {
            var (data, totalCount) = await _colorRepository.GetAllAsync(filters);
            var result = _mapper.Map<List<ColorViewModel>>(data);
            return (result, totalCount);
        }
        public async Task<Color> GetByIdAsync(int id)
        {
            return await _colorRepository.GetByIdAsync(id);
        }
        public async Task<bool> ExistsAsync(string ColorName, int id)
        {
            return await _colorRepository.ExistsAsync(ColorName, id);
        }
        public async Task<string> GetColorNextCode()
        {
            return await _colorRepository.GetColorNextCode();
        }
        public async Task AddAsync(Color Color)
        {
            await _colorRepository.AddAsync(Color);
        }
        public async Task UpdateAsync(Color Color)
        {
            await _colorRepository.UpdateAsync(Color);
        }
        public async Task<int> DeleteAsync(int id)
        {
            return await _colorRepository.DeleteAsync(id);
        }
    }
}
