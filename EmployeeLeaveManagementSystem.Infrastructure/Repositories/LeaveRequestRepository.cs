using EmployeeLeaveManagementSystem.Domain.Interfaces.Repositories;
using EmployeeLeaveManagementSystem.Domain.Entities;
using EmployeeLeaveManagementSystem.Domain.Enums;
using EmployeeLeaveManagementSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EmployeeLeaveManagementSystem.Infrastructure.Repositories
{
    public class LeaveRequestRepository : ILeaveRequestRepository
    {
        private readonly ApplicationDbContext _context;

        public LeaveRequestRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<LeaveRequest?> GetByIdAsync(int id)
        {
            return await _context.LeaveRequests
                .Include(lr => lr.Employee)
                .Include(lr => lr.LeaveType)
                .Include(lr => lr.ActionBy)
                .FirstOrDefaultAsync(lr => lr.Id == id);
        }

        public async Task<IEnumerable<LeaveRequest>> GetAllAsync()
        {
            return await _context.LeaveRequests
                .Include(lr => lr.Employee)
                .Include(lr => lr.LeaveType)
                .Include(lr => lr.ActionBy)
                .OrderByDescending(lr => lr.RequestDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<LeaveRequest>> GetByEmployeeIdAsync(int employeeId)
        {
            return await _context.LeaveRequests
                .Include(lr => lr.Employee)
                .Include(lr => lr.LeaveType)
                .Include(lr => lr.ActionBy)
                .Where(lr => lr.EmployeeId == employeeId)
                .OrderByDescending(lr => lr.RequestDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<LeaveRequest>> GetByStatusAsync(LeaveStatus status)
        {
            return await _context.LeaveRequests
                .Include(lr => lr.Employee)
                .Include(lr => lr.LeaveType)
                .Include(lr => lr.ActionBy)
                .Where(lr => lr.Status == status)
                .OrderByDescending(lr => lr.RequestDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<LeaveRequest>> GetPendingRequestsAsync()
        {
            return await GetByStatusAsync(LeaveStatus.Pending);
        }

        public async Task<IEnumerable<LeaveRequest>> GetByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await _context.LeaveRequests
                .Include(lr => lr.Employee)
                .Include(lr => lr.LeaveType)
                .Where(lr => lr.StartDate <= endDate && lr.EndDate >= startDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<LeaveRequest>> GetOverlappingRequestsAsync(
            int employeeId, DateTime startDate, DateTime endDate, int? excludeRequestId = null)
        {
            var query = _context.LeaveRequests
                .Where(lr => lr.EmployeeId == employeeId
                    && lr.Status != LeaveStatus.Rejected
                    && lr.StartDate <= endDate
                    && lr.EndDate >= startDate);

            if (excludeRequestId.HasValue)
                query = query.Where(lr => lr.Id != excludeRequestId.Value);

            return await query.ToListAsync();
        }

        public async Task<LeaveRequest> AddAsync(LeaveRequest leaveRequest)
        {
            await _context.LeaveRequests.AddAsync(leaveRequest);
            return leaveRequest;
        }

        public async Task UpdateAsync(LeaveRequest leaveRequest)
        {
            _context.LeaveRequests.Update(leaveRequest);
            await Task.CompletedTask;
        }

        public async Task<int> GetTotalCountAsync()
        {
            return await _context.LeaveRequests.CountAsync();
        }

        public async Task<int> GetCountByStatusAsync(LeaveStatus status)
        {
            return await _context.LeaveRequests.CountAsync(lr => lr.Status == status);
        }

        public async Task<int> GetUsedDaysAsync(int employeeId, int leaveTypeId, int year)
        {
            var approvedRequests = await _context.LeaveRequests
                .Where(lr => lr.EmployeeId == employeeId
                    && lr.LeaveTypeId == leaveTypeId
                    && lr.Status == LeaveStatus.Approved
                    && lr.StartDate.Year == year)
                .ToListAsync();

            int totalDays = 0;
            foreach (var request in approvedRequests)
            {
                totalDays += CalculateWorkingDays(request.StartDate, request.EndDate);
            }

            return totalDays;
        }

        private int CalculateWorkingDays(DateTime startDate, DateTime endDate)
        {
            int days = 0;
            for (var date = startDate; date <= endDate; date = date.AddDays(1))
            {
                if (date.DayOfWeek != DayOfWeek.Saturday && date.DayOfWeek != DayOfWeek.Sunday)
                    days++;
            }
            return days;
        }
    }
}