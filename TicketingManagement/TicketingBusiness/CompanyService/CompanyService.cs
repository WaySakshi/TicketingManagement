using AutoMapper;
using TicketingData.CompanyRepository;
using TicketingData.EntityModel.Company;
using TicketingModel.Company;

namespace TicketingBusiness.CompanyService
{
    public class CompanyService : ICompanyService
    {
        private readonly ICompanyRepository _companyRepository;
        private readonly IMapper _mapper;

        public CompanyService(ICompanyRepository companyRepository, IMapper mapper)
        {
            _companyRepository = companyRepository;
            _mapper = mapper;
        }

        public async Task<(List<CompanyViewModel>, int TotalCount)> GetAllAsync(
            Dictionary<string, (string, string)> filters)
        {
            var (data, totalCount) = await _companyRepository.GetAllAsync(filters);

            var result = _mapper.Map<List<CompanyViewModel>>(data);

            return (result, totalCount);
        }

        public async Task<Company> GetByIdAsync(int id)
        {
            return await _companyRepository.GetByIdAsync(id);
        }

        public async Task<Company> GetAsync()
        {
            return await _companyRepository.GetAsync();
        }

        public async Task<Company> GetByNameAsync(string name)
        {
            return await _companyRepository.GetByNameAsync(name);
        }

        public async Task AddAsync(Company company)
        {
            await _companyRepository.AddAsync(company);
        }

        public async Task UpdateAsync(Company company)
        {
            await _companyRepository.UpdateAsync(company);
        }

        public async Task<int> DeleteAsync(int id)
        {
            return await _companyRepository.DeleteAsync(id);
        }

        public async Task<bool> ExistsAsync(string companyName, int id)
        {
            return await _companyRepository.ExistsAsync(companyName, id);
        }
    }
}
