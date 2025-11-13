using WasmApp.Models;

namespace WasmApp.Services
{
    public interface IEmployeeService
    {
        Task<List<Employee>> GetEmployeesAsync(int tenantId);
    }
}
