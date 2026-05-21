using TicketingData.EntityModel;
using TicketingModel.TaxMaster;

namespace TicketingBusiness.TaxMasterService
{
    public interface ITaxMasterService
    {
        Task<(List<TaxMasterViewModel>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters);
        Task<TaxMaster> GetByIdAsync(int id);
        Task<bool> ExistsAsync(string taxMasterName,decimal percentage, int id);
        Task<string> GetTaxMasterNextCode();
        Task AddAsync(TaxMaster taxMaster);
        Task UpdateAsync(TaxMaster taxMaster);
        Task<int> DeleteAsync(int id);
    }
}
