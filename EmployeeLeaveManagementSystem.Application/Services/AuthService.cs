using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using System.Security.Cryptography;
using EmployeeLeaveManagementSystem.Application.Interfaces;

namespace EmployeeLeaveManagementSystem.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IHttpContextAccessor? _httpContextAccessor;

        // Constructor with optional IHttpContextAccessor for design-time compatibility
        public AuthService(IHttpContextAccessor? httpContextAccessor = null)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        // Password hashing - No HttpContext needed
        public string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var hashedBytes = sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hashedBytes);
        }

        // Password verification - No HttpContext needed
        public bool VerifyPassword(string password, string passwordHash)
        {
            var hashOfInput = HashPassword(password);
            return hashOfInput == passwordHash;
        }

        // Create claims - No HttpContext needed
        public ClaimsPrincipal CreateClaimsPrincipal(int userId, string username, string role)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
                new Claim(ClaimTypes.Name, username),
                new Claim(ClaimTypes.Role, role)
            };

            var identity = new ClaimsIdentity(claims, "Cookies");
            return new ClaimsPrincipal(identity);
        }

        // All HttpContext-dependent methods with null checks
        public bool IsAuthenticated()
        {
            return _httpContextAccessor?.HttpContext?.User?.Identity?.IsAuthenticated ?? false;
        }

        public int GetCurrentUserId()
        {
            if (_httpContextAccessor?.HttpContext == null)
                return 0;

            var claim = _httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier);
            return claim != null && int.TryParse(claim.Value, out var userId) ? userId : 0;
        }

        public string GetCurrentUsername()
        {
            if (_httpContextAccessor?.HttpContext == null)
                return string.Empty;

            return _httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.Name)?.Value ?? string.Empty;
        }

        public string GetCurrentUserRole()
        {
            if (_httpContextAccessor?.HttpContext == null)
                return string.Empty;

            return _httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
        }

        public bool IsInRole(string role)
        {
            if (_httpContextAccessor?.HttpContext == null)
                return false;

            return _httpContextAccessor.HttpContext.User.IsInRole(role);
        }

        public bool IsAdmin()
        {
            return IsInRole("Admin");
        }

        public bool IsManager()
        {
            return IsInRole("Manager") || IsInRole("Admin");
        }
    }
}