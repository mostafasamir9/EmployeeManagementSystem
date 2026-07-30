using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using EmployeeLeaveManagementSystem.Application.DTOs;
using EmployeeLeaveManagementSystem.Application.Interfaces;

namespace EmployeeLeaveManagementSystem.Web.Controllers
{
    [Authorize(Policy = "AdminOnly")] // Only Admin can manage users
    public class UserController : BaseController
    {
        private readonly IUserService _userService;
        private readonly IEmployeeService _employeeService;

        public UserController(IUserService userService, IEmployeeService employeeService)
        {
            _userService = userService;
            _employeeService = employeeService;
        }

        // GET: User
        public async Task<IActionResult> Index()
        {
            var result = await _userService.GetAllUsersAsync();
            if (result.IsSuccess)
                return View(result.Data);

            SetErrorMessage(result.Message);
            return View(new List<UserDto>());
        }

        // GET: User/Create
        public async Task<IActionResult> Create()
        {
            await PopulateEmployeesDropdown();
            return View(new CreateUserDto());
        }

        // POST: User/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateUserDto model)
        {
            if (!ModelState.IsValid)
            {
                await PopulateEmployeesDropdown();
                return View(model);
            }

            var result = await _userService.CreateUserAsync(model);

            if (result.IsSuccess)
            {
                SetSuccessMessage(result.Message);
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", result.Message);
            await PopulateEmployeesDropdown();
            return View(model);
        }

        // GET: User/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var result = await _userService.GetUserByIdAsync(id);
            if (!result.IsSuccess)
            {
                SetErrorMessage(result.Message);
                return RedirectToAction(nameof(Index));
            }

            await PopulateEmployeesDropdown();
            var updateDto = new UpdateUserDto
            {
                Id = result.Data!.Id,
                Username = result.Data.Username,
                Email = result.Data.Email,
                FullName = result.Data.FullName,
                EmployeeId = result.Data.EmployeeId,
                Role = result.Data.Role,
                IsActive = result.Data.IsActive
            };

            return View(updateDto);
        }

        // POST: User/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdateUserDto model)
        {
            if (id != model.Id)
                return NotFound();

            if (!ModelState.IsValid)
            {
                await PopulateEmployeesDropdown();
                return View(model);
            }

            var result = await _userService.UpdateUserAsync(model);

            if (result.IsSuccess)
            {
                SetSuccessMessage(result.Message);
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", result.Message);
            await PopulateEmployeesDropdown();
            return View(model);
        }

        // POST: User/Activate/5
        [HttpPost]
        public async Task<IActionResult> Activate(int id)
        {
            var result = await _userService.ActivateUserAsync(id);
            if (result.IsSuccess)
                SetSuccessMessage(result.Message);
            else
                SetErrorMessage(result.Message);

            return RedirectToAction(nameof(Index));
        }

        // POST: User/Deactivate/5
        [HttpPost]
        public async Task<IActionResult> Deactivate(int id)
        {
            var result = await _userService.DeactivateUserAsync(id);
            if (result.IsSuccess)
                SetSuccessMessage(result.Message);
            else
                SetErrorMessage(result.Message);

            return RedirectToAction(nameof(Index));
        }

        // POST: User/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _userService.DeleteUserAsync(id);
            if (result.IsSuccess)
                SetSuccessMessage(result.Message);
            else
                SetErrorMessage(result.Message);

            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateEmployeesDropdown()
        {
            var employees = await _employeeService.GetAllEmployeesAsync();
            if (employees.IsSuccess)
            {
                ViewBag.Employees = new SelectList(employees.Data, "Id", "EmployeeName");
            }
        }
    }
}