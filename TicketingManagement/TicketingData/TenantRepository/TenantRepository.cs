using Microsoft.Extensions.Configuration;
using TicketingData.EntityModel.Tenant;


namespace TicketingData.TenantRepository
{
    public class TenantRepository : ITenantRepository
    {
        private readonly IConfiguration _configuration;
        public TenantRepository(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public Task<TenantModel> GetTenantByIdentifierAsync(string identifier)
        {
            if (string.IsNullOrEmpty(identifier))
                return Task.FromResult<TenantModel>(null);

            // Get database name from appsettings.json under "DatabaseName"
            var databaseName = _configuration.GetSection("DatabaseName").GetValue<string>(identifier);
            if (string.IsNullOrEmpty(databaseName))
                return Task.FromResult<TenantModel>(null);

            // Replace placeholder in connection string
            var connectionStringTemplate = _configuration.GetConnectionString("DefaultConnections");
            if (string.IsNullOrEmpty(connectionStringTemplate))
                return Task.FromResult<TenantModel>(null);

            var connectionString = connectionStringTemplate.Replace("{{DatabaseName}}", databaseName);

            // Create Tenant Model
            var tenant = new TenantModel
            {
                Identifier = identifier,
                Name = identifier.ToUpper(),
                LogoUrl = $"/images/{identifier}-logo.png",
                ConnectionString = connectionString
            };

            return Task.FromResult(tenant);
        }
    }
}
