namespace WasmApp.Models
{
    public class Tenant
    {
        public int TenantId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Path { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}
