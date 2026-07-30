namespace EmployeeLeaveManagementSystem.Application.DTOs
{
    public class DashboardDto
    {
        public int TotalEmployees { get; set; }
        public int TotalLeaveRequests { get; set; }
        public int PendingRequests { get; set; }
        public int ApprovedRequests { get; set; }
        public int RejectedRequests { get; set; }
        public List<LeaveRequestDto> RecentRequests { get; set; } = new List<LeaveRequestDto>();
        public List<EmployeeDto> RecentEmployees { get; set; } = new List<EmployeeDto>();
    }
}