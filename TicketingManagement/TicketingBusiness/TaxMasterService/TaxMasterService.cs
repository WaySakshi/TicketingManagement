using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TicketingData.EntityModel;
using TicketingData.TaxMasterRepository;
using TicketingModel.TaxMaster;

namespace TicketingBusiness.TaxMasterService
{
    public class TaxMasterService : ITaxMasterService
    {
        private readonly ITaxMasterRepository _TaxMasterRepository;
        private readonly IMapper _mapper;
        public TaxMasterService(ITaxMasterRepository TaxMasterRepository, IMapper mapper)
        {
            _TaxMasterRepository = TaxMasterRepository;
            _mapper = mapper;
        }
        public async Task<(List<TaxMasterViewModel>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters)
        {
            var (data, totalCount) = await _TaxMasterRepository.GetAllAsync(filters);
            var result = _mapper.Map<List<TaxMasterViewModel>>(data);
            return (result, totalCount);
        }
        public async Task<TaxMaster> GetByIdAsync(int id)
        {
            return await _TaxMasterRepository.GetByIdAsync(id);
        }
        public async Task<bool> ExistsAsync(string TaxMasterName, decimal percentage, int id)
        {
            return await _TaxMasterRepository.ExistsAsync(TaxMasterName, percentage, id);
        }
        public async Task<string> GetTaxMasterNextCode()
        {
            return await _TaxMasterRepository.GetTaxMasterNextCode();
        }
        public async Task AddAsync(TaxMaster TaxMaster)
        {
            await _TaxMasterRepository.AddAsync(TaxMaster);
        }
        public async Task UpdateAsync(TaxMaster TaxMaster)
        {
            await _TaxMasterRepository.UpdateAsync(TaxMaster);
        }
        public async Task<int> DeleteAsync(int id)
        {
            return await _TaxMasterRepository.DeleteAsync(id);
        }
    }
}
