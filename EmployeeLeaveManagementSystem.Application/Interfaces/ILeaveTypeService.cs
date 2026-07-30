using EmployeeLeaveManagementSystem.Application.Common;
using EmployeeLeaveManagementSystem.Application.DTOs;

namespace EmployeeLeaveManagementSystem.Application.Interfaces
{
    public interface ILeaveTypeService
    {
        Task<ServiceResult<IEnumerable<LeaveTypeDto>>> GetAllLeaveTypesAsync();
        Task<ServiceResult<IEnumerable<LeaveTypeDto>>> GetActiveLeaveTypesAsync();
        Task<ServiceResult<LeaveTypeDto>> GetLeaveTypeByIdAsync(int id);
        Task<ServiceResult<LeaveTypeDto>> CreateLeaveTypeAsync(CreateLeaveTypeDto leaveTypeDto);
        Task<ServiceResult<LeaveTypeDto>> UpdateLeaveTypeAsync(UpdateLeaveTypeDto leaveTypeDto);
        Task<ServiceResult> DeleteLeaveTypeAsync(int id);
    }
}