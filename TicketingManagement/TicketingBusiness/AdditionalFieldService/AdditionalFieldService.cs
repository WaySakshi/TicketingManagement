using AutoMapper;
using TicketingData.AdditionalFieldRepository;
using TicketingData.EntityModel;
using TicketingModel.AdditionalField;

namespace TicketingBusiness.AdditionalFieldService
{
    public class AdditionalFieldService : IAdditionalFieldService
    {
        private readonly IAdditionalFieldRepository _AdditionalFieldRepository;
        private readonly IMapper _mapper;
        public AdditionalFieldService(IAdditionalFieldRepository AdditionalFieldRepository, IMapper mapper)
        {
            _AdditionalFieldRepository = AdditionalFieldRepository;
            _mapper = mapper;
        }
        public async Task<(List<AdditionalFieldViewModel>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters)
        {
            var (data, totalCount) = await _AdditionalFieldRepository.GetAllAsync(filters);
            var result = _mapper.Map<List<AdditionalFieldViewModel>>(data);
            return (result, totalCount);
        }
        public async Task<AdditionalField> GetByIdAsync(int id)
        {
            return await _AdditionalFieldRepository.GetByIdAsync(id);
        }
        public async Task<bool> ExistsAsync(string additionalFieldName, int id)
        {
            return await _AdditionalFieldRepository.ExistsAsync(additionalFieldName, id);
        }
        public async Task<string> GetAdditionalFieldNextCode()
        {
            return await _AdditionalFieldRepository.GetAdditionalFieldNextCode();
        }
        public async Task AddAsync(AdditionalField additionalField)
        {
            await _AdditionalFieldRepository.AddAsync(additionalField);
        }
        public async Task UpdateAsync(AdditionalField additionalField)
        {
            await _AdditionalFieldRepository.UpdateAsync(additionalField);
        }
        public async Task<int> DeleteAsync(int id)
        {
            return await _AdditionalFieldRepository.DeleteAsync(id);
        }
        public async Task<List<AdditionalField>> ListAdditionalfieldsAsync()
        {
            return await _AdditionalFieldRepository.ListAllAsync();
        }
    }
}
