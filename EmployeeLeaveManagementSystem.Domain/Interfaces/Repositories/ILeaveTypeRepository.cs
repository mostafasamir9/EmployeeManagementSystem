using EmployeeLeaveManagementSystem.Domain.Entities;

namespace EmployeeLeaveManagementSystem.Domain.Interfaces.Repositories
{
    public interface ILeaveTypeRepository
    {
        Task<LeaveType?> GetByIdAsync(int id);
        Task<IEnumerable<LeaveType>> GetAllAsync();
        Task<IEnumerable<LeaveType>> GetActiveAsync();
        Task<LeaveType?> GetByNameAsync(string name);
        Task<bool> IsNameUniqueAsync(string name, int? excludeId = null);
        Task<LeaveType> AddAsync(LeaveType leaveType);
        Task UpdateAsync(LeaveType leaveType);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}