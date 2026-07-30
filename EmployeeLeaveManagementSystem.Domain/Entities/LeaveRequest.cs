using EmployeeLeaveManagementSystem.Domain.Enums;

namespace EmployeeLeaveManagementSystem.Domain.Entities
{
    public class LeaveRequest : BaseEntity
    {
        public int EmployeeId { get; set; }
        public int LeaveTypeId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Reason { get; set; } = string.Empty;
        public LeaveStatus Status { get; set; }
        public DateTime RequestDate { get; set; }
        public int? ActionById { get; set; }
        public DateTime? ActionDate { get; set; }
        public string ManagerComments { get; set; } = string.Empty;
        public Employee Employee { get; set; } = null!;
        public LeaveType LeaveType { get; set; } = null!;
        public Employee ActionBy { get; set; } = null!;
    }
}