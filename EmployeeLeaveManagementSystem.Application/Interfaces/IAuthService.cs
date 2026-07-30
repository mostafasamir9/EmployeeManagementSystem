using System.Security.Claims;

namespace EmployeeLeaveManagementSystem.Application.Interfaces
{
    public interface IAuthService
    {
        string HashPassword(string password);
        bool VerifyPassword(string password, string passwordHash);
        ClaimsPrincipal CreateClaimsPrincipal(int userId, string username, string role);
        bool IsAuthenticated();
        int GetCurrentUserId();
        string GetCurrentUsername();
        string GetCurrentUserRole();
        bool IsInRole(string role);
        bool IsAdmin();
        bool IsManager();
    }
}