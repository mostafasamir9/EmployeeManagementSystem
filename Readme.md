# Employee Leave Management System

A comprehensive ASP.NET Core MVC application for managing employee leave requests, approvals, and user management with role-based access control.

## 🏗 Architecture

The application follows **Clean Architecture** principles with four layers:

```
EmployeeLeaveManagementSystem/
├── EmployeeLeaveManagementSystem.Domain/          # Entities, Enums, Interfaces
├── EmployeeLeaveManagementSystem.Application/     # DTOs, Services, Validators
├── EmployeeLeaveManagementSystem.Infrastructure/  # DbContext, Repositories, Configurations
└── EmployeeLeaveManagementSystem.Web/             # Controllers, Views, ViewModels
```

### Layer Dependencies
- **Domain**: No dependencies
- **Application**: Depends on Domain
- **Infrastructure**: Depends on Application & Domain
- **Web**: Depends on Application & Infrastructure

## 📦 Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Visual Studio 2022](https://visualstudio.microsoft.com/vs/) (Community/Professional/Enterprise)
- [SQL Server LocalDB](https://learn.microsoft.com/en-us/sql/database-engine/configure-windows/sql-server-express-localdb) (included with Visual Studio)
- [Git](https://git-scm.com/downloads) (optional)

## 🚀 Installation

### Step 1: Clone the Repository

```bash
git clone https://github.com/mostafasamir9/EmployeeLeaveManagementSystem
cd EmployeeLeaveManagementSystem
```

### Step 2: Restore NuGet Packages

```bash
dotnet restore
```

Or in Visual Studio:
- Right-click on Solution → Restore NuGet Packages

### Step 3: Build the Solution

```bash
dotnet build
```

Or in Visual Studio:
- Build → Build Solution (Ctrl+Shift+B)

## 💾 Database Setup

### Option 1: Using Package Manager Console (Visual Studio)

1. Open **Package Manager Console** (Tools → NuGet Package Manager → Package Manager Console)

2. Set **Default project** to `EmployeeLeaveManagementSystem.Infrastructure`

3. Set **Startup project** to `EmployeeLeaveManagementSystem.Web` (right-click in Solution Explorer → Set as Startup Project)

4. Run the following commands:

```powershell
# Create/update database
Update-Database
```

### Option 2: Using .NET CLI

```bash
# Navigate to solution directory
cd EmployeeLeaveManagementSystem

# Update database
dotnet ef database update --project src/EmployeeLeaveManagementSystem.Infrastructure --startup-project src/EmployeeLeaveManagementSystem.Web
```

## ▶ Running the Application

### Using Visual Studio
1. Set `EmployeeLeaveManagementSystem.Web` as the **Startup Project**
2. Press **F5** to run with debugging
3. Press **Ctrl+F5** to run without debugging

### Using .NET CLI
```bash
cd src/EmployeeLeaveManagementSystem.Web
dotnet run
```

### Access the Application
- Open browser and navigate to: `https://localhost:7257` or `http://localhost:5257`
- The port may vary based on your `launchSettings.json`


## 🔧 Configuration

### Connection String

Update the connection string in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=EmployeeLeaveManagementDB;Trusted_Connection=True;MultipleActiveResultSets=true"
  }
}
```

## ❗ Troubleshooting

### Database Connection Issues

**Error:** `Cannot connect to database`
- Ensure SQL Server LocalDB is running
- Check connection string in `appsettings.json`
- Try running Visual Studio as Administrator

### Migration Issues

**Error:** `Unable to create DbContext`
1. Delete the `Migrations` folder
2. Clean solution: `dotnet clean`
3. Rebuild: `dotnet build`
4. Run migration commands again

### Login Issues

**Error:** `Invalid username or password`
- Delete the database and let it recreate
- Ensure `DbInitializer` is called in `Program.cs`
- Default password: `admin123`

### Build Errors

```bash
# Clean and rebuild
dotnet clean
dotnet restore
dotnet build

# Clear NuGet cache
dotnet nuget locals all --clear
```

## Usage

### Login with admin account admin / admin123
### Make employees then users and connect users with employees in admin panel

## 📄 License

This project is created for educational purposes.


---

**Happy Coding! 🚀**
