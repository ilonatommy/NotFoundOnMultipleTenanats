using Microsoft.AspNetCore.Mvc;
using WasmApp.Models;
using WasmApp.Services;

namespace WasmApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;
        private readonly ITenantProvider _tenantProvider;

        public EmployeeController(IEmployeeService employeeService, ITenantProvider tenantProvider)
        {
            _employeeService = employeeService;
            _tenantProvider = tenantProvider;
        }

        [HttpGet]
        public async Task<ActionResult<List<Employee>>> GetEmployees()
        {
            var currentTenant = _tenantProvider.CurrentTenant;
            if (currentTenant == null)
            {
                return BadRequest("No tenant context available");
            }

            var employees = await _employeeService.GetEmployeesAsync(currentTenant.TenantId);
            return Ok(employees);
        }

        [HttpGet("tenant/{tenantId}")]
        public async Task<ActionResult<List<Employee>>> GetEmployeesByTenant(int tenantId)
        {
            var employees = await _employeeService.GetEmployeesAsync(tenantId);
            return Ok(employees);
        }
    }
}
