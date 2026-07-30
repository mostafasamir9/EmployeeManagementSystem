using EmployeeLeaveManagementSystem.Application.DTOs;
using EmployeeLeaveManagementSystem.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeLeaveManagementSystem.Web.Controllers
{
    [Authorize(Policy = "AdminOnly")]
    public class LeaveTypeController : BaseController
    {
        private readonly ILeaveTypeService _leaveTypeService;

        public LeaveTypeController(ILeaveTypeService leaveTypeService)
        {
            _leaveTypeService = leaveTypeService;
        }

        // GET: LeaveType
        public async Task<IActionResult> Index()
        {
            var result = await _leaveTypeService.GetAllLeaveTypesAsync();

            if (result.IsSuccess)
                return View(result.Data);

            SetErrorMessage(result.Message);
            return View(new List<LeaveTypeDto>());
        }

        // GET: LeaveType/Create
        public IActionResult Create()
        {
            return View(new CreateLeaveTypeDto());
        }

        // POST: LeaveType/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateLeaveTypeDto leaveTypeDto)
        {
            if (!ModelState.IsValid)
                return View(leaveTypeDto);

            var result = await _leaveTypeService.CreateLeaveTypeAsync(leaveTypeDto);

            if (result.IsSuccess)
            {
                SetSuccessMessage(result.Message);
                return RedirectToAction(nameof(Index));
            }

            foreach (var error in result.Errors)
                ModelState.AddModelError("", error);

            return View(leaveTypeDto);
        }

        // GET: LeaveType/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var result = await _leaveTypeService.GetLeaveTypeByIdAsync(id);

            if (!result.IsSuccess)
            {
                SetErrorMessage(result.Message);
                return RedirectToAction(nameof(Index));
            }

            var leaveType = result.Data!;
            var updateDto = new UpdateLeaveTypeDto
            {
                Id = leaveType.Id,
                Name = leaveType.Name,
                MaximumDaysAllowed = leaveType.MaximumDaysAllowed,
                Description = leaveType.Description,
                IsActive = leaveType.IsActive
            };

            return View(updateDto);
        }

        // POST: LeaveType/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdateLeaveTypeDto leaveTypeDto)
        {
            if (id != leaveTypeDto.Id)
                return NotFound();

            if (!ModelState.IsValid)
                return View(leaveTypeDto);

            var result = await _leaveTypeService.UpdateLeaveTypeAsync(leaveTypeDto);

            if (result.IsSuccess)
            {
                SetSuccessMessage(result.Message);
                return RedirectToAction(nameof(Index));
            }

            foreach (var error in result.Errors)
                ModelState.AddModelError("", error);

            return View(leaveTypeDto);
        }

        // POST: LeaveType/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _leaveTypeService.DeleteLeaveTypeAsync(id);

            if (result.IsSuccess)
                SetSuccessMessage(result.Message);
            else
                SetErrorMessage(result.Message);

            return RedirectToAction(nameof(Index));
        }
    }
}