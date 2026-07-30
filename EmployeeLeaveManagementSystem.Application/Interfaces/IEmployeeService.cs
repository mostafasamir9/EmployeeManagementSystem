using EmployeeLeaveManagementSystem.Application.Common;
using EmployeeLeaveManagementSystem.Application.DTOs;

namespace EmployeeLeaveManagementSystem.Application.Interfaces
{
    public interface IEmployeeService
    {
        Task<ServiceResult<IEnumerable<EmployeeDto>>> GetAllEmployeesAsync();
        Task<ServiceResult<EmployeeDto>> GetEmployeeByIdAsync(int id);
        Task<ServiceResult<EmployeeDto>> CreateEmployeeAsync(CreateEmployeeDto employeeDto);
        Task<ServiceResult<EmployeeDto>> UpdateEmployeeAsync(UpdateEmployeeDto employeeDto);
        Task<ServiceResult> DeleteEmployeeAsync(int id);
        Task<ServiceResult<IEnumerable<EmployeeDto>>> GetManagersAsync();
        Task<ServiceResult<bool>> IsEmployeeCodeUniqueAsync(string employeeCode, int? excludeId = null);
        Task<ServiceResult<bool>> IsEmailUniqueAsync(string email, int? excludeId = null);
        Task<ServiceResult<EmployeeDto>> GetEmployeeByUserIdAsync(int userId);
    }
}