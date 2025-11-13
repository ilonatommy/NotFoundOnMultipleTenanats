using WasmApp.Models;
using Microsoft.AspNetCore.Components;

namespace WasmApp.Services
{
    public class TenantProvider : ITenantProvider, IDisposable
    {
        private Tenant? _currentTenant;
        private readonly List<Tenant> _tenants;
        private readonly NavigationManager _navigationManager;

        public event EventHandler? TenantChanged;

        public TenantProvider(NavigationManager navigationManager)
        {
            _navigationManager = navigationManager;
            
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

            // Detect tenant from initial URL
            DetectTenantFromUrl();
            
            // Subscribe to navigation changes
            _navigationManager.LocationChanged += OnLocationChanged;
        }

        private void OnLocationChanged(object? sender, Microsoft.AspNetCore.Components.Routing.LocationChangedEventArgs e)
        {
            DetectTenantFromUrl();
        }

        private void DetectTenantFromUrl()
        {
            var uri = new Uri(_navigationManager.Uri);
            var path = uri.AbsolutePath.TrimStart('/');
            
            var previousTenant = _currentTenant;
            
            // Check if path starts with a tenant path (order by length to match longest first)
            foreach (var tenant in _tenants.OrderByDescending(t => t.Path.Length))
            {
                if (!string.IsNullOrEmpty(tenant.Path) && path.StartsWith(tenant.Path, StringComparison.OrdinalIgnoreCase))
                {
                    _currentTenant = tenant;
                    
                    // Notify if tenant changed
                    if (previousTenant?.TenantId != _currentTenant?.TenantId)
                    {
                        TenantChanged?.Invoke(this, EventArgs.Empty);
                    }
                    return;
                }
            }
            
            // Default to root tenant (empty path)
            _currentTenant = _tenants.FirstOrDefault(t => string.IsNullOrEmpty(t.Path));
            
            // Notify if tenant changed
            if (previousTenant?.TenantId != _currentTenant?.TenantId)
            {
                TenantChanged?.Invoke(this, EventArgs.Empty);
            }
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

        public void Dispose()
        {
            _navigationManager.LocationChanged -= OnLocationChanged;
        }
    }
}
