using AutoMapper;
using FluentValidation;
using EmployeeLeaveManagementSystem.Application.Common;
using EmployeeLeaveManagementSystem.Application.DTOs;
using EmployeeLeaveManagementSystem.Application.Interfaces;
using EmployeeLeaveManagementSystem.Application.Validators;
using EmployeeLeaveManagementSystem.Domain.Entities;
using EmployeeLeaveManagementSystem.Domain.Enums;
using EmployeeLeaveManagementSystem.Domain.Interfaces;

namespace EmployeeLeaveManagementSystem.Application.Services
{
    public class LeaveRequestService : ILeaveRequestService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IValidator<CreateLeaveRequestDto> _createValidator;
        private readonly IValidator<ApproveLeaveRequestDto> _approveValidator;
        private readonly IValidator<RejectLeaveRequestDto> _rejectValidator;

        public LeaveRequestService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            IValidator<CreateLeaveRequestDto> createValidator,
            IValidator<ApproveLeaveRequestDto> approveValidator,
            IValidator<RejectLeaveRequestDto> rejectValidator)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _createValidator = createValidator;
            _approveValidator = approveValidator;
            _rejectValidator = rejectValidator;
        }

        public async Task<ServiceResult<IEnumerable<LeaveRequestDto>>> GetAllLeaveRequestsAsync()
        {
            try
            {
                var requests = await _unitOfWork.LeaveRequests.GetAllAsync();
                var requestDtos = _mapper.Map<IEnumerable<LeaveRequestDto>>(requests);
                return ServiceResult<IEnumerable<LeaveRequestDto>>.Success(requestDtos);
            }
            catch (Exception ex)
            {
                return ServiceResult<IEnumerable<LeaveRequestDto>>.Failure($"Error retrieving leave requests: {ex.Message}");
            }
        }

        public async Task<ServiceResult<IEnumerable<LeaveRequestDto>>> GetLeaveRequestsByEmployeeIdAsync(int employeeId)
        {
            try
            {
                var requests = await _unitOfWork.LeaveRequests.GetByEmployeeIdAsync(employeeId);
                var requestDtos = _mapper.Map<IEnumerable<LeaveRequestDto>>(requests);
                return ServiceResult<IEnumerable<LeaveRequestDto>>.Success(requestDtos);
            }
            catch (Exception ex)
            {
                return ServiceResult<IEnumerable<LeaveRequestDto>>.Failure($"Error retrieving employee leave requests: {ex.Message}");
            }
        }

        public async Task<ServiceResult<IEnumerable<LeaveRequestDto>>> GetLeaveRequestsByStatusAsync(LeaveStatus status)
        {
            try
            {
                var requests = await _unitOfWork.LeaveRequests.GetByStatusAsync(status);
                var requestDtos = _mapper.Map<IEnumerable<LeaveRequestDto>>(requests);
                return ServiceResult<IEnumerable<LeaveRequestDto>>.Success(requestDtos);
            }
            catch (Exception ex)
            {
                return ServiceResult<IEnumerable<LeaveRequestDto>>.Failure($"Error retrieving leave requests by status: {ex.Message}");
            }
        }

        public async Task<ServiceResult<LeaveRequestDto>> GetLeaveRequestByIdAsync(int id)
        {
            try
            {
                var request = await _unitOfWork.LeaveRequests.GetByIdAsync(id);
                if (request == null)
                    return ServiceResult<LeaveRequestDto>.Failure("Leave request not found");

                var requestDto = _mapper.Map<LeaveRequestDto>(request);
                return ServiceResult<LeaveRequestDto>.Success(requestDto);
            }
            catch (Exception ex)
            {
                return ServiceResult<LeaveRequestDto>.Failure($"Error retrieving leave request: {ex.Message}");
            }
        }

        public async Task<ServiceResult<LeaveRequestDto>> CreateLeaveRequestAsync(CreateLeaveRequestDto requestDto)
        {
            try
            {
                // Validate
                var validationResult = await _createValidator.ValidateAsync(requestDto);
                if (!validationResult.IsValid)
                {
                    var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
                    return ServiceResult<LeaveRequestDto>.Failure(errors);
                }

                // Check if employee exists
                var employee = await _unitOfWork.Employees.GetByIdAsync(requestDto.EmployeeId);
                if (employee == null)
                    return ServiceResult<LeaveRequestDto>.Failure("Employee not found");

                // Check if leave type exists and is active
                var leaveType = await _unitOfWork.LeaveTypes.GetByIdAsync(requestDto.LeaveTypeId);
                if (leaveType == null || !leaveType.IsActive)
                    return ServiceResult<LeaveRequestDto>.Failure("Leave type not found or inactive");

                // Check for overlapping requests
                var overlappingRequests = await _unitOfWork.LeaveRequests.GetOverlappingRequestsAsync(
                    requestDto.EmployeeId, requestDto.StartDate, requestDto.EndDate);
                if (overlappingRequests.Any())
                    return ServiceResult<LeaveRequestDto>.Failure("You have overlapping leave requests for these dates");

                // Check maximum days
                var usedDays = await _unitOfWork.LeaveRequests.GetUsedDaysAsync(
                    requestDto.EmployeeId, requestDto.LeaveTypeId, DateTime.Now.Year);
                var requestedDays = CalculateWorkingDays(requestDto.StartDate, requestDto.EndDate);
                if (usedDays + requestedDays > leaveType.MaximumDaysAllowed)
                    return ServiceResult<LeaveRequestDto>.Failure($"Exceeds maximum days allowed ({leaveType.MaximumDaysAllowed} days)");

                // Map and save
                var leaveRequest = _mapper.Map<LeaveRequest>(requestDto);
                var createdRequest = await _unitOfWork.LeaveRequests.AddAsync(leaveRequest);
                await _unitOfWork.SaveChangesAsync();

                // Reload with navigation properties
                var savedRequest = await _unitOfWork.LeaveRequests.GetByIdAsync(createdRequest.Id);
                var result = _mapper.Map<LeaveRequestDto>(savedRequest);
                return ServiceResult<LeaveRequestDto>.Success(result, "Leave request submitted successfully");
            }
            catch (Exception ex)
            {
                return ServiceResult<LeaveRequestDto>.Failure($"Error creating leave request: {ex.Message}");
            }
        }

        public async Task<ServiceResult<LeaveRequestDto>> ApproveLeaveRequestAsync(ApproveLeaveRequestDto approveDto)
        {
            try
            {
                // Validate
                var validationResult = await _approveValidator.ValidateAsync(approveDto);
                if (!validationResult.IsValid)
                {
                    var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
                    return ServiceResult<LeaveRequestDto>.Failure(errors);
                }

                // Check if request exists and is pending
                var request = await _unitOfWork.LeaveRequests.GetByIdAsync(approveDto.RequestId);
                if (request == null)
                    return ServiceResult<LeaveRequestDto>.Failure("Leave request not found");

                if (request.Status != LeaveStatus.Pending)
                    return ServiceResult<LeaveRequestDto>.Failure("Only pending requests can be approved");

                // Check if manager exists
                var manager = await _unitOfWork.Employees.GetByIdAsync(approveDto.ManagerId);
                if (manager == null || !manager.IsManager)
                    return ServiceResult<LeaveRequestDto>.Failure("Invalid manager");

                // Approve
                request.Status = LeaveStatus.Approved;
                request.ActionById = approveDto.ManagerId;
                request.ActionDate = DateTime.Now;
                request.ManagerComments = approveDto.ManagerComments;
                request.ModifiedDate = DateTime.Now;

                await _unitOfWork.LeaveRequests.UpdateAsync(request);
                await _unitOfWork.SaveChangesAsync();

                var result = _mapper.Map<LeaveRequestDto>(request);
                return ServiceResult<LeaveRequestDto>.Success(result, "Leave request approved successfully");
            }
            catch (Exception ex)
            {
                return ServiceResult<LeaveRequestDto>.Failure($"Error approving leave request: {ex.Message}");
            }
        }

        public async Task<ServiceResult<LeaveRequestDto>> RejectLeaveRequestAsync(RejectLeaveRequestDto rejectDto)
        {
            try
            {
                // Validate
                var validationResult = await _rejectValidator.ValidateAsync(rejectDto);
                if (!validationResult.IsValid)
                {
                    var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
                    return ServiceResult<LeaveRequestDto>.Failure(errors);
                }

                // Check if request exists and is pending
                var request = await _unitOfWork.LeaveRequests.GetByIdAsync(rejectDto.RequestId);
                if (request == null)
                    return ServiceResult<LeaveRequestDto>.Failure("Leave request not found");

                if (request.Status != LeaveStatus.Pending)
                    return ServiceResult<LeaveRequestDto>.Failure("Only pending requests can be rejected");

                // Check if manager exists
                var manager = await _unitOfWork.Employees.GetByIdAsync(rejectDto.ManagerId);
                if (manager == null || !manager.IsManager)
                    return ServiceResult<LeaveRequestDto>.Failure("Invalid manager");

                // Reject
                request.Status = LeaveStatus.Rejected;
                request.ActionById = rejectDto.ManagerId;
                request.ActionDate = DateTime.Now;
                request.ManagerComments = rejectDto.ManagerComments;
                request.ModifiedDate = DateTime.Now;

                await _unitOfWork.LeaveRequests.UpdateAsync(request);
                await _unitOfWork.SaveChangesAsync();

                var result = _mapper.Map<LeaveRequestDto>(request);
                return ServiceResult<LeaveRequestDto>.Success(result, "Leave request rejected");
            }
            catch (Exception ex)
            {
                return ServiceResult<LeaveRequestDto>.Failure($"Error rejecting leave request: {ex.Message}");
            }
        }

        public async Task<ServiceResult> ValidateLeaveRequestAsync(CreateLeaveRequestDto requestDto)
        {
            try
            {
                // Validate dates
                if (requestDto.StartDate.Date < DateTime.Now.Date)
                    return ServiceResult.Failure("Start date cannot be earlier than today");

                if (requestDto.EndDate.Date < requestDto.StartDate.Date)
                    return ServiceResult.Failure("End date must be after or equal to start date");

                // Check for overlapping requests
                var overlappingRequests = await _unitOfWork.LeaveRequests.GetOverlappingRequestsAsync(
                    requestDto.EmployeeId, requestDto.StartDate, requestDto.EndDate);
                if (overlappingRequests.Any())
                    return ServiceResult.Failure("You have overlapping leave requests for these dates");

                // Check maximum days
                var leaveType = await _unitOfWork.LeaveTypes.GetByIdAsync(requestDto.LeaveTypeId);
                if (leaveType != null)
                {
                    var usedDays = await _unitOfWork.LeaveRequests.GetUsedDaysAsync(
                        requestDto.EmployeeId, requestDto.LeaveTypeId, DateTime.Now.Year);
                    var requestedDays = CalculateWorkingDays(requestDto.StartDate, requestDto.EndDate);
                    if (usedDays + requestedDays > leaveType.MaximumDaysAllowed)
                        return ServiceResult.Failure($"Exceeds maximum days allowed ({leaveType.MaximumDaysAllowed} days)");
                }

                return ServiceResult.Success("Leave request is valid");
            }
            catch (Exception ex)
            {
                return ServiceResult.Failure($"Error validating leave request: {ex.Message}");
            }
        }

        public async Task<ServiceResult<IEnumerable<LeaveBalanceDto>>> GetLeaveBalancesAsync(int employeeId, int year)
        {
            try
            {
                var leaveTypes = await _unitOfWork.LeaveTypes.GetActiveAsync();
                var balances = new List<LeaveBalanceDto>();

                foreach (var leaveType in leaveTypes)
                {
                    var usedDays = await _unitOfWork.LeaveRequests.GetUsedDaysAsync(employeeId, leaveType.Id, year);
                    balances.Add(new LeaveBalanceDto
                    {
                        LeaveTypeName = leaveType.Name,
                        MaximumDays = leaveType.MaximumDaysAllowed,
                        UsedDays = usedDays,
                        RemainingDays = leaveType.MaximumDaysAllowed - usedDays,
                        IsExceeded = usedDays > leaveType.MaximumDaysAllowed
                    });
                }

                return ServiceResult<IEnumerable<LeaveBalanceDto>>.Success(balances);
            }
            catch (Exception ex)
            {
                return ServiceResult<IEnumerable<LeaveBalanceDto>>.Failure($"Error retrieving leave balances: {ex.Message}");
            }
        }

        private int CalculateWorkingDays(DateTime startDate, DateTime endDate)
        {
            int days = 0;
            for (var date = startDate; date <= endDate; date = date.AddDays(1))
            {
                if (date.DayOfWeek != DayOfWeek.Saturday && date.DayOfWeek != DayOfWeek.Sunday)
                    days++;
            }
            return days;
        }
    }
}