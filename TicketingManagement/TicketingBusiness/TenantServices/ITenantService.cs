using TicketingData.EntityModel.Tenant;


namespace TicketingBusiness.TenantServices
{
    public interface ITenantService
    {
        Task<TenantModel> GetTenantByIdentifierAsync(string identifier);
    }
}
