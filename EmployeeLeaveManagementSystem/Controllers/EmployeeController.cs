using EmployeeLeaveManagementSystem.Application.DTOs;
using EmployeeLeaveManagementSystem.Application.Interfaces;
using EmployeeLeaveManagementSystem.Web.Controllers;
using EmployeeLeaveManagementSystem.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EmployeeLeaveManagementSystem.Web.Controllers
{
    [Authorize(Policy = "AdminOnly")]
    public class EmployeeController : BaseController
    {
        private readonly IEmployeeService _employeeService;

        public EmployeeController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        // GET: Employee
        public async Task<IActionResult> Index()
        {
            var result = await _employeeService.GetAllEmployeesAsync();

            if (result.IsSuccess)
                return View(result.Data);

            SetErrorMessage(result.Message);
            return View(new List<EmployeeDto>());
        }

        // GET: Employee/Create
        public IActionResult Create()
        {
            return View(new EmployeeViewModel());
        }

        // POST: Employee/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EmployeeViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return View(viewModel);

            var createDto = new CreateEmployeeDto
            {
                EmployeeCode = viewModel.EmployeeCode,
                EmployeeName = viewModel.EmployeeName,
                Department = viewModel.Department,
                Email = viewModel.Email,
                PhoneNumber = viewModel.PhoneNumber,
                IsManager = viewModel.IsManager
            };

            var result = await _employeeService.CreateEmployeeAsync(createDto);

            if (result.IsSuccess)
            {
                SetSuccessMessage(result.Message);
                return RedirectToAction(nameof(Index));
            }

            foreach (var error in result.Errors)
                ModelState.AddModelError("", error);

            return View(viewModel);
        }

        // GET: Employee/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var result = await _employeeService.GetEmployeeByIdAsync(id);

            if (!result.IsSuccess)
            {
                SetErrorMessage(result.Message);
                return RedirectToAction(nameof(Index));
            }

            var employee = result.Data!;
            var viewModel = new EmployeeViewModel
            {
                Id = employee.Id,
                EmployeeCode = employee.EmployeeCode,
                EmployeeName = employee.EmployeeName,
                Department = employee.Department,
                Email = employee.Email,
                PhoneNumber = employee.PhoneNumber,
                IsManager = employee.IsManager
            };

            return View(viewModel);
        }

        // POST: Employee/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EmployeeViewModel viewModel)
        {
            if (id != viewModel.Id)
                return NotFound();

            if (!ModelState.IsValid)
                return View(viewModel);

            var updateDto = new UpdateEmployeeDto
            {
                Id = viewModel.Id,
                EmployeeCode = viewModel.EmployeeCode,
                EmployeeName = viewModel.EmployeeName,
                Department = viewModel.Department,
                Email = viewModel.Email,
                PhoneNumber = viewModel.PhoneNumber,
                IsManager = viewModel.IsManager
            };

            var result = await _employeeService.UpdateEmployeeAsync(updateDto);

            if (result.IsSuccess)
            {
                SetSuccessMessage(result.Message);
                return RedirectToAction(nameof(Index));
            }

            foreach (var error in result.Errors)
                ModelState.AddModelError("", error);

            return View(viewModel);
        }

        // POST: Employee/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _employeeService.DeleteEmployeeAsync(id);

            if (result.IsSuccess)
                SetSuccessMessage(result.Message);
            else
                SetErrorMessage(result.Message);

            return RedirectToAction(nameof(Index));
        }
    }
}