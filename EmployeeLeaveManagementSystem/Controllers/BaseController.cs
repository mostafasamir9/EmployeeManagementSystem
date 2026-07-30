using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace EmployeeLeaveManagementSystem.Web.Controllers
{
    [Authorize] // All controllers require authentication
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

        // Helper methods for role checking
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
            return claim != null ? int.Parse(claim.Value) : 0;
        }

        protected string GetCurrentUserRole()
        {
            return User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
        }
    }
}