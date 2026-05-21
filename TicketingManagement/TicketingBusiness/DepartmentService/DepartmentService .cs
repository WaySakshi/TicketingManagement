using AutoMapper;
using TicketingData.DepartmentRepository;
using TicketingData.EntityModel;
using TicketingModel.Department;


namespace TicketingBusiness.DepartmentService
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IDepartmentRepository _DepartmentRepository;
        private readonly IMapper _mapper;
        public DepartmentService(IDepartmentRepository DepartmentRepository, IMapper mapper)
        {
            _DepartmentRepository = DepartmentRepository;
            _mapper = mapper;
        }
        
        public async Task<(List<DepartmentViewModel>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters)
        {
            var (data, totalCount) = await _DepartmentRepository.GetAllAsync(filters);

            var result = _mapper.Map<List<DepartmentViewModel>>(data);

            return (result, totalCount);
        }
        public async Task<Department> GetByIdAsync(int id)
        {
            return await _DepartmentRepository.GetByIdAsync(id);
        }
        public async Task<Department> GetByNameAsync(string Name)
        {
            return await _DepartmentRepository.GetByNameAsync(Name);
        }
        public async Task AddAsync(Department Department)
        {
            await _DepartmentRepository.AddAsync(Department);
        }
        public async Task UpdateAsync(Department Department)
        {
            await _DepartmentRepository.UpdateAsync(Department);
        }

        public async Task<int> DeleteAsync(int id)
        {
            return await _DepartmentRepository.DeleteAsync(id);
        }

        public async Task<bool> ExistsAsync(string DepartmentName, int id)
        {
            return await _DepartmentRepository.ExistsAsync(DepartmentName, id);
        }
    }
}
