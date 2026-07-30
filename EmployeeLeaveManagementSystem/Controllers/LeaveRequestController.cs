using EmployeeLeaveManagementSystem.Application.DTOs;
using EmployeeLeaveManagementSystem.Application.Interfaces;
using EmployeeLeaveManagementSystem.Domain.Enums;
using EmployeeLeaveManagementSystem.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EmployeeLeaveManagementSystem.Web.Controllers
{
    [Authorize] // All authenticated users can access basic leave request features
    public class LeaveRequestController : BaseController
    {
        private readonly ILeaveRequestService _leaveRequestService;
        private readonly IEmployeeService _employeeService;
        private readonly ILeaveTypeService _leaveTypeService;

        public LeaveRequestController(
            ILeaveRequestService leaveRequestService,
            IEmployeeService employeeService,
            ILeaveTypeService leaveTypeService)
        {
            _leaveRequestService = leaveRequestService;
            _employeeService = employeeService;
            _leaveTypeService = leaveTypeService;
        }

        // POST: LeaveRequest/Filter (AJAX)
        [HttpPost]
        public async Task<IActionResult> Filter(string statusFilter, int? employeeFilter, int? leaveTypeFilter, string startDate, string endDate)
        {
            var result = await _leaveRequestService.GetAllLeaveRequestsAsync();
            var leaveRequests = result.IsSuccess ? result.Data!.ToList() : new List<LeaveRequestDto>();

            // Apply filters
            if (!string.IsNullOrEmpty(statusFilter) && Enum.TryParse<LeaveStatus>(statusFilter, out var status))
            {
                leaveRequests = leaveRequests.Where(l => l.Status == status).ToList();
            }

            if (employeeFilter.HasValue && employeeFilter.Value > 0)
            {
                leaveRequests = leaveRequests.Where(l => l.EmployeeId == employeeFilter.Value).ToList();
            }

            if (leaveTypeFilter.HasValue && leaveTypeFilter.Value > 0)
            {
                leaveRequests = leaveRequests.Where(l => l.LeaveTypeId == leaveTypeFilter.Value).ToList();
            }

            if (DateTime.TryParse(startDate, out var parsedStartDate))
            {
                leaveRequests = leaveRequests.Where(l => l.StartDate >= parsedStartDate).ToList();
            }

            if (DateTime.TryParse(endDate, out var parsedEndDate))
            {
                leaveRequests = leaveRequests.Where(l => l.EndDate <= parsedEndDate).ToList();
            }

            return PartialView("_LeaveRequestList", leaveRequests);
        }

        private async Task PopulateFilterDropdowns()
        {
            var employees = await _employeeService.GetAllEmployeesAsync();
            if (employees.IsSuccess)
            {
                ViewBag.Employees = new SelectList(employees.Data, "Id", "EmployeeName");
            }

            var leaveTypes = await _leaveTypeService.GetAllLeaveTypesAsync();
            if (leaveTypes.IsSuccess)
            {
                ViewBag.LeaveTypes = new SelectList(leaveTypes.Data, "Id", "Name");
            }
        }


        public async Task<IActionResult> Details(int id)
        {
            var result = await _leaveRequestService.GetLeaveRequestByIdAsync(id);

            if (!result.IsSuccess)
            {
                SetErrorMessage(result.Message);
                return RedirectToAction(nameof(Index));
            }

            // Get leave balances for the employee
            var leaveBalances = await _leaveRequestService.GetLeaveBalancesAsync(
                result.Data!.EmployeeId,
                DateTime.Now.Year);

            ViewBag.LeaveBalances = leaveBalances.IsSuccess ? leaveBalances.Data : new List<LeaveBalanceDto>();

            return View(result.Data);
        }

        // GET: LeaveRequest/Apply - Employee selection restricted to current user
        public async Task<IActionResult> Apply()
        {
            var currentUserId = GetCurrentUserId();
            var currentUserRole = GetCurrentUserRole();

            var viewModel = new LeaveRequestViewModel();

            // Get current user's employee record
            var userResult = await _employeeService.GetEmployeeByUserIdAsync(currentUserId);

            if (userResult.IsSuccess && userResult.Data != null)
            {
                var currentEmployee = userResult.Data;

                // ALWAYS set the employee ID to current user
                viewModel.EmployeeId = currentEmployee.Id;
                viewModel.EmployeeName = currentEmployee.EmployeeName;
                viewModel.IsEmployeeRestricted = true;
            }
            else
            {
                SetErrorMessage("Employee record not found. Please contact administrator.");
                return RedirectToAction("Index");
            }

            // Admin and Manager can select any employee, Employee is restricted
            if (currentUserRole == "Admin")
            {
                viewModel.IsEmployeeRestricted = false;
                await PopulateAllEmployeesDropdown(viewModel);
            }
            else
            {
                // For employee: populate with only themselves and set as selected
                viewModel.IsEmployeeRestricted = true;
                await PopulateRestrictedEmployeeDropdown(viewModel);
            }

            await PopulateLeaveTypesDropdown(viewModel);

            return View(viewModel);
        }

        // POST: LeaveRequest/Apply
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Apply(LeaveRequestViewModel viewModel)
        {
            var currentUserId = GetCurrentUserId();
            var currentUserRole = GetCurrentUserRole();

            // ALWAYS force employee ID to current user if not admin/manager
            if (currentUserRole != "Admin" && currentUserRole != "Manager")
            {
                var userResult = await _employeeService.GetEmployeeByUserIdAsync(currentUserId);
                if (userResult.IsSuccess && userResult.Data != null)
                {
                    viewModel.EmployeeId = userResult.Data.Id;
                }
            }

            // Remove EmployeeId from ModelState validation since we're setting it programmatically
            ModelState.Remove("EmployeeId");

            if (!ModelState.IsValid)
            {
                await PopulateDropdownsForValidation(viewModel, currentUserRole);
                return View(viewModel);
            }

            var createDto = new CreateLeaveRequestDto
            {
                EmployeeId = viewModel.EmployeeId,
                LeaveTypeId = viewModel.LeaveTypeId,
                StartDate = viewModel.StartDate,
                EndDate = viewModel.EndDate,
                Reason = viewModel.Reason
            };

            var result = await _leaveRequestService.CreateLeaveRequestAsync(createDto);

            if (result.IsSuccess)
            {
                SetSuccessMessage(result.Message);
                return RedirectToAction(nameof(Index));
            }

            foreach (var error in result.Errors)
                ModelState.AddModelError("", error);

            await PopulateDropdownsForValidation(viewModel, currentUserRole);
            return View(viewModel);
        }

        // Helper Methods
        private async Task PopulateAllEmployeesDropdown(LeaveRequestViewModel viewModel)
        {
            var employeesResult = await _employeeService.GetAllEmployeesAsync();
            if (employeesResult.IsSuccess)
            {
                var employees = employeesResult.Data!.ToList();
                viewModel.Employees = new SelectList(employees, "Id", "EmployeeName", viewModel.EmployeeId);
            }
        }

        private async Task PopulateRestrictedEmployeeDropdown(LeaveRequestViewModel viewModel)
        {
            var currentUserId = GetCurrentUserId();
            var userResult = await _employeeService.GetEmployeeByUserIdAsync(currentUserId);

            if (userResult.IsSuccess && userResult.Data != null)
            {
                var employeeList = new List<EmployeeDto> { userResult.Data };
                viewModel.Employees = new SelectList(employeeList, "Id", "EmployeeName", userResult.Data.Id);
            }
        }

        private async Task PopulateLeaveTypesDropdown(LeaveRequestViewModel viewModel)
        {
            var leaveTypesResult = await _leaveTypeService.GetActiveLeaveTypesAsync();
            if (leaveTypesResult.IsSuccess)
            {
                viewModel.LeaveTypes = new SelectList(leaveTypesResult.Data!, "Id", "Name");
            }
        }

        private async Task PopulateDropdownsForValidation(LeaveRequestViewModel viewModel, string userRole)
        {
            if (userRole == "Admin" || userRole == "Manager")
            {
                await PopulateAllEmployeesDropdown(viewModel);
            }
            else
            {
                await PopulateRestrictedEmployeeDropdown(viewModel);
            }
            await PopulateLeaveTypesDropdown(viewModel);
        }

        // GET: LeaveRequest/Approvals
        [Authorize(Policy = "ManagerOrAdmin")]
        public async Task<IActionResult> Approvals()
        {
            var result = await _leaveRequestService.GetLeaveRequestsByStatusAsync(Domain.Enums.LeaveStatus.Pending);

            if (result.IsSuccess)
                return View(result.Data);

            SetErrorMessage(result.Message);
            return View(new List<LeaveRequestDto>());
        }

        // GET: LeaveRequest/Approve/5
        [Authorize(Policy = "ManagerOrAdmin")]
        public async Task<IActionResult> Approve(int id)
        {
            var result = await _leaveRequestService.GetLeaveRequestByIdAsync(id);

            if (!result.IsSuccess)
            {
                SetErrorMessage(result.Message);
                return RedirectToAction(nameof(Approvals));
            }

            var request = result.Data!;
            var viewModel = new ApproveRejectViewModel
            {
                RequestId = request.Id,
                EmployeeName = request.EmployeeName,
                LeaveTypeName = request.LeaveTypeName,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                TotalDays = request.TotalDays,
                Reason = request.Reason
            };

            return View(viewModel);
        }

        // POST: LeaveRequest/Approve/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id, ApproveRejectViewModel viewModel)
        {
            var approveDto = new ApproveLeaveRequestDto
            {
                RequestId = id,
                ManagerId = 1, // For demo purposes
                ManagerComments = viewModel.ManagerComments
            };

            var result = await _leaveRequestService.ApproveLeaveRequestAsync(approveDto);

            if (result.IsSuccess)
            {
                SetSuccessMessage(result.Message);
                return RedirectToAction(nameof(Approvals));
            }

            SetErrorMessage(result.Message);
            return RedirectToAction(nameof(Approve), new { id });
        }

        // GET: LeaveRequest/Reject/5
        [Authorize(Policy = "ManagerOrAdmin")]
        public async Task<IActionResult> Reject(int id)
        {
            var result = await _leaveRequestService.GetLeaveRequestByIdAsync(id);

            if (!result.IsSuccess)
            {
                SetErrorMessage(result.Message);
                return RedirectToAction(nameof(Approvals));
            }

            var request = result.Data!;
            var viewModel = new ApproveRejectViewModel
            {
                RequestId = request.Id,
                EmployeeName = request.EmployeeName,
                LeaveTypeName = request.LeaveTypeName,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                TotalDays = request.TotalDays,
                Reason = request.Reason
            };

            return View(viewModel);
        }

        // POST: LeaveRequest/Reject/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = "ManagerOrAdmin")]
        public async Task<IActionResult> Reject(int id, ApproveRejectViewModel viewModel)
        {
            var rejectDto = new RejectLeaveRequestDto
            {
                RequestId = id,
                ManagerId = 1, // For demo purposes
                ManagerComments = viewModel.ManagerComments
            };

            var result = await _leaveRequestService.RejectLeaveRequestAsync(rejectDto);

            if (result.IsSuccess)
            {
                SetSuccessMessage(result.Message);
                return RedirectToAction(nameof(Approvals));
            }

            SetErrorMessage(result.Message);
            return RedirectToAction(nameof(Reject), new { id });
        }

        private async Task PopulateDropdownsAsync(LeaveRequestViewModel viewModel)
        {
            var employeesResult = await _employeeService.GetAllEmployeesAsync();
            if (employeesResult.IsSuccess)
            {
                viewModel.Employees = new SelectList(employeesResult.Data!, "Id", "EmployeeName");
            }

            var leaveTypesResult = await _leaveTypeService.GetActiveLeaveTypesAsync();
            if (leaveTypesResult.IsSuccess)
            {
                viewModel.LeaveTypes = new SelectList(leaveTypesResult.Data!, "Id", "Name");
            }
        }

        // GET: LeaveRequest - Shows only current user's requests
        public async Task<IActionResult> Index()
        {
            // Get current user's employee ID
            var currentUserId = GetCurrentUserId();
            var currentUserRole = GetCurrentUserRole();

            IEnumerable<LeaveRequestDto> leaveRequests;

            // Admin and Manager can see all requests, Employee only sees their own
            if (currentUserRole == "Admin" || currentUserRole == "Manager")
            {
                var result = await _leaveRequestService.GetAllLeaveRequestsAsync();
                leaveRequests = result.IsSuccess ? result.Data! : new List<LeaveRequestDto>();
            }
            else
            {
                // Get employee by user ID
                var userResult = await _employeeService.GetEmployeeByUserIdAsync(currentUserId);
                if (userResult.IsSuccess && userResult.Data != null)
                {
                    var result = await _leaveRequestService.GetLeaveRequestsByEmployeeIdAsync(userResult.Data.Id);
                    leaveRequests = result.IsSuccess ? result.Data! : new List<LeaveRequestDto>();
                }
                else
                {
                    leaveRequests = new List<LeaveRequestDto>();
                    SetErrorMessage("Employee record not found for your account.");
                }
            }

            ViewBag.UserRole = currentUserRole;
            return View(leaveRequests);
        }

    }
}