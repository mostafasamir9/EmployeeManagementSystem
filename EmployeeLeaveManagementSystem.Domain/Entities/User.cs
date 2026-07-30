using System.ComponentModel.DataAnnotations;

namespace EmployeeLeaveManagementSystem.Domain.Entities
{
    public class User : BaseEntity
    {
        [Required]
        [StringLength(50)]
        public string Username { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        public int? EmployeeId { get; set; }

        [StringLength(20)]
        public string Role { get; set; } = "Employee"; // Admin, Manager, Employee

        public bool IsActive { get; set; } = true;

        public DateTime? LastLoginDate { get; set; }

        // Navigation properties
        public Employee? Employee { get; set; }
    }
}