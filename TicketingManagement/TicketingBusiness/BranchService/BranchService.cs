using AutoMapper;
using TicketingData.BranchRepository;
using TicketingData.EntityModel;
using TicketingModel.Branch;
using TicketingModel.Customer;


namespace TicketingBusiness.BranchService
{
    public class BranchService : IBranchService
    {
        private readonly IBranchRepository _BranchRepository;
        private readonly IMapper _mapper;
        public BranchService(IBranchRepository BranchRepository, IMapper mapper)
        {
            _BranchRepository = BranchRepository;
            _mapper = mapper;
        }
        
        public async Task<(List<BranchViewModel>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters)
        {
            var (data, totalCount) = await _BranchRepository.GetAllAsync(filters);

            var result = _mapper.Map<List<BranchViewModel>>(data);

            return (result, totalCount);
        }
        public async Task<Branch> GetByIdAsync(int id)
        {
            return await _BranchRepository.GetByIdAsync(id);
        }
        public async Task<Branch> GetByNameAsync(string Name)
        {
            return await _BranchRepository.GetByNameAsync(Name);
        }
        public async Task AddAsync(Branch Branch)
        {
            await _BranchRepository.AddAsync(Branch);
        }
        public async Task UpdateAsync(Branch Branch)
        {
            await _BranchRepository.UpdateAsync(Branch);
        }

        public async Task<int> DeleteAsync(int id)
        {
            return await _BranchRepository.DeleteAsync(id);
        }

        public async Task<bool> ExistsAsync(string BranchName, int id)
        {
            return await _BranchRepository.ExistsAsync(BranchName, id);
        }

        public async Task<List<BranchDropdownDto>> GetAllBranchesAsync()
        {
            return await _BranchRepository.GetAllBranchesAsync();
        }
    }
}
