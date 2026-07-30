using AutoMapper;
using FluentValidation;
using EmployeeLeaveManagementSystem.Application.Common;
using EmployeeLeaveManagementSystem.Application.DTOs;
using EmployeeLeaveManagementSystem.Application.Interfaces;
using EmployeeLeaveManagementSystem.Application.Validators;
using EmployeeLeaveManagementSystem.Domain.Entities;
using EmployeeLeaveManagementSystem.Domain.Interfaces;

namespace EmployeeLeaveManagementSystem.Application.Services
{
    public class LeaveTypeService : ILeaveTypeService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IValidator<CreateLeaveTypeDto> _createValidator;
        private readonly IValidator<UpdateLeaveTypeDto> _updateValidator;

        public LeaveTypeService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            IValidator<CreateLeaveTypeDto> createValidator,
            IValidator<UpdateLeaveTypeDto> updateValidator)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
        }

        public async Task<ServiceResult<IEnumerable<LeaveTypeDto>>> GetAllLeaveTypesAsync()
        {
            try
            {
                var leaveTypes = await _unitOfWork.LeaveTypes.GetAllAsync();
                var leaveTypeDtos = _mapper.Map<IEnumerable<LeaveTypeDto>>(leaveTypes);
                return ServiceResult<IEnumerable<LeaveTypeDto>>.Success(leaveTypeDtos);
            }
            catch (Exception ex)
            {
                return ServiceResult<IEnumerable<LeaveTypeDto>>.Failure($"Error retrieving leave types: {ex.Message}");
            }
        }

        public async Task<ServiceResult<IEnumerable<LeaveTypeDto>>> GetActiveLeaveTypesAsync()
        {
            try
            {
                var leaveTypes = await _unitOfWork.LeaveTypes.GetActiveAsync();
                var leaveTypeDtos = _mapper.Map<IEnumerable<LeaveTypeDto>>(leaveTypes);
                return ServiceResult<IEnumerable<LeaveTypeDto>>.Success(leaveTypeDtos);
            }
            catch (Exception ex)
            {
                return ServiceResult<IEnumerable<LeaveTypeDto>>.Failure($"Error retrieving active leave types: {ex.Message}");
            }
        }

        public async Task<ServiceResult<LeaveTypeDto>> GetLeaveTypeByIdAsync(int id)
        {
            try
            {
                var leaveType = await _unitOfWork.LeaveTypes.GetByIdAsync(id);
                if (leaveType == null)
                    return ServiceResult<LeaveTypeDto>.Failure("Leave type not found");

                var leaveTypeDto = _mapper.Map<LeaveTypeDto>(leaveType);
                return ServiceResult<LeaveTypeDto>.Success(leaveTypeDto);
            }
            catch (Exception ex)
            {
                return ServiceResult<LeaveTypeDto>.Failure($"Error retrieving leave type: {ex.Message}");
            }
        }

        public async Task<ServiceResult<LeaveTypeDto>> CreateLeaveTypeAsync(CreateLeaveTypeDto leaveTypeDto)
        {
            try
            {
                // Validate
                var validationResult = await _createValidator.ValidateAsync(leaveTypeDto);
                if (!validationResult.IsValid)
                {
                    var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
                    return ServiceResult<LeaveTypeDto>.Failure(errors);
                }

                // Check if name already exists
                var existingLeaveType = await _unitOfWork.LeaveTypes.GetByNameAsync(leaveTypeDto.Name);
                if (existingLeaveType != null)
                    return ServiceResult<LeaveTypeDto>.Failure("Leave type name already exists");

                // Map and save
                var leaveType = _mapper.Map<LeaveType>(leaveTypeDto);
                var createdLeaveType = await _unitOfWork.LeaveTypes.AddAsync(leaveType);
                await _unitOfWork.SaveChangesAsync();

                var result = _mapper.Map<LeaveTypeDto>(createdLeaveType);
                return ServiceResult<LeaveTypeDto>.Success(result, "Leave type created successfully");
            }
            catch (Exception ex)
            {
                return ServiceResult<LeaveTypeDto>.Failure($"Error creating leave type: {ex.Message}");
            }
        }

        public async Task<ServiceResult<LeaveTypeDto>> UpdateLeaveTypeAsync(UpdateLeaveTypeDto leaveTypeDto)
        {
            try
            {
                // Validate
                var validationResult = await _updateValidator.ValidateAsync(leaveTypeDto);
                if (!validationResult.IsValid)
                {
                    var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
                    return ServiceResult<LeaveTypeDto>.Failure(errors);
                }

                // Check if exists
                var existingLeaveType = await _unitOfWork.LeaveTypes.GetByIdAsync(leaveTypeDto.Id);
                if (existingLeaveType == null)
                    return ServiceResult<LeaveTypeDto>.Failure("Leave type not found");

                // Check name uniqueness
                var isNameUnique = await _unitOfWork.LeaveTypes.IsNameUniqueAsync(leaveTypeDto.Name, leaveTypeDto.Id);
                if (!isNameUnique)
                    return ServiceResult<LeaveTypeDto>.Failure("Leave type name already exists");

                // Map and update
                _mapper.Map(leaveTypeDto, existingLeaveType);
                await _unitOfWork.LeaveTypes.UpdateAsync(existingLeaveType);
                await _unitOfWork.SaveChangesAsync();

                var result = _mapper.Map<LeaveTypeDto>(existingLeaveType);
                return ServiceResult<LeaveTypeDto>.Success(result, "Leave type updated successfully");
            }
            catch (Exception ex)
            {
                return ServiceResult<LeaveTypeDto>.Failure($"Error updating leave type: {ex.Message}");
            }
        }

        public async Task<ServiceResult> DeleteLeaveTypeAsync(int id)
        {
            try
            {
                var leaveType = await _unitOfWork.LeaveTypes.GetByIdAsync(id);
                if (leaveType == null)
                    return ServiceResult.Failure("Leave type not found");

                await _unitOfWork.LeaveTypes.DeleteAsync(id);
                await _unitOfWork.SaveChangesAsync();

                return ServiceResult.Success("Leave type deleted successfully");
            }
            catch (Exception ex)
            {
                return ServiceResult.Failure($"Error deleting leave type: {ex.Message}");
            }
        }
    }
}