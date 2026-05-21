using TicketingData.EntityModel.Tenant;

namespace TicketingData.TenantRepository
{
    public interface ITenantRepository
    {
        Task<TenantModel> GetTenantByIdentifierAsync(string identifier);
    }
}
