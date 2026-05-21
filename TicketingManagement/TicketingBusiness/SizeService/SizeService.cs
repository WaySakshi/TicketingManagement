using AutoMapper;
using TicketingData.EntityModel;
using TicketingData.SizeRepository;
using TicketingModel.Size;

namespace TicketingBusiness.SizeService
{
    public class SizeService : ISizeService
    {
        private readonly ISizeRepository _SizeRepository;
        private readonly IMapper _mapper;
        public SizeService(ISizeRepository SizeRepository, IMapper mapper)
        {
            _SizeRepository = SizeRepository;
            _mapper = mapper;
        }
        public async Task<(List<SizeViewModel>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters)
        {
            var (data, totalCount) = await _SizeRepository.GetAllAsync(filters);
            var result = _mapper.Map<List<SizeViewModel>>(data);
            return (result, totalCount);
        }
        public async Task<Size> GetByIdAsync(int id)
        {
            return await _SizeRepository.GetByIdAsync(id);
        }
        public async Task<bool> ExistsAsync(string sizeName, int id)
        {
            return await _SizeRepository.ExistsAsync(sizeName, id);
        }
        public async Task<string> GetSizeNextCode()
        {
            return await _SizeRepository.GetSizeNextCode();
        }
        public async Task AddAsync(Size size)
        {
            await _SizeRepository.AddAsync(size);
        }
        public async Task UpdateAsync(Size size)
        {
            await _SizeRepository.UpdateAsync(size);
        }
        public async Task<int> DeleteAsync(int id)
        {
            return await _SizeRepository.DeleteAsync(id);
        }
    }
}
