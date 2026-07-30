using FluentValidation;
using EmployeeLeaveManagementSystem.Application.DTOs;

namespace EmployeeLeaveManagementSystem.Application.Validators
{
    public class CreateLeaveTypeDtoValidator : AbstractValidator<CreateLeaveTypeDto>
    {
        public CreateLeaveTypeDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Leave Type Name is required")
                .MaximumLength(50).WithMessage("Leave Type Name cannot exceed 50 characters");

            RuleFor(x => x.MaximumDaysAllowed)
                .NotEmpty().WithMessage("Maximum Days Allowed is required")
                .InclusiveBetween(1, 365).WithMessage("Days must be between 1 and 365");

            RuleFor(x => x.Description)
                .MaximumLength(200).WithMessage("Description cannot exceed 200 characters");
        }
    }

    public class UpdateLeaveTypeDtoValidator : AbstractValidator<UpdateLeaveTypeDto>
    {
        public UpdateLeaveTypeDtoValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Invalid leave type ID");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Leave Type Name is required")
                .MaximumLength(50).WithMessage("Leave Type Name cannot exceed 50 characters");

            RuleFor(x => x.MaximumDaysAllowed)
                .NotEmpty().WithMessage("Maximum Days Allowed is required")
                .InclusiveBetween(1, 365).WithMessage("Days must be between 1 and 365");

            RuleFor(x => x.Description)
                .MaximumLength(200).WithMessage("Description cannot exceed 200 characters");
        }
    }
}