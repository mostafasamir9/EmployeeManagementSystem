namespace EmployeeLeaveManagementSystem.Application.DTOs
{
    public class LeaveBalanceDto
    {
        public string LeaveTypeName { get; set; } = string.Empty;
        public int MaximumDays { get; set; }
        public int UsedDays { get; set; }
        public int RemainingDays { get; set; }
        public bool IsExceeded { get; set; }
    }
}