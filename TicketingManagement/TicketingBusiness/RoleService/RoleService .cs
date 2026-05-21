using AutoMapper;
using TicketingData.EntityModel;
using TicketingData.RoleRepository;
using TicketingModel.RoleModel;


namespace TicketingBusiness.RoleService
{
    public class RoleService : IRoleService
    {
        private readonly IRoleRepository _roleRepository;
        private readonly IMapper _mapper;
        public RoleService(IRoleRepository roleRepository, IMapper mapper)
        {
            _roleRepository = roleRepository;
            _mapper = mapper;
        }
        
        public async Task<(List<RoleViewModel>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters)
        {
            var (data, totalCount) = await _roleRepository.GetAllAsync(filters);

            var result = _mapper.Map<List<RoleViewModel>>(data);

            return (result, totalCount);
        }
        public async Task<Role> GetByIdAsync(int id)
        {
            return await _roleRepository.GetByIdAsync(id);
        }
        public async Task<Role> GetByNameAsync(string Name)
        {
            return await _roleRepository.GetByNameAsync(Name);
        }
        public async Task AddAsync(Role role)
        {
            await _roleRepository.AddAsync(role);
        }
        public async Task UpdateAsync(Role role)
        {
            await _roleRepository.UpdateAsync(role);
        }
        //public async Task<bool> DeleteAsync(int id)
        //{
        //    return await _roleRepository.DeleteAsync(id) > 0;
        //}
        public async Task<int> DeleteAsync(int id)
        {
            return await _roleRepository.DeleteAsync(id);
        }

        //public async Task DeleteAsync(int id)
        //{
        //    return await _roleRepository.DeleteAsync(id);
        //}
        public async Task<bool> ExistsAsync(string roleName, int id)
        {
            return await _roleRepository.ExistsAsync(roleName, id);
        }
    }
}
