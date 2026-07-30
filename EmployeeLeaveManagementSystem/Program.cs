using Microsoft.AspNetCore.Authentication.Cookies;
using EmployeeLeaveManagementSystem.Application;
using EmployeeLeaveManagementSystem.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add MVC services
builder.Services.AddControllersWithViews();

// Add Application Layer (no HttpContext dependency issues)
builder.Services.AddApplication();

// Add Infrastructure Layer
builder.Services.AddInfrastructure(builder.Configuration);

// Add Authentication
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    });

// Add Authorization with policies
builder.Services.AddAuthorization(options =>
{
    // Admin only policies
    options.AddPolicy("AdminOnly", policy =>
        policy.RequireRole("Admin"));

    // Manager or Admin policies
    options.AddPolicy("ManagerOrAdmin", policy =>
        policy.RequireRole("Manager", "Admin"));

    // Manager only policies
    options.AddPolicy("ManagerOnly", policy =>
        policy.RequireRole("Manager"));

    // Employee only policies
    options.AddPolicy("EmployeeOnly", policy =>
        policy.RequireRole("Employee"));

    // All authenticated users
    options.AddPolicy("AllUsers", policy =>
        policy.RequireAuthenticatedUser());
});

var app = builder.Build();

// Configure pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();