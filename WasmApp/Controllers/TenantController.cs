using Microsoft.AspNetCore.Mvc;
using WasmApp.Models;
using WasmApp.Services;

namespace WasmApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TenantController : ControllerBase
    {
        private readonly ITenantProvider _tenantProvider;

        public TenantController(ITenantProvider tenantProvider)
        {
            _tenantProvider = tenantProvider;
        }

        [HttpGet("current")]
        public ActionResult<Tenant> GetCurrentTenant()
        {
            var tenant = _tenantProvider.CurrentTenant;
            if (tenant == null)
            {
                return NotFound("No tenant context available");
            }

            return Ok(tenant);
        }

        [HttpGet("all")]
        public ActionResult<List<Tenant>> GetAllTenants()
        {
            var tenants = _tenantProvider.GetAllTenants();
            return Ok(tenants);
        }

        [HttpPost("set/{path}")]
        public ActionResult SetTenant(string path)
        {
            _tenantProvider.SetTenant(path);
            return Ok();
        }
    }
}
