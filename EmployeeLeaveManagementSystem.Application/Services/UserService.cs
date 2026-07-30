using AutoMapper;
using EmployeeLeaveManagementSystem.Application.Common;
using EmployeeLeaveManagementSystem.Application.DTOs;
using EmployeeLeaveManagementSystem.Application.Interfaces;
using EmployeeLeaveManagementSystem.Domain.Entities;
using EmployeeLeaveManagementSystem.Domain.Interfaces;
using System.Security.Cryptography;

namespace EmployeeLeaveManagementSystem.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public UserService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<ServiceResult<UserDto>> AuthenticateAsync(LoginDto loginDto)
        {
            try
            {
                var user = await _unitOfWork.Users.GetByUsernameAsync(loginDto.Username);

                if (user == null)
                    return ServiceResult<UserDto>.Failure("Invalid username or password");

                if (!user.IsActive)
                    return ServiceResult<UserDto>.Failure("Account is deactivated. Please contact administrator.");

                if (!VerifyPassword(loginDto.Password, user.PasswordHash))
                    return ServiceResult<UserDto>.Failure("Invalid username or password");

                // Update last login
                user.LastLoginDate = DateTime.Now;
                await _unitOfWork.Users.UpdateAsync(user);
                await _unitOfWork.SaveChangesAsync();

                var userDto = _mapper.Map<UserDto>(user);
                return ServiceResult<UserDto>.Success(userDto, "Login successful");
            }
            catch (Exception ex)
            {
                return ServiceResult<UserDto>.Failure($"Login failed: {ex.Message}");
            }
        }

        public async Task<ServiceResult<IEnumerable<UserDto>>> GetAllUsersAsync()
        {
            try
            {
                var users = await _unitOfWork.Users.GetAllAsync();
                var userDtos = _mapper.Map<IEnumerable<UserDto>>(users);
                return ServiceResult<IEnumerable<UserDto>>.Success(userDtos);
            }
            catch (Exception ex)
            {
                return ServiceResult<IEnumerable<UserDto>>.Failure($"Error retrieving users: {ex.Message}");
            }
        }

        public async Task<ServiceResult<UserDto>> GetUserByIdAsync(int id)
        {
            try
            {
                var user = await _unitOfWork.Users.GetByIdAsync(id);
                if (user == null)
                    return ServiceResult<UserDto>.Failure("User not found");

                var userDto = _mapper.Map<UserDto>(user);
                return ServiceResult<UserDto>.Success(userDto);
            }
            catch (Exception ex)
            {
                return ServiceResult<UserDto>.Failure($"Error retrieving user: {ex.Message}");
            }
        }

        public async Task<ServiceResult<UserDto>> CreateUserAsync(CreateUserDto userDto)
        {
            try
            {
                // Validate uniqueness
                if (!await _unitOfWork.Users.IsUsernameUniqueAsync(userDto.Username))
                    return ServiceResult<UserDto>.Failure("Username already exists");

                if (!await _unitOfWork.Users.IsEmailUniqueAsync(userDto.Email))
                    return ServiceResult<UserDto>.Failure("Email already exists");

                // Map and create user
                var user = _mapper.Map<User>(userDto);
                user.PasswordHash = HashPassword(userDto.Password);
                user.IsActive = true;
                user.CreatedDate = DateTime.Now;
                user.CreatedBy = "Admin"; // This would come from the logged-in user in production

                var createdUser = await _unitOfWork.Users.AddAsync(user);
                await _unitOfWork.SaveChangesAsync();

                var result = _mapper.Map<UserDto>(createdUser);
                return ServiceResult<UserDto>.Success(result, "User created successfully");
            }
            catch (Exception ex)
            {
                return ServiceResult<UserDto>.Failure($"Error creating user: {ex.Message}");
            }
        }

        public async Task<ServiceResult<UserDto>> UpdateUserAsync(UpdateUserDto userDto)
        {
            try
            {
                var existingUser = await _unitOfWork.Users.GetByIdAsync(userDto.Id);
                if (existingUser == null)
                    return ServiceResult<UserDto>.Failure("User not found");

                // Check uniqueness excluding current user
                if (!await _unitOfWork.Users.IsUsernameUniqueAsync(userDto.Username, userDto.Id))
                    return ServiceResult<UserDto>.Failure("Username already exists");

                if (!await _unitOfWork.Users.IsEmailUniqueAsync(userDto.Email, userDto.Id))
                    return ServiceResult<UserDto>.Failure("Email already exists");

                // Update properties
                existingUser.Username = userDto.Username;
                existingUser.Email = userDto.Email;
                existingUser.FullName = userDto.FullName;
                existingUser.EmployeeId = userDto.EmployeeId;
                existingUser.Role = userDto.Role;
                existingUser.IsActive = userDto.IsActive;
                existingUser.ModifiedDate = DateTime.Now;
                existingUser.ModifiedBy = "Admin"; // Would come from logged-in user

                await _unitOfWork.Users.UpdateAsync(existingUser);
                await _unitOfWork.SaveChangesAsync();

                var result = _mapper.Map<UserDto>(existingUser);
                return ServiceResult<UserDto>.Success(result, "User updated successfully");
            }
            catch (Exception ex)
            {
                return ServiceResult<UserDto>.Failure($"Error updating user: {ex.Message}");
            }
        }

        public async Task<ServiceResult> DeleteUserAsync(int id)
        {
            try
            {
                var user = await _unitOfWork.Users.GetByIdAsync(id);
                if (user == null)
                    return ServiceResult.Failure("User not found");

                // Don't allow deleting the last admin
                if (user.Role == "Admin")
                {
                    var adminUsers = await _unitOfWork.Users.GetByRoleAsync("Admin");
                    if (adminUsers.Count() <= 1)
                        return ServiceResult.Failure("Cannot delete the last admin user");
                }

                await _unitOfWork.Users.DeleteAsync(id);
                await _unitOfWork.SaveChangesAsync();

                return ServiceResult.Success("User deleted successfully");
            }
            catch (Exception ex)
            {
                return ServiceResult.Failure($"Error deleting user: {ex.Message}");
            }
        }

        public async Task<ServiceResult> ChangePasswordAsync(ChangePasswordDto changePasswordDto)
        {
            try
            {
                var user = await _unitOfWork.Users.GetByIdAsync(changePasswordDto.UserId);
                if (user == null)
                    return ServiceResult.Failure("User not found");

                // Verify current password
                if (!VerifyPassword(changePasswordDto.CurrentPassword, user.PasswordHash))
                    return ServiceResult.Failure("Current password is incorrect");

                // Update password
                user.PasswordHash = HashPassword(changePasswordDto.NewPassword);
                user.ModifiedDate = DateTime.Now;
                user.ModifiedBy = user.Username;

                await _unitOfWork.Users.UpdateAsync(user);
                await _unitOfWork.SaveChangesAsync();

                return ServiceResult.Success("Password changed successfully");
            }
            catch (Exception ex)
            {
                return ServiceResult.Failure($"Error changing password: {ex.Message}");
            }
        }

        public async Task<ServiceResult> ActivateUserAsync(int id)
        {
            try
            {
                var user = await _unitOfWork.Users.GetByIdAsync(id);
                if (user == null)
                    return ServiceResult.Failure("User not found");

                user.IsActive = true;
                user.ModifiedDate = DateTime.Now;

                await _unitOfWork.Users.UpdateAsync(user);
                await _unitOfWork.SaveChangesAsync();

                return ServiceResult.Success("User activated successfully");
            }
            catch (Exception ex)
            {
                return ServiceResult.Failure($"Error activating user: {ex.Message}");
            }
        }

        public async Task<ServiceResult> DeactivateUserAsync(int id)
        {
            try
            {
                var user = await _unitOfWork.Users.GetByIdAsync(id);
                if (user == null)
                    return ServiceResult.Failure("User not found");

                // Don't allow deactivating the last admin
                if (user.Role == "Admin")
                {
                    var adminUsers = await _unitOfWork.Users.GetByRoleAsync("Admin");
                    var activeAdmins = adminUsers.Where(u => u.IsActive);
                    if (activeAdmins.Count() <= 1)
                        return ServiceResult.Failure("Cannot deactivate the last active admin user");
                }

                user.IsActive = false;
                user.ModifiedDate = DateTime.Now;

                await _unitOfWork.Users.UpdateAsync(user);
                await _unitOfWork.SaveChangesAsync();

                return ServiceResult.Success("User deactivated successfully");
            }
            catch (Exception ex)
            {
                return ServiceResult.Failure($"Error deactivating user: {ex.Message}");
            }
        }

        public Task LogoutAsync()
        {
            return Task.CompletedTask;
        }

        // Private helper methods for password operations
        private static string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var hashedBytes = sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hashedBytes);
        }

        private static bool VerifyPassword(string password, string passwordHash)
        {
            var hashOfInput = HashPassword(password);
            return hashOfInput == passwordHash;
        }
    }
}