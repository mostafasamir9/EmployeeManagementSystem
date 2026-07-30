
namespace EmployeeLeaveManagementSystem.Domain.Entities
{
    public class LeaveType : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public int MaximumDaysAllowed { get; set; }
        public string Description { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public ICollection<LeaveRequest> LeaveRequests { get; set; } = new List<LeaveRequest>();
    }
}