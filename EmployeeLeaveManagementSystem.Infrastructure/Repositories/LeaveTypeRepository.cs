using EmployeeLeaveManagementSystem.Domain.Interfaces.Repositories;
using EmployeeLeaveManagementSystem.Domain.Entities;
using EmployeeLeaveManagementSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EmployeeLeaveManagementSystem.Infrastructure.Repositories
{
    public class LeaveTypeRepository : ILeaveTypeRepository
    {
        private readonly ApplicationDbContext _context;

        public LeaveTypeRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<LeaveType?> GetByIdAsync(int id)
        {
            return await _context.LeaveTypes
                .FirstOrDefaultAsync(lt => lt.Id == id);
        }

        public async Task<IEnumerable<LeaveType>> GetAllAsync()
        {
            return await _context.LeaveTypes
                .OrderBy(lt => lt.Name)
                .ToListAsync();
        }

        public async Task<IEnumerable<LeaveType>> GetActiveAsync()
        {
            return await _context.LeaveTypes
                .Where(lt => lt.IsActive)
                .OrderBy(lt => lt.Name)
                .ToListAsync();
        }

        public async Task<LeaveType?> GetByNameAsync(string name)
        {
            return await _context.LeaveTypes
                .FirstOrDefaultAsync(lt => lt.Name.ToLower() == name.ToLower());
        }

        public async Task<bool> IsNameUniqueAsync(string name, int? excludeId = null)
        {
            var query = _context.LeaveTypes.Where(lt => lt.Name.ToLower() == name.ToLower());

            if (excludeId.HasValue)
                query = query.Where(lt => lt.Id != excludeId.Value);

            return !await query.AnyAsync();
        }

        public async Task<LeaveType> AddAsync(LeaveType leaveType)
        {
            await _context.LeaveTypes.AddAsync(leaveType);
            return leaveType;
        }

        public async Task UpdateAsync(LeaveType leaveType)
        {
            _context.LeaveTypes.Update(leaveType);
            await Task.CompletedTask;
        }

        public async Task DeleteAsync(int id)
        {
            var leaveType = await GetByIdAsync(id);
            if (leaveType != null)
            {
                leaveType.IsDeleted = true;
                leaveType.ModifiedDate = DateTime.Now;
                _context.LeaveTypes.Update(leaveType);
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.LeaveTypes.AnyAsync(lt => lt.Id == id);
        }
    }
}