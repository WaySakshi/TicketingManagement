using AutoMapper;
using TicketingData.EntityModel;
using TicketingData.SubCategoryRepository;
using TicketingModel.SubCategory;

namespace TicketingBusiness.SubCategoryService
{
    public class SubCategoryService : ISubCategoryService
    {
        private readonly ISubCategoryRepository _subCategoryRepository;
        private readonly IMapper _mapper;

        public SubCategoryService(ISubCategoryRepository subCategoryRepository, IMapper mapper)
        {
            _subCategoryRepository = subCategoryRepository;
            _mapper = mapper;
        }
        public async Task<(List<SubCategoryViewModel>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters)
        {
            var (data, totalCount) = await _subCategoryRepository.GetAllAsync(filters);
            var result = _mapper.Map<List<SubCategoryViewModel>>(data);
            return (result, totalCount);
        }
        public async Task<SubCategory> GetByIdAsync(int id)
        {
            return await _subCategoryRepository.GetByIdAsync(id);
        }
        public async Task<bool> ExistsAsync(string SubCategoryName,int CategoryId, int id)
        {
            return await _subCategoryRepository.ExistsAsync(SubCategoryName, CategoryId, id);
        }
        public async Task<string> GetSubCategoryNextCode()
        {
            return await _subCategoryRepository.GetSubCategoryNextCode();
        }
        public async Task AddAsync(SubCategory subcategory)
        {
            await _subCategoryRepository.AddAsync(subcategory);
        }
        public async Task UpdateAsync(SubCategory subcategory)
        {
            await _subCategoryRepository.UpdateAsync(subcategory);
        }
        public async Task<int> DeleteAsync(int id)
        {
            return await _subCategoryRepository.DeleteAsync(id);
        }
        public async Task<(List<SubCategoryViewModel>, int TotalCount)> GetSubCategorybyCategoryIdDropdown(Dictionary<string, (string, string)> filters,int categoryId)
        {
            var (data, totalCount) = await _subCategoryRepository.GetSubCategorybyCategoryIdDropdown(filters, categoryId);
            var result = _mapper.Map<List<SubCategoryViewModel>>(data);
            return (result, totalCount);
        }
    }
}
