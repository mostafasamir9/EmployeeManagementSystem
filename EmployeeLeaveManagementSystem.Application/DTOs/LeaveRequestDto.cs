using System.ComponentModel.DataAnnotations;
using EmployeeLeaveManagementSystem.Domain.Enums;

namespace EmployeeLeaveManagementSystem.Application.DTOs
{
    public class LeaveRequestDto
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public string EmployeeCode { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public int LeaveTypeId { get; set; }
        public string LeaveTypeName { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Reason { get; set; } = string.Empty;
        public LeaveStatus Status { get; set; }
        public DateTime RequestDate { get; set; }
        public int? ActionById { get; set; }
        public string ActionByName { get; set; } = string.Empty;
        public DateTime? ActionDate { get; set; }
        public string ManagerComments { get; set; } = string.Empty;
        public int TotalDays { get; set; }
    }

    public class CreateLeaveRequestDto
    {
        [Required(ErrorMessage = "Employee is required")]
        [Display(Name = "Employee")]
        public int EmployeeId { get; set; }

        [Required(ErrorMessage = "Leave Type is required")]
        [Display(Name = "Leave Type")]
        public int LeaveTypeId { get; set; }

        [Required(ErrorMessage = "Start Date is required")]
        [DataType(DataType.Date)]
        [Display(Name = "Start Date")]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "End Date is required")]
        [DataType(DataType.Date)]
        [Display(Name = "End Date")]
        public DateTime EndDate { get; set; }

        [Required(ErrorMessage = "Reason is required")]
        [StringLength(500)]
        public string Reason { get; set; } = string.Empty;
    }

    public class ApproveLeaveRequestDto
    {
        [Required]
        public int RequestId { get; set; }

        [Required]
        public int ManagerId { get; set; }

        [StringLength(500)]
        public string ManagerComments { get; set; } = string.Empty;
    }

    public class RejectLeaveRequestDto
    {
        [Required]
        public int RequestId { get; set; }

        [Required]
        public int ManagerId { get; set; }

        [Required(ErrorMessage = "Comments are required when rejecting")]
        [StringLength(500)]
        public string ManagerComments { get; set; } = string.Empty;
    }
}