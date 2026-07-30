using EmployeeLeaveManagementSystem.Application.Common;
using EmployeeLeaveManagementSystem.Application.DTOs;

namespace EmployeeLeaveManagementSystem.Application.Interfaces
{
    public interface IUserService
    {
        Task<ServiceResult<UserDto>> AuthenticateAsync(LoginDto loginDto);
        Task<ServiceResult<IEnumerable<UserDto>>> GetAllUsersAsync();
        Task<ServiceResult<UserDto>> GetUserByIdAsync(int id);
        Task<ServiceResult<UserDto>> CreateUserAsync(CreateUserDto userDto);
        Task<ServiceResult<UserDto>> UpdateUserAsync(UpdateUserDto userDto);
        Task<ServiceResult> DeleteUserAsync(int id);
        Task<ServiceResult> ChangePasswordAsync(ChangePasswordDto changePasswordDto);
        Task<ServiceResult> ActivateUserAsync(int id);
        Task<ServiceResult> DeactivateUserAsync(int id);
        Task LogoutAsync();
    }
}