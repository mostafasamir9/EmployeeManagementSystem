using EmployeeLeaveManagementSystem.Domain.Entities;
using EmployeeLeaveManagementSystem.Domain.Enums;

namespace EmployeeLeaveManagementSystem.Domain.Interfaces.Repositories
{
    public interface ILeaveRequestRepository
    {
        Task<LeaveRequest?> GetByIdAsync(int id);
        Task<IEnumerable<LeaveRequest>> GetAllAsync();
        Task<IEnumerable<LeaveRequest>> GetByEmployeeIdAsync(int employeeId);
        Task<IEnumerable<LeaveRequest>> GetByStatusAsync(LeaveStatus status);
        Task<IEnumerable<LeaveRequest>> GetPendingRequestsAsync();
        Task<IEnumerable<LeaveRequest>> GetByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<IEnumerable<LeaveRequest>> GetOverlappingRequestsAsync(int employeeId, DateTime startDate, DateTime endDate, int? excludeRequestId = null);
        Task<LeaveRequest> AddAsync(LeaveRequest leaveRequest);
        Task UpdateAsync(LeaveRequest leaveRequest);
        Task<int> GetTotalCountAsync();
        Task<int> GetCountByStatusAsync(LeaveStatus status);
        Task<int> GetUsedDaysAsync(int employeeId, int leaveTypeId, int year);
    }
}