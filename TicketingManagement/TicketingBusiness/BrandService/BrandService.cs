using AutoMapper;
using TicketingData.BrandRepository;
using TicketingData.EntityModel;
using TicketingModel.Brand;

namespace TicketingBusiness.BrandService
{
    public class BrandService : IBrandService
    {
        private readonly IBrandRepository _brandRepository;
        private readonly IMapper _mapper;
        public BrandService(IBrandRepository brandRepository, IMapper mapper)
        {
            _brandRepository = brandRepository;
            _mapper = mapper;
        }
        public async Task<(List<BrandViewModel>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters)
        {
            var (data, totalCount) = await _brandRepository.GetAllAsync(filters);
            var result = _mapper.Map<List<BrandViewModel>>(data);
            return (result, totalCount);
        }
        public async Task<Brand> GetByIdAsync(int id)
        {
            return await _brandRepository.GetByIdAsync(id);
        }
        public async Task<bool> ExistsAsync(string brandName, int id)
        {
            return await _brandRepository.ExistsAsync(brandName, id);
        }
        public async Task<string> GetBrandNextCode()
        {
            return await _brandRepository.GetBrandNextCode();
        }
        public async Task AddAsync(Brand brand)
        {
            await _brandRepository.AddAsync(brand);
        }
        public async Task UpdateAsync(Brand brand)
        {
            await _brandRepository.UpdateAsync(brand);
        }
        public async Task<int> DeleteAsync(int id)
        {
            return await _brandRepository.DeleteAsync(id);
        }
    }
}