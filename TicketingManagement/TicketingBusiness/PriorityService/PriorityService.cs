using AutoMapper;
using TicketingData.PriorityRepository;
using TicketingData.EntityModel;
using TicketingModel.Priority;


namespace TicketingBusiness.PriorityService
{
    public class PriorityService : IPriorityService
    {
        private readonly IPriorityRepository _PriorityRepository;
        private readonly IMapper _mapper;
        public PriorityService(IPriorityRepository PriorityRepository, IMapper mapper)
        {
            _PriorityRepository = PriorityRepository;
            _mapper = mapper;
        }
        
        public async Task<(List<PriorityViewModel>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters)
        {
            var (data, totalCount) = await _PriorityRepository.GetAllAsync(filters);

            var result = _mapper.Map<List<PriorityViewModel>>(data);

            return (result, totalCount);
        }
        public async Task<Priority> GetByIdAsync(int id)
        {
            return await _PriorityRepository.GetByIdAsync(id);
        }
        public async Task<Priority> GetByNameAsync(string Name)
        {
            return await _PriorityRepository.GetByNameAsync(Name);
        }
        public async Task AddAsync(Priority Priority)
        {
            await _PriorityRepository.AddAsync(Priority);
        }
        public async Task UpdateAsync(Priority Priority)
        {
            await _PriorityRepository.UpdateAsync(Priority);
        }

        public async Task<int> DeleteAsync(int id)
        {
            return await _PriorityRepository.DeleteAsync(id);
        }

        public async Task<bool> ExistsAsync(string PriorityName, int id)
        {
            return await _PriorityRepository.ExistsAsync(PriorityName, id);
        }
    }
}
