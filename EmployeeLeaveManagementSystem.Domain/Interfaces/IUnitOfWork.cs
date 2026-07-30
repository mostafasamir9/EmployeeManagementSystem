using EmployeeLeaveManagementSystem.Domain.Interfaces.Repositories;

namespace EmployeeLeaveManagementSystem.Domain.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IEmployeeRepository Employees { get; }
        ILeaveTypeRepository LeaveTypes { get; }
        ILeaveRequestRepository LeaveRequests { get; }
        IUserRepository Users { get; }

        Task<int> SaveChangesAsync();
        Task BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();
    }
}