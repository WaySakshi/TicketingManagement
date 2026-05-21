using AutoMapper;
using TicketingData.EntityModel.Status;
using TicketingData.StatusRepository;
using TicketingModel.Status;

namespace TicketingBusiness.StatusService
{
    public class StatusService : IStatusService
    {
        private readonly IStatusRepository _statusRepository;
        private readonly IMapper _mapper;

        public StatusService(
            IStatusRepository statusRepository,
            IMapper mapper)
        {
            _statusRepository = statusRepository;
            _mapper = mapper;
        }

        public async Task<(List<StatusViewModel>, int TotalCount)> GetAllAsync(
            Dictionary<string, (string, string)> filters)
        {
            var (data, totalCount) = await _statusRepository.GetAllAsync(filters);

            var result = _mapper.Map<List<StatusViewModel>>(data);

            return (result, totalCount);
        }

        public async Task<Status?> GetByIdAsync(int id)
        {
            return await _statusRepository.GetByIdAsync(id);
        }

        public async Task<Status?> GetByNameAsync(string name)
        {
            return await _statusRepository.GetByNameAsync(name);
        }

        public async Task AddAsync(Status status)
        {
            await _statusRepository.AddAsync(status);
        }

        public async Task UpdateAsync(Status status)
        {
            await _statusRepository.UpdateAsync(status);
        }

        public async Task<int> DeleteAsync(int id)
        {
            return await _statusRepository.DeleteAsync(id);
        }

        public async Task<bool> ExistsAsync(string name, int id)
        {
            return await _statusRepository.ExistsAsync(name, id);
        }
    }
}
