using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using EmployeeLeaveManagementSystem.Application.Interfaces;
using EmployeeLeaveManagementSystem.Web.Models;

namespace EmployeeLeaveManagementSystem.Web.Controllers
{
    [Authorize] // All authenticated users can access dashboard
    public class HomeController : BaseController
    {
        private readonly IDashboardService _dashboardService;
        private readonly ILogger<HomeController> _logger;

        public HomeController(IDashboardService dashboardService, ILogger<HomeController> logger)
        {
            _dashboardService = dashboardService;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var result = await _dashboardService.GetDashboardDataAsync();

                if (result.IsSuccess && result.Data != null)
                    return View(result.Data);

                SetErrorMessage(result.Message ?? "Unable to load dashboard data");
                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading dashboard");
                SetErrorMessage("An error occurred while loading the dashboard");
                return View();
            }
        }

        [AllowAnonymous]
        public IActionResult Privacy()
        {
            return View();
        }

        [AllowAnonymous]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            var errorViewModel = new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            };
            return View(errorViewModel);
        }
    }
}