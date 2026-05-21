using TicketingData.EntityModel.Tenant;
using TicketingData.TenantRepository;

namespace TicketingBusiness.TenantServices
{
    public class TenantService : ITenantService
    {
        private readonly ITenantRepository _tenantRepository;
        public TenantService(ITenantRepository tenantRepository)
        {
            _tenantRepository = tenantRepository;
        }
        public async Task<TenantModel> GetTenantByIdentifierAsync(string identifier)
        {
            if (string.IsNullOrEmpty(identifier))
                return null;

            // Call repository to get tenant details
            var tenant = await _tenantRepository.GetTenantByIdentifierAsync(identifier);
            return tenant;
        }
    }
}
