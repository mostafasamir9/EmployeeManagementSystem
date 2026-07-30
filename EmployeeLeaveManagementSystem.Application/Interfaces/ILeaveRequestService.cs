using EmployeeLeaveManagementSystem.Application.Common;
using EmployeeLeaveManagementSystem.Application.DTOs;
using EmployeeLeaveManagementSystem.Domain.Enums;

namespace EmployeeLeaveManagementSystem.Application.Interfaces
{
    public interface ILeaveRequestService
    {
        Task<ServiceResult<IEnumerable<LeaveRequestDto>>> GetAllLeaveRequestsAsync();
        Task<ServiceResult<IEnumerable<LeaveRequestDto>>> GetLeaveRequestsByEmployeeIdAsync(int employeeId);
        Task<ServiceResult<IEnumerable<LeaveRequestDto>>> GetLeaveRequestsByStatusAsync(LeaveStatus status);
        Task<ServiceResult<LeaveRequestDto>> GetLeaveRequestByIdAsync(int id);
        Task<ServiceResult<LeaveRequestDto>> CreateLeaveRequestAsync(CreateLeaveRequestDto requestDto);
        Task<ServiceResult<LeaveRequestDto>> ApproveLeaveRequestAsync(ApproveLeaveRequestDto approveDto);
        Task<ServiceResult<LeaveRequestDto>> RejectLeaveRequestAsync(RejectLeaveRequestDto rejectDto);
        Task<ServiceResult> ValidateLeaveRequestAsync(CreateLeaveRequestDto requestDto);
        Task<ServiceResult<IEnumerable<LeaveBalanceDto>>> GetLeaveBalancesAsync(int employeeId, int year);
    }
}