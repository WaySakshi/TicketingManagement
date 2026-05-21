using AutoMapper;
using TicketingData.EntityModel;
using TicketingData.QualityRepository;
using TicketingModel.Quality;

namespace TicketingBusiness.QualityService
{
    public class QualityService: IQualityService
    {
        private readonly IQualityRepository _qualityRepository;
        private readonly IMapper _mapper;
        public QualityService(IQualityRepository qualityRepository, IMapper mapper)
        {
            _qualityRepository = qualityRepository;
            _mapper = mapper;
        }
        public async Task<(List<QualityViewModel>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters)
        {
            var (data, totalCount) = await _qualityRepository.GetAllAsync(filters);
            var result = _mapper.Map<List<QualityViewModel>>(data);
            return (result, totalCount);
        }
        public async Task<Quality> GetByIdAsync(int id)
        {
            return await _qualityRepository.GetByIdAsync(id);
        }
        public async Task<bool> ExistsAsync(string QualityName, int id)
        {
            return await _qualityRepository.ExistsAsync(QualityName, id);
        }
        public async Task<string> GetQualityNextCode()
        {
            return await _qualityRepository.GetQualityNextCode();
        }
        public async Task AddAsync(Quality Quality)
        {
            await _qualityRepository.AddAsync(Quality);
        }
        public async Task UpdateAsync(Quality Quality)
        {
            await _qualityRepository.UpdateAsync(Quality);
        }
        public async Task<int> DeleteAsync(int id)
        {
            return await _qualityRepository.DeleteAsync(id);
        }
    }
}
