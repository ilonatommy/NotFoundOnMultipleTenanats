using WasmApp.Models;

namespace WasmApp.Services
{
    public interface ITenantProvider
    {
        Tenant? CurrentTenant { get; }
        void SetTenant(string path);
        Tenant? GetTenantByPath(string path);
        List<Tenant> GetAllTenants();
        
        // Event for tenant change notifications
        event EventHandler? TenantChanged;
    }
}
