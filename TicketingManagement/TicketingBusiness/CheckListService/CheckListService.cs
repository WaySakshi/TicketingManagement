using AutoMapper;
using TicketingData.CheckListRepository;
using TicketingData.EntityModel.CheckList;
using TicketingModel.CheckList;

namespace TicketingBusiness.CheckListService
{
    public class CheckListService : ICheckListService
    {
        private readonly ICheckListRepository _checkListRepository;
        private readonly IMapper _mapper;

        public CheckListService(
            ICheckListRepository checkListRepository,
            IMapper mapper)
        {
            _checkListRepository = checkListRepository;
            _mapper = mapper;
        }

        public async Task<(List<CheckListViewModel>, int TotalCount)> GetAllAsync(
            Dictionary<string, (string, string)> filters)
        {
            var (data, totalCount) = await _checkListRepository.GetAllAsync(filters);

            var result = _mapper.Map<List<CheckListViewModel>>(data);

            return (result, totalCount);
        }

        public async Task<CheckListViewModel?> GetByIdAsync(int id)
        {
            var data = await _checkListRepository.GetByIdAsync(id);
            return _mapper.Map<CheckListViewModel?>(data);
        }

        public async Task<CheckListViewModel?> GetByNameAsync(string name)
        {
            var data = await _checkListRepository.GetByNameAsync(name);
            return _mapper.Map<CheckListViewModel?>(data);
        }

        //public async Task AddAsync(CheckListViewModel model)
        //{
        //    var entity = _mapper.Map<CheckList>(model);

        //    entity.CreatedOn = DateTime.Now;

        //    await _checkListRepository.AddAsync(entity);
        //}

        //public async Task UpdateAsync(CheckListViewModel model)
        //{
        //    var entity = _mapper.Map<CheckList>(model);

        //    entity.UpdatedOn = DateTime.Now;

        //    await _checkListRepository.UpdateAsync(entity);
        //}

        public async Task AddAsync(CheckListViewModel model)
        {
            var entity = _mapper.Map<CheckList>(model);
            entity.CreatedOn = DateTime.Now;

            // Children set karo
            if (model.Children != null && model.Children.Any())
            {
                entity.CheckListChildren = model.Children.Select(c => new CheckListItem
                {
                    Name = c.Name,
                    IsMandatory = c.IsMandatory,
                    CreatedOn = DateTime.Now
                }).ToList();
            }

            await _checkListRepository.AddAsync(entity);
        }

        public async Task UpdateAsync(CheckListViewModel model)
        {
            var entity = _mapper.Map<CheckList>(model);
            entity.UpdatedOn = DateTime.Now;

            // Children bhi pass karo repository ko
            if (model.Children != null)
            {
                entity.CheckListChildren = model.Children.Select(c => new CheckListItem
                {
                    Name = c.Name,
                    IsMandatory = c.IsMandatory,
                    CheckListId = model.Id,
                    CreatedOn = DateTime.Now
                }).ToList();
            }

            await _checkListRepository.UpdateAsync(entity);
        }

        public async Task<int> DeleteAsync(int id)
        {
            return await _checkListRepository.DeleteAsync(id);
        }

        public async Task<bool> ExistsAsync(string name, int id)
        {
            return await _checkListRepository.ExistsAsync(name, id);
        }
    }
}
