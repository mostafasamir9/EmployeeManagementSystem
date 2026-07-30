using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EmployeeLeaveManagementSystem.Web.ViewModels
{
    public class LeaveRequestViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Employee is required")]
        [Display(Name = "Employee")]
        public int EmployeeId { get; set; }

        public string EmployeeName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Leave Type is required")]
        [Display(Name = "Leave Type")]
        public int LeaveTypeId { get; set; }

        [Required(ErrorMessage = "Start Date is required")]
        [DataType(DataType.Date)]
        [Display(Name = "Start Date")]
        public DateTime StartDate { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "End Date is required")]
        [DataType(DataType.Date)]
        [Display(Name = "End Date")]
        public DateTime EndDate { get; set; } = DateTime.Now.AddDays(1);

        [Required(ErrorMessage = "Reason is required")]
        [StringLength(500)]
        public string Reason { get; set; } = string.Empty;

        // Dropdown lists
        public SelectList? Employees { get; set; }
        public SelectList? LeaveTypes { get; set; }

        // Flag to determine if employee selection should be restricted
        public bool IsEmployeeRestricted { get; set; } = false;
    }

    public class ApproveRejectViewModel
    {
        public int RequestId { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public string LeaveTypeName { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int TotalDays { get; set; }
        public string Reason { get; set; } = string.Empty;

        [StringLength(500)]
        [Display(Name = "Manager Comments")]
        public string ManagerComments { get; set; } = string.Empty;
    }
}