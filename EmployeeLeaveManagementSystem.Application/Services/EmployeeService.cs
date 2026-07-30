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
    public class EmployeeService : IEmployeeService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IValidator<CreateEmployeeDto> _createValidator;
        private readonly IValidator<UpdateEmployeeDto> _updateValidator;

        public EmployeeService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            IValidator<CreateEmployeeDto> createValidator,
            IValidator<UpdateEmployeeDto> updateValidator)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
        }

        public async Task<ServiceResult<IEnumerable<EmployeeDto>>> GetAllEmployeesAsync()
        {
            try
            {
                var employees = await _unitOfWork.Employees.GetAllAsync();
                var employeeDtos = _mapper.Map<IEnumerable<EmployeeDto>>(employees);
                return ServiceResult<IEnumerable<EmployeeDto>>.Success(employeeDtos);
            }
            catch (Exception ex)
            {
                return ServiceResult<IEnumerable<EmployeeDto>>.Failure($"Error retrieving employees: {ex.Message}");
            }
        }

        public async Task<ServiceResult<EmployeeDto>> GetEmployeeByIdAsync(int id)
        {
            try
            {
                var employee = await _unitOfWork.Employees.GetByIdAsync(id);
                if (employee == null)
                    return ServiceResult<EmployeeDto>.Failure("Employee not found");

                var employeeDto = _mapper.Map<EmployeeDto>(employee);
                return ServiceResult<EmployeeDto>.Success(employeeDto);
            }
            catch (Exception ex)
            {
                return ServiceResult<EmployeeDto>.Failure($"Error retrieving employee: {ex.Message}");
            }
        }

        public async Task<ServiceResult<EmployeeDto>> CreateEmployeeAsync(CreateEmployeeDto employeeDto)
        {
            try
            {
                // Validate
                var validationResult = await _createValidator.ValidateAsync(employeeDto);
                if (!validationResult.IsValid)
                {
                    var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
                    return ServiceResult<EmployeeDto>.Failure(errors);
                }

                // Check uniqueness
                var isCodeUnique = await _unitOfWork.Employees.IsEmployeeCodeUniqueAsync(employeeDto.EmployeeCode);
                if (!isCodeUnique)
                    return ServiceResult<EmployeeDto>.Failure("Employee code already exists");

                var isEmailUnique = await _unitOfWork.Employees.IsEmailUniqueAsync(employeeDto.Email);
                if (!isEmailUnique)
                    return ServiceResult<EmployeeDto>.Failure("Email already exists");

                // Map and save
                var employee = _mapper.Map<Employee>(employeeDto);
                var createdEmployee = await _unitOfWork.Employees.AddAsync(employee);
                await _unitOfWork.SaveChangesAsync();

                var result = _mapper.Map<EmployeeDto>(createdEmployee);
                return ServiceResult<EmployeeDto>.Success(result, "Employee created successfully");
            }
            catch (Exception ex)
            {
                return ServiceResult<EmployeeDto>.Failure($"Error creating employee: {ex.Message}");
            }
        }

        public async Task<ServiceResult<EmployeeDto>> UpdateEmployeeAsync(UpdateEmployeeDto employeeDto)
        {
            try
            {
                // Validate
                var validationResult = await _updateValidator.ValidateAsync(employeeDto);
                if (!validationResult.IsValid)
                {
                    var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
                    return ServiceResult<EmployeeDto>.Failure(errors);
                }

                // Check if employee exists
                var existingEmployee = await _unitOfWork.Employees.GetByIdAsync(employeeDto.Id);
                if (existingEmployee == null)
                    return ServiceResult<EmployeeDto>.Failure("Employee not found");

                // Check uniqueness
                var isCodeUnique = await _unitOfWork.Employees.IsEmployeeCodeUniqueAsync(employeeDto.EmployeeCode, employeeDto.Id);
                if (!isCodeUnique)
                    return ServiceResult<EmployeeDto>.Failure("Employee code already exists");

                var isEmailUnique = await _unitOfWork.Employees.IsEmailUniqueAsync(employeeDto.Email, employeeDto.Id);
                if (!isEmailUnique)
                    return ServiceResult<EmployeeDto>.Failure("Email already exists");

                // Map and update
                _mapper.Map(employeeDto, existingEmployee);
                await _unitOfWork.Employees.UpdateAsync(existingEmployee);
                await _unitOfWork.SaveChangesAsync();

                var result = _mapper.Map<EmployeeDto>(existingEmployee);
                return ServiceResult<EmployeeDto>.Success(result, "Employee updated successfully");
            }
            catch (Exception ex)
            {
                return ServiceResult<EmployeeDto>.Failure($"Error updating employee: {ex.Message}");
            }
        }

        public async Task<ServiceResult> DeleteEmployeeAsync(int id)
        {
            try
            {
                var employee = await _unitOfWork.Employees.GetByIdAsync(id);
                if (employee == null)
                    return ServiceResult.Failure("Employee not found");

                await _unitOfWork.Employees.DeleteAsync(id);
                await _unitOfWork.SaveChangesAsync();

                return ServiceResult.Success("Employee deleted successfully");
            }
            catch (Exception ex)
            {
                return ServiceResult.Failure($"Error deleting employee: {ex.Message}");
            }
        }

        public async Task<ServiceResult<IEnumerable<EmployeeDto>>> GetManagersAsync()
        {
            try
            {
                var employees = await _unitOfWork.Employees.GetAllAsync();
                var managers = employees.Where(e => e.IsManager && !e.IsDeleted);
                var managerDtos = _mapper.Map<IEnumerable<EmployeeDto>>(managers);
                return ServiceResult<IEnumerable<EmployeeDto>>.Success(managerDtos);
            }
            catch (Exception ex)
            {
                return ServiceResult<IEnumerable<EmployeeDto>>.Failure($"Error retrieving managers: {ex.Message}");
            }
        }

        public async Task<ServiceResult<bool>> IsEmployeeCodeUniqueAsync(string employeeCode, int? excludeId = null)
        {
            try
            {
                var isUnique = await _unitOfWork.Employees.IsEmployeeCodeUniqueAsync(employeeCode, excludeId);
                return ServiceResult<bool>.Success(isUnique);
            }
            catch (Exception ex)
            {
                return ServiceResult<bool>.Failure($"Error checking employee code: {ex.Message}");
            }
        }

        public async Task<ServiceResult<EmployeeDto>> GetEmployeeByUserIdAsync(int userId)
        {
            try
            {
                // Get user to find linked employee
                var user = await _unitOfWork.Users.GetByIdAsync(userId);
                if (user == null || !user.EmployeeId.HasValue)
                    return ServiceResult<EmployeeDto>.Failure("No employee linked to this user account");

                var employee = await _unitOfWork.Employees.GetByIdAsync(user.EmployeeId.Value);
                if (employee == null)
                    return ServiceResult<EmployeeDto>.Failure("Employee not found");

                var employeeDto = _mapper.Map<EmployeeDto>(employee);
                return ServiceResult<EmployeeDto>.Success(employeeDto);
            }
            catch (Exception ex)
            {
                return ServiceResult<EmployeeDto>.Failure($"Error retrieving employee: {ex.Message}");
            }
        }

        public async Task<ServiceResult<bool>> IsEmailUniqueAsync(string email, int? excludeId = null)
        {
            try
            {
                var isUnique = await _unitOfWork.Employees.IsEmailUniqueAsync(email, excludeId);
                return ServiceResult<bool>.Success(isUnique);
            }
            catch (Exception ex)
            {
                return ServiceResult<bool>.Failure($"Error checking email: {ex.Message}");
            }
        }
    }
}