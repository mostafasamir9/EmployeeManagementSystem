using EmployeeLeaveManagementSystem.Domain.Interfaces.Repositories;
using EmployeeLeaveManagementSystem.Domain.Interfaces;
using EmployeeLeaveManagementSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore.Storage;

namespace EmployeeLeaveManagementSystem.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        private IDbContextTransaction? _transaction;
        private bool _disposed;

        public IEmployeeRepository Employees { get; }
        public ILeaveTypeRepository LeaveTypes { get; }
        public ILeaveRequestRepository LeaveRequests { get; }
        public IUserRepository Users { get; }

        public UnitOfWork(
            Data.ApplicationDbContext context,
            IEmployeeRepository employeeRepository,
            ILeaveTypeRepository leaveTypeRepository,
            ILeaveRequestRepository leaveRequestRepository,
            IUserRepository userRepository)
        {
            _context = context;
            Employees = employeeRepository;
            LeaveTypes = leaveTypeRepository;
            LeaveRequests = leaveRequestRepository;
            Users = userRepository;
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public async Task BeginTransactionAsync()
        {
            _transaction = await _context.Database.BeginTransactionAsync();
        }

        public async Task CommitTransactionAsync()
        {
            if (_transaction != null)
            {
                await _transaction.CommitAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public async Task RollbackTransactionAsync()
        {
            if (_transaction != null)
            {
                await _transaction.RollbackAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed && disposing)
            {
                _context.Dispose();
                _transaction?.Dispose();
            }
            _disposed = true;
        }
    }
}