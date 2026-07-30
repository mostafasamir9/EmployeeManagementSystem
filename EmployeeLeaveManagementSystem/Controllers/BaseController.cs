using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace EmployeeLeaveManagementSystem.Web.Controllers
{
    [Authorize]
    public abstract class BaseController : Controller
    {
        protected void SetSuccessMessage(string message)
        {
            TempData["SuccessMessage"] = message;
        }

        protected void SetErrorMessage(string message)
        {
            TempData["ErrorMessage"] = message;
        }

        protected IActionResult HandleError(Exception ex, string customMessage = "An error occurred")
        {
            SetErrorMessage($"{customMessage}: {ex.Message}");
            return RedirectToAction("Index");
        }

        // Helper methods for user info
        protected bool IsAdmin()
        {
            return User.IsInRole("Admin");
        }

        protected bool IsManager()
        {
            return User.IsInRole("Manager") || User.IsInRole("Admin");
        }

        protected bool IsEmployee()
        {
            return User.IsInRole("Employee");
        }

        protected int GetCurrentUserId()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (claim != null && int.TryParse(claim.Value, out var userId))
                return userId;
            return 0;
        }

        protected string GetCurrentUserRole()
        {
            return User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
        }

        protected string GetCurrentUsername()
        {
            return User.FindFirst(ClaimTypes.Name)?.Value ?? string.Empty;
        }

        protected string GetCurrentUserFullName()
        {
            return User.FindFirst("FullName")?.Value ?? string.Empty;
        }
    }
}