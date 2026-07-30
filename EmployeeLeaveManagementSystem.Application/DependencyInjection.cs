using EmployeeLeaveManagementSystem.Application.DTOs;
using EmployeeLeaveManagementSystem.Application.Interfaces;
using EmployeeLeaveManagementSystem.Application.Mappings;
using EmployeeLeaveManagementSystem.Application.Services;
using EmployeeLeaveManagementSystem.Application.Validators;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace EmployeeLeaveManagementSystem.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            // AutoMapper
            services.AddAutoMapper(typeof(MappingProfile).Assembly);

            // FluentValidation - Register each validator explicitly
            services.AddScoped<IValidator<CreateEmployeeDto>, CreateEmployeeDtoValidator>();
            services.AddScoped<IValidator<UpdateEmployeeDto>, UpdateEmployeeDtoValidator>();
            services.AddScoped<IValidator<CreateLeaveTypeDto>, CreateLeaveTypeDtoValidator>();
            services.AddScoped<IValidator<UpdateLeaveTypeDto>, UpdateLeaveTypeDtoValidator>();
            services.AddScoped<IValidator<CreateLeaveRequestDto>, CreateLeaveRequestDtoValidator>();
            services.AddScoped<IValidator<ApproveLeaveRequestDto>, ApproveLeaveRequestDtoValidator>();
            services.AddScoped<IValidator<RejectLeaveRequestDto>, RejectLeaveRequestDtoValidator>();

            // Services
            services.AddScoped<IEmployeeService, EmployeeService>();
            services.AddScoped<ILeaveTypeService, LeaveTypeService>();
            services.AddScoped<ILeaveRequestService, LeaveRequestService>();
            services.AddScoped<IDashboardService, DashboardService>();
            services.AddScoped<IUserService, UserService>();

            // AuthService - HttpContext is optional
            services.AddHttpContextAccessor();
            services.AddScoped<IAuthService, AuthService>();

            return services;
        }
    }
}