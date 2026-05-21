using AutoMapper;
using TicketingData.DesignationRepository;
using TicketingData.EntityModel;
using TicketingModel.Designation;


namespace TicketingBusiness.DesignationService
{
    public class DesignationService : IDesignationService
    {
        private readonly IDesignationRepository _DesignationRepository;
        private readonly IMapper _mapper;
        public DesignationService(IDesignationRepository DesignationRepository, IMapper mapper)
        {
            _DesignationRepository = DesignationRepository;
            _mapper = mapper;
        }
        
        public async Task<(List<DesignationViewModel>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters)
        {
            var (data, totalCount) = await _DesignationRepository.GetAllAsync(filters);

            var result = _mapper.Map<List<DesignationViewModel>>(data);

            return (result, totalCount);
        }
        public async Task<Designation> GetByIdAsync(int id)
        {
            return await _DesignationRepository.GetByIdAsync(id);
        }
        public async Task<Designation> GetByNameAsync(string Name)
        {
            return await _DesignationRepository.GetByNameAsync(Name);
        }
        public async Task AddAsync(Designation Designation)
        {
            await _DesignationRepository.AddAsync(Designation);
        }
        public async Task UpdateAsync(Designation Designation)
        {
            await _DesignationRepository.UpdateAsync(Designation);
        }

        public async Task<int> DeleteAsync(int id)
        {
            return await _DesignationRepository.DeleteAsync(id);
        }

        public async Task<bool> ExistsAsync(string DesignationName, int id)
        {
            return await _DesignationRepository.ExistsAsync(DesignationName, id);
        }
    }
}
