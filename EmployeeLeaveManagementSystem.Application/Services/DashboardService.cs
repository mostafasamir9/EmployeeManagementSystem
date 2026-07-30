using AutoMapper;
using EmployeeLeaveManagementSystem.Application.Common;
using EmployeeLeaveManagementSystem.Application.DTOs;
using EmployeeLeaveManagementSystem.Application.Interfaces;
using EmployeeLeaveManagementSystem.Domain.Enums;
using EmployeeLeaveManagementSystem.Domain.Interfaces;

namespace EmployeeLeaveManagementSystem.Application.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public DashboardService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<ServiceResult<DashboardDto>> GetDashboardDataAsync()
        {
            try
            {
                var dashboard = new DashboardDto
                {
                    TotalEmployees = await _unitOfWork.Employees.GetTotalCountAsync(),
                    TotalLeaveRequests = await _unitOfWork.LeaveRequests.GetTotalCountAsync(),
                    PendingRequests = await _unitOfWork.LeaveRequests.GetCountByStatusAsync(LeaveStatus.Pending),
                    ApprovedRequests = await _unitOfWork.LeaveRequests.GetCountByStatusAsync(LeaveStatus.Approved),
                    RejectedRequests = await _unitOfWork.LeaveRequests.GetCountByStatusAsync(LeaveStatus.Rejected)
                };

                // Get recent requests
                var recentRequests = await _unitOfWork.LeaveRequests.GetAllAsync();
                dashboard.RecentRequests = _mapper.Map<List<LeaveRequestDto>>(
                    recentRequests.OrderByDescending(r => r.RequestDate).Take(5));

                // Get recent employees
                var recentEmployees = await _unitOfWork.Employees.GetAllAsync();
                dashboard.RecentEmployees = _mapper.Map<List<EmployeeDto>>(
                    recentEmployees.OrderByDescending(e => e.CreatedDate).Take(5));

                return ServiceResult<DashboardDto>.Success(dashboard);
            }
            catch (Exception ex)
            {
                return ServiceResult<DashboardDto>.Failure($"Error retrieving dashboard data: {ex.Message}");
            }
        }
    }
}