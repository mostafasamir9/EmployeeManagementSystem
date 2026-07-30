using EmployeeLeaveManagementSystem.Application.Common;
using EmployeeLeaveManagementSystem.Application.DTOs;

namespace EmployeeLeaveManagementSystem.Application.Interfaces
{
    public interface IDashboardService
    {
        Task<ServiceResult<DashboardDto>> GetDashboardDataAsync();
    }
}