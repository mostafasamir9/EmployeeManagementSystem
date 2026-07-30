using EmployeeLeaveManagementSystem.Application.DTOs;
using EmployeeLeaveManagementSystem.Domain.Enums;

namespace EmployeeLeaveManagementSystem.Web.ViewModels
{
    public class LeaveDetailsViewModel
    {
        public LeaveRequestDto LeaveRequest { get; set; } = null!;
        public List<LeaveBalanceDto> LeaveBalances { get; set; } = new();
        public bool CanApprove { get; set; }
        public bool CanReject { get; set; }
        public int TotalWorkingDays { get; set; }
        public int WeekendDays { get; set; }
    }
}