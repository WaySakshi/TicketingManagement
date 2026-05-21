using AutoMapper;
using TicketingData.AdminRepository;
using TicketingData.EntityModel.Admin;
using TicketingModel.Admin;

namespace TicketingBusiness.AdminService
{
    public class AdminService : IAdminService
    {
        private readonly IAdminRepository _adminRepository;
        private readonly IMapper _mapper;

        public AdminService(TicketingData.AdminRepository.IAdminRepository adminRepository, IMapper mapper)
        {
            _adminRepository = adminRepository;
            _mapper = mapper;
        }

        public async Task<(List<AdminViewModel>, int TotalCount)> GetAllAsync(
            Dictionary<string, (string, string)> filters)
        {
            var (data, totalCount) = await _adminRepository.GetAllAsync(filters);

            var result = _mapper.Map<List<AdminViewModel>>(data);

            return (result, totalCount);
        }

        public async Task<Admin> GetByIdAsync(int id)
        {
            return await _adminRepository.GetByIdAsync(id);
        }

        public async Task<Admin> GetByEmailAsync(string email)
        {
            return await _adminRepository.GetByEmailAsync(email);
        }

        public async Task AddAsync(Admin admin)
        {
            await _adminRepository.AddAsync(admin);
        }

        public async Task UpdateAsync(Admin admin)
        {
            await _adminRepository.UpdateAsync(admin);
        }

        public async Task<int> DeleteAsync(int id)
        {
            return await _adminRepository.DeleteAsync(id);
        }

        public async Task<bool> ExistsAsync(string email, int id)
        {
            return await _adminRepository.ExistsAsync(email, id);
        }
    }
}
