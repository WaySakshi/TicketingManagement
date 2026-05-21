using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TicketingData.EntityModel.MappingCheckList;
using TicketingData.MappingCheckListRepository;
using TicketingModel.MappingCheckList;

namespace TicketingBusiness.MappingCheckListService
{
    public class MappingCheckListService : IMappingCheckListService
    {
        private readonly IMappingCheckListRepository _mappingCheckListRepository;
        private readonly IMapper _mapper;

        public MappingCheckListService(IMappingCheckListRepository mappingCheckListRepository, IMapper mapper)
        {
            _mappingCheckListRepository = mappingCheckListRepository;
            _mapper = mapper;
        }

        public async Task<(List<MappingCheckListViewModel>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters)
        {
            var (data, totalCount) = await _mappingCheckListRepository.GetAllAsync(filters);
            var result = _mapper.Map<List<MappingCheckListViewModel>>(data);
            return (result, totalCount);
        }

        public async Task<MappingCheckList> GetByIdAsync(int id)
        {
            return await _mappingCheckListRepository.GetByIdAsync(id);
        }

        public async Task AddAsync(MappingCheckList mappingCheckList)
        {
            await _mappingCheckListRepository.AddAsync(mappingCheckList);
        }

        public async Task UpdateAsync(MappingCheckList mappingCheckList)
        {
            await _mappingCheckListRepository.UpdateAsync(mappingCheckList);
        }

        public async Task<int> DeleteAsync(int id)
        {
            return await _mappingCheckListRepository.DeleteAsync(id);
        }

        public async Task<bool> ExistsAsync(int checkListId, int machineId, int idToExclude)
        {
            return await _mappingCheckListRepository.ExistsAsync(checkListId, machineId, idToExclude);
        }
    }
}
