using AutoMapper;
using TicketingData.EntityModel;
using TicketingData.MeasurementUnitRepository;
using TicketingModel.MeasurementUnit;

namespace TicketingBusiness.MeasurementUnitService
{
    public class MeasurementUnitService : IMeasurementUnitService
    {
        private readonly IMeasurementUnitRepository _MeasurementUnitRepository;
        private readonly IMapper _mapper;
        public MeasurementUnitService(IMeasurementUnitRepository MeasurementUnitRepository, IMapper mapper)
        {
            _MeasurementUnitRepository = MeasurementUnitRepository;
            _mapper = mapper;
        }
        public async Task<(List<MeasurementUnitViewModel>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters)
        {
            var (data, totalCount) = await _MeasurementUnitRepository.GetAllAsync(filters);
            var result = _mapper.Map<List<MeasurementUnitViewModel>>(data);
            return (result, totalCount);
        }
        public async Task<MeasurementUnit> GetByIdAsync(int id)
        {
            return await _MeasurementUnitRepository.GetByIdAsync(id);
        }
        public async Task<bool> ExistsAsync(string MeasurementUnitName, int id)
        {
            return await _MeasurementUnitRepository.ExistsAsync(MeasurementUnitName, id);
        }
        public async Task<string> GetMeasurementUnitNextCode()
        {
            return await _MeasurementUnitRepository.GetMeasurementUnitNextCode();
        }
        public async Task AddAsync(MeasurementUnit MeasurementUnit)
        {
            await _MeasurementUnitRepository.AddAsync(MeasurementUnit);
        }
        public async Task UpdateAsync(MeasurementUnit MeasurementUnit)
        {
            await _MeasurementUnitRepository.UpdateAsync(MeasurementUnit);
        }
        public async Task<int> DeleteAsync(int id)
        {
            return await _MeasurementUnitRepository.DeleteAsync(id);
        }
    }
}
