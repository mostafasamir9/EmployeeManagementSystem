using System.ComponentModel.DataAnnotations;

namespace EmployeeLeaveManagementSystem.Application.DTOs
{
    public class LeaveTypeDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int MaximumDaysAllowed { get; set; }
        public string Description { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
    }

    public class CreateLeaveTypeDto
    {
        [Required(ErrorMessage = "Leave Type Name is required")]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Maximum Days Allowed is required")]
        [Range(1, 365, ErrorMessage = "Days must be between 1 and 365")]
        public int MaximumDaysAllowed { get; set; }

        [StringLength(200)]
        public string Description { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;
    }

    public class UpdateLeaveTypeDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Leave Type Name is required")]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Maximum Days Allowed is required")]
        [Range(1, 365, ErrorMessage = "Days must be between 1 and 365")]
        public int MaximumDaysAllowed { get; set; }

        [StringLength(200)]
        public string Description { get; set; } = string.Empty;

        public bool IsActive { get; set; }
    }
}