using FluentValidation;
using EmployeeLeaveManagementSystem.Application.DTOs;

namespace EmployeeLeaveManagementSystem.Application.Validators
{
    public class CreateLeaveRequestDtoValidator : AbstractValidator<CreateLeaveRequestDto>
    {
        public CreateLeaveRequestDtoValidator()
        {
            RuleFor(x => x.EmployeeId)
                .GreaterThan(0).WithMessage("Please select an employee");

            RuleFor(x => x.LeaveTypeId)
                .GreaterThan(0).WithMessage("Please select a leave type");

            RuleFor(x => x.StartDate)
                .NotEmpty().WithMessage("Start Date is required")
                .Must(BeValidStartDate).WithMessage("Start Date cannot be earlier than today");

            RuleFor(x => x.EndDate)
                .NotEmpty().WithMessage("End Date is required")
                .Must((dto, endDate) => endDate >= dto.StartDate)
                .WithMessage("End Date must be after or equal to Start Date");

            RuleFor(x => x.Reason)
                .NotEmpty().WithMessage("Reason is required")
                .MaximumLength(500).WithMessage("Reason cannot exceed 500 characters");
        }

        private bool BeValidStartDate(DateTime startDate)
        {
            return startDate.Date >= DateTime.Now.Date;
        }
    }

    public class ApproveLeaveRequestDtoValidator : AbstractValidator<ApproveLeaveRequestDto>
    {
        public ApproveLeaveRequestDtoValidator()
        {
            RuleFor(x => x.RequestId)
                .GreaterThan(0).WithMessage("Invalid request ID");

            RuleFor(x => x.ManagerId)
                .GreaterThan(0).WithMessage("Invalid manager ID");

            RuleFor(x => x.ManagerComments)
                .MaximumLength(500).WithMessage("Comments cannot exceed 500 characters");
        }
    }

    public class RejectLeaveRequestDtoValidator : AbstractValidator<RejectLeaveRequestDto>
    {
        public RejectLeaveRequestDtoValidator()
        {
            RuleFor(x => x.RequestId)
                .GreaterThan(0).WithMessage("Invalid request ID");

            RuleFor(x => x.ManagerId)
                .GreaterThan(0).WithMessage("Invalid manager ID");

            RuleFor(x => x.ManagerComments)
                .NotEmpty().WithMessage("Comments are required when rejecting")
                .MaximumLength(500).WithMessage("Comments cannot exceed 500 characters");
        }
    }
}