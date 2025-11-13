using WasmApp.Models;

namespace WasmApp.Services
{
    public class TenantNotFoundPathProvider
    {
        private readonly List<Tenant> _tenants;

        public TenantNotFoundPathProvider()
        {
            // Hardcoded tenant data - matches TenantProvider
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
        }

        public string GetNotFoundPath(string requestPath)
        {
            // Normalize path - remove leading/trailing slashes
            var normalizedPath = requestPath.Trim('/').ToLowerInvariant();
            
            // Check if path starts with a tenant path (order by length to match longest first)
            foreach (var tenant in _tenants.OrderByDescending(t => t.Path.Length))
            {
                if (!string.IsNullOrEmpty(tenant.Path) && 
                    normalizedPath.StartsWith(tenant.Path.ToLowerInvariant()))
                {
                    // Return tenant-specific not-found path
                    return $"/{tenant.Path}/not-found";
                }
            }
            
            // Default to root tenant's not-found page
            return "/not-found";
        }

        public string? GetTenantAlias(string requestPath)
        {
            // Normalize path - remove leading/trailing slashes
            var normalizedPath = requestPath.Trim('/').ToLowerInvariant();
            
            // Check if path starts with a tenant path (order by length to match longest first)
            foreach (var tenant in _tenants.OrderByDescending(t => t.Path.Length))
            {
                if (!string.IsNullOrEmpty(tenant.Path) && 
                    normalizedPath.StartsWith(tenant.Path.ToLowerInvariant()))
                {
                    return tenant.Path;
                }
            }
            
            // Default to root tenant (empty path)
            return "";
        }
    }
}
