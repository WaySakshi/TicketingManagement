using AutoMapper;
using TicketingData.ComplaintTypeRepository;
using TicketingData.EntityModel;
using TicketingModel.ComplainReason;
using TicketingModel.ComplaintType;
using TicketingModel.Item;


namespace TicketingBusiness.ComplaintTypeService
{
    public class ComplaintTypeService : IComplaintTypeService
    {
        private readonly IComplaintTypeRepository _ComplaintTypeRepository;
        private readonly IMapper _mapper;
        public ComplaintTypeService(IComplaintTypeRepository ComplaintTypeRepository, IMapper mapper)
        {
            _ComplaintTypeRepository = ComplaintTypeRepository;
            _mapper = mapper;
        }
        
        public async Task<(List<ComplaintTypeViewModel>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters)
        {
            var (data, totalCount) = await _ComplaintTypeRepository.GetAllAsync(filters);
            var result = _mapper.Map<List<ComplaintTypeViewModel>>(data);
            return (result, totalCount);
        }

        public async Task<(List<BreakDownDto>, int TotalCount)> GetAllFilterAsync(Dictionary<string, (string, string)> filters, int machineId)
        {
            var (data, totalCount) = await _ComplaintTypeRepository.GetAllFilterAsync(filters, machineId);
            var result = _mapper.Map<List<BreakDownDto>>(data);
            return (result, totalCount);
        }
        public async Task<ComplaintType> GetByIdAsync(int id)
        {
            return await _ComplaintTypeRepository.GetByIdAsync(id);
        }
        public async Task<ComplaintType> GetByNameAsync(string Name)
        {
            return await _ComplaintTypeRepository.GetByNameAsync(Name);
        }
        public async Task AddAsync(ComplaintType ComplaintType)
        {
            await _ComplaintTypeRepository.AddAsync(ComplaintType);
        }
        public async Task UpdateAsync(ComplaintType ComplaintType)
        {
            await _ComplaintTypeRepository.UpdateAsync(ComplaintType);
        }

        public async Task<int> DeleteAsync(int id)
        {
            return await _ComplaintTypeRepository.DeleteAsync(id);
        }

        public async Task<bool> ExistsAsync(string ComplaintTypeName, int id)
        {
            return await _ComplaintTypeRepository.ExistsAsync(ComplaintTypeName, id);
        }

        // Generate ComplainType Code
        public async Task<string> GenerateCodeAsync()
        {
            var lastCode = await _ComplaintTypeRepository.GetLastCodeAsync();

            if (string.IsNullOrEmpty(lastCode))
                return "B001";

            int number = int.Parse(lastCode.Substring(1)); // Remove 'B'
            number++;

            return $"B{number:D3}";
        }
        public async Task<List<BreakDownDto>> GetAllBreakdownAsync()
        {
            return await _ComplaintTypeRepository.GetAllBreakdownAsync();
        }
    }
}
