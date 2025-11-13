using WasmApp.Models;

namespace WasmApp.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly List<Employee> _employees;

        public EmployeeService()
        {
            // Hardcoded employee data for both tenants
            _employees = new List<Employee>
            {
                // Tenant 1 employees
                new Employee { Id = 1, FirstName = "John", LastName = "Doe", Email = "john.doe@tenant1.com", Salary = 75000, TenantId = 1 },
                new Employee { Id = 2, FirstName = "Jane", LastName = "Smith", Email = "jane.smith@tenant1.com", Salary = 82000, TenantId = 1 },
                new Employee { Id = 3, FirstName = "Bob", LastName = "Johnson", Email = "bob.johnson@tenant1.com", Salary = 68000, TenantId = 1 },
                
                // Tenant 2 employees
                new Employee { Id = 4, FirstName = "Alice", LastName = "Williams", Email = "alice.williams@tenant2.com", Salary = 91000, TenantId = 2 },
                new Employee { Id = 5, FirstName = "Charlie", LastName = "Brown", Email = "charlie.brown@tenant2.com", Salary = 73000, TenantId = 2 },
                new Employee { Id = 6, FirstName = "Diana", LastName = "Davis", Email = "diana.davis@tenant2.com", Salary = 88000, TenantId = 2 }
            };
        }

        public Task<List<Employee>> GetEmployeesAsync(int tenantId)
        {
            var tenantEmployees = _employees.Where(e => e.TenantId == tenantId).ToList();
            return Task.FromResult(tenantEmployees);
        }
    }
}
