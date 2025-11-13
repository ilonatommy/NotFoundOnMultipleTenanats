using WasmApp.Models;

namespace WasmApp.Services
{
    public class TenantProvider : ITenantProvider
    {
        private Tenant? _currentTenant;
        private readonly List<Tenant> _tenants;

        public event EventHandler? TenantChanged;

        public TenantProvider()
        {
            // Hardcoded tenant data - no database
            _tenants = new List<Tenant>
            {
                new Tenant
                {
                    TenantId = 1,
                    Name = "Tenant1",
                    Path = "",
                    Description = "Default tenant accessible at root path"
                },
                new Tenant
                {
                    TenantId = 2,
                    Name = "Tenant2",
                    Path = "site2",
                    Description = "Second tenant accessible at /site2"
                }
            };

            // Default to Tenant1
            _currentTenant = _tenants[0];
        }

        public Tenant? CurrentTenant => _currentTenant;

        public void SetTenant(string path)
        {
            var previousTenant = _currentTenant;
            var tenant = GetTenantByPath(path);
            if (tenant != null)
            {
                _currentTenant = tenant;
                
                // Notify if tenant changed
                if (previousTenant?.TenantId != _currentTenant?.TenantId)
                {
                    TenantChanged?.Invoke(this, EventArgs.Empty);
                }
            }
        }

        public Tenant? GetTenantByPath(string path)
        {
            // Normalize path - remove leading/trailing slashes
            var normalizedPath = path.Trim('/').ToLowerInvariant();
            
            // Match tenant by path
            return _tenants.FirstOrDefault(t => 
                t.Path.Trim('/').ToLowerInvariant() == normalizedPath);
        }

        public List<Tenant> GetAllTenants()
        {
            return _tenants;
        }
    }
}
