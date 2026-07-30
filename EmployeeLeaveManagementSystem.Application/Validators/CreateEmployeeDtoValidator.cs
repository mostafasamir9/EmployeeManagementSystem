using FluentValidation;
using EmployeeLeaveManagementSystem.Application.DTOs;

namespace EmployeeLeaveManagementSystem.Application.Validators
{
    public class CreateEmployeeDtoValidator : AbstractValidator<CreateEmployeeDto>
    {
        public CreateEmployeeDtoValidator()
        {
            RuleFor(x => x.EmployeeCode)
                .NotEmpty().WithMessage("Employee Code is required")
                .MaximumLength(20).WithMessage("Employee Code cannot exceed 20 characters")
                .Matches(@"^[A-Z0-9]+$").WithMessage("Employee Code must contain only uppercase letters and numbers");

            RuleFor(x => x.EmployeeName)
                .NotEmpty().WithMessage("Employee Name is required")
                .MaximumLength(100).WithMessage("Employee Name cannot exceed 100 characters")
                .Matches(@"^[a-zA-Z\s]+$").WithMessage("Employee Name must contain only letters");

            RuleFor(x => x.Department)
                .NotEmpty().WithMessage("Department is required")
                .MaximumLength(50).WithMessage("Department cannot exceed 50 characters");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required")
                .EmailAddress().WithMessage("Invalid email address")
                .MaximumLength(100).WithMessage("Email cannot exceed 100 characters");

            RuleFor(x => x.PhoneNumber)
                .NotEmpty().WithMessage("Phone Number is required")
                .Matches(@"^[\d\-\(\)\s\+]+$").WithMessage("Invalid phone number format")
                .MaximumLength(20).WithMessage("Phone Number cannot exceed 20 characters");
        }
    }

    public class UpdateEmployeeDtoValidator : AbstractValidator<UpdateEmployeeDto>
    {
        public UpdateEmployeeDtoValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Invalid employee ID");

            RuleFor(x => x.EmployeeCode)
                .NotEmpty().WithMessage("Employee Code is required")
                .MaximumLength(20).WithMessage("Employee Code cannot exceed 20 characters")
                .Matches(@"^[A-Z0-9]+$").WithMessage("Employee Code must contain only uppercase letters and numbers");

            RuleFor(x => x.EmployeeName)
                .NotEmpty().WithMessage("Employee Name is required")
                .MaximumLength(100).WithMessage("Employee Name cannot exceed 100 characters");

            RuleFor(x => x.Department)
                .NotEmpty().WithMessage("Department is required")
                .MaximumLength(50).WithMessage("Department cannot exceed 50 characters");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required")
                .EmailAddress().WithMessage("Invalid email address")
                .MaximumLength(100).WithMessage("Email cannot exceed 100 characters");

            RuleFor(x => x.PhoneNumber)
                .NotEmpty().WithMessage("Phone Number is required")
                .Matches(@"^[\d\-\(\)\s\+]+$").WithMessage("Invalid phone number format")
                .MaximumLength(20).WithMessage("Phone Number cannot exceed 20 characters");
        }
    }
}