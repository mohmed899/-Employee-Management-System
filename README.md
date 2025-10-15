# Employee Management System - Full-Stack .NET 8 Application

A modern full-stack web application built with ASP.NET Core 8, Blazor Server, Entity Framework Core, and SQL Server. This project demonstrates clean architecture principles, JWT authentication, and comprehensive CRUD operations for employee management.



## 🚀 Technology Stack

| Layer | Technology |
|-------|-----------|
| **Backend API** | ASP.NET Core 8 Web API |
| **Frontend UI** | ASP.NET Core Blazor Server |
| **Database** | Microsoft SQL Server (LocalDB) |
| **ORM** | Entity Framework Core 8 |
| **Authentication** | JWT (JSON Web Tokens) |
| **Language** | C# 12 |

## 🏗️ Architecture & Design Patterns

The application follows **Clean Architecture** principles with clear separation of concerns:

```
├── EmployeeManagement.Domain          # Core entities and domain models
├── EmployeeManagement.Application     # Business logic, DTOs, and interfaces
├── EmployeeManagement.Infrastructure  # Data access, repositories, and services
├── EmployeeManagement.API             # REST API controllers and configuration
└── EmployeeManagement.BlazorUI        # Blazor Server UI components
```

### Design Patterns Implemented

1. **Repository Pattern** - Abstracts data access logic
2. **Unit of Work Pattern** - Manages transactions across multiple repositories
3. **Dependency Injection** - Built-in ASP.NET Core DI container
4. **Singleton Pattern** - JWT service is registered as a singleton
5. **Factory Pattern** - Used in HttpClient configuration
6. **DTO Pattern** - Data Transfer Objects for clean API contracts

## ✨ Features

### Authentication
- ✅ JWT-based authentication
- ✅ Secure token storage in browser
- ✅ Protected routes and API endpoints
- ✅ Login/logout functionality

### Employee Management
- ✅ View all employees with department and manager information
- ✅ Add new employees with salary information
- ✅ Edit existing employee details
- ✅ Delete employees
- ✅ Self-referencing manager relationships
- ✅ Department assignments

### API Features
- ✅ RESTful API design
- ✅ Comprehensive error handling
- ✅ Proper HTTP status codes (200, 201, 400, 401, 404, 500)
- ✅ Request validation
- ✅ Swagger/OpenAPI documentation
- ✅ CORS configuration

### UI Features
- ✅ Modern, responsive design with Bootstrap 5
- ✅ Modal dialogs for CRUD operations
- ✅ Loading states and error handling
- ✅ Form validation with DataAnnotations
- ✅ User-friendly interface

## 📁 Project Structure

```
EmployeeManagement/
│
├── EmployeeManagement.Domain/
│   └── Entities/
│       ├── User.cs
│       ├── Department.cs
│       ├── Employee.cs
│       └── Salary.cs
│
├── EmployeeManagement.Application/
│   ├── DTOs/
│   │   ├── LoginRequestDto.cs
│   │   ├── LoginResponseDto.cs
│   │   ├── EmployeeDto.cs
│   │   ├── CreateEmployeeDto.cs
│   │   ├── UpdateEmployeeDto.cs
│   │   ├── DepartmentDto.cs
│   │   └── SalaryDto.cs
│   ├── Interfaces/
│   │   ├── IRepository.cs
│   │   ├── IEmployeeRepository.cs
│   │   ├── IUnitOfWork.cs
│   │   ├── IAuthService.cs
│   │   ├── IJwtService.cs
│   │   ├── IEmployeeService.cs
│   │   ├── IDepartmentService.cs
│   │   └── ISalaryService.cs
│   ├── Services/
│   │   ├── EmployeeService.cs
│   │   ├── DepartmentService.cs
│   │   └── SalaryService.cs
│   └── Exceptions/
│       ├── NotFoundException.cs
│       └── ValidationException.cs
│
├── EmployeeManagement.Infrastructure/
│   ├── Data/
│   │   └── ApplicationDbContext.cs
│   ├── Repositories/
│   │   ├── Repository.cs
│   │   ├── EmployeeRepository.cs
│   │   └── UnitOfWork.cs
│   └── Services/
│       ├── JwtService.cs
│       └── AuthService.cs
│
├── EmployeeManagement.API/
│   ├── Controllers/
│   │   ├── AuthController.cs
│   │   ├── EmployeesController.cs
│   │   ├── DepartmentsController.cs
│   │   └── SalariesController.cs
│   ├── Program.cs
│   └── appsettings.json
│
└── EmployeeManagement.BlazorUI/
    ├── Components/
    │   ├── Pages/
    │   │   ├── Home.razor
    │   │   ├── Login.razor
    │   │   └── Employees.razor
    │   └── Layout/
    │       ├── MainLayout.razor
    │       └── NavMenu.razor
    ├── Models/
    │   ├── LoginRequest.cs
    │   ├── LoginResponse.cs
    │   ├── EmployeeDto.cs
    │   └── DepartmentDto.cs
    ├── Services/
    │   ├── AuthService.cs
    │   └── EmployeeService.cs
    └── Program.cs
```

## 📋 Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) or later
- [SQL Server LocalDB](https://learn.microsoft.com/en-us/sql/database-engine/configure-windows/sql-server-express-localdb) (included with Visual Studio)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) or [Visual Studio Code](https://code.visualstudio.com/)
- [Git](https://git-scm.com/) 

## 🔧 Installation & Setup

### 1. Clone or Download the Repository

```bash
git clone <repository-url>
cd EmployeeManagement
```

### 2. Restore NuGet Packages

```bash
dotnet restore
```

### 3. Update Database Connection String

The default connection string uses SQL Server LocalDB. If you want to use a different SQL Server instance, update the connection string in:

- `EmployeeManagement.API/appsettings.json`

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=EmployeeManagementDb;Trusted_Connection=true;MultipleActiveResultSets=true;TrustServerCertificate=true"
  }
}
```

### 4. Apply Database Migrations

The database has already been created during the setup, but if you need to recreate it:

```bash

dotnet ef database drop --project EmployeeManagement.Infrastructure --startup-project EmployeeManagement.API

# Apply migrations
dotnet ef database update --project EmployeeManagement.Infrastructure --startup-project EmployeeManagement.API
```

### 5. Verify Database Seeding

The database is automatically seeded with:
- **1 User**: `admin` / `password123`
- **4 Departments**: IT, HR, Finance, Marketing
- **5 Employees** with salary information

## ▶️ Running the Application

### Option 1: Run Both Projects Separately

**Terminal 1 - Start the API:**
```bash
cd EmployeeManagement.API
dotnet run
```

The API will start at: `https://localhost:7002`

**Terminal 2 - Start the Blazor UI:**
```bash
cd EmployeeManagement.BlazorUI
dotnet run
```

The UI will start at: `https://localhost:7001`

### Option 2: Run with Multiple Startup Projects (Visual Studio)

1. Right-click the solution in Solution Explorer
2. Select "Configure Startup Projects"
3. Choose "Multiple startup projects"
4. Set both `EmployeeManagement.API` and `EmployeeManagement.BlazorUI` to "Start"
5. Click OK and press F5

## 📖 API Documentation

### Swagger UI

Once the API is running, navigate to:
- **Swagger UI**: `https://localhost:7002/swagger`

### Authentication Endpoints

#### POST /api/auth/login
Authenticates a user and returns a JWT token.

**Request Body:**
```json
{
  "username": "admin",
  "password": "password123"
}
```

**Response:**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIs...",
  "username": "admin"
}
```

#### POST /api/auth/register
Registers a new user.

**Request Body:**
```json
{
  "username": "newuser",
  "password": "password123"
}
```

### Employee Endpoints (Requires Authentication)

#### GET /api/employees
Retrieves all employees with department and manager details.

#### GET /api/employees/{id}
Retrieves a single employee by ID.

#### POST /api/employees
Creates a new employee.

**Request Body:**
```json
{
  "name": "John Doe",
  "departmentId": 1,
  "managerId": null,
  "salaryAmount": 75000
}
```

#### PUT /api/employees/{id}
Updates an existing employee.

#### DELETE /api/employees/{id}
Deletes an employee.

### Department Endpoints (Requires Authentication)

#### GET /api/departments
Retrieves all departments.

### Salary Endpoints (Requires Authentication)

#### GET /api/salaries
Retrieves all salary records.

## 🗄️ Database Schema

### Tables and Relationships

```
Users
├── Id (PK)
├── Username (Unique)
└── PasswordHash

Departments
├── Id (PK)
└── Name

Employees
├── Id (PK)
├── Name
├── ManagerId (FK → Employees.Id, nullable)
└── DepartmentId (FK → Departments.Id)

Salaries
├── Id (PK)
├── EmpId (FK → Employees.Id, unique)
└── Amount (decimal)
```

### Relationships

- **Employee ↔ Department**: Many-to-One (Each employee belongs to one department)
- **Employee ↔ Employee**: One-to-Many (Self-referencing manager relationship)
- **Employee ↔ Salary**: One-to-One (Each employee has one salary record)



### Infrastructure Project
- `Microsoft.EntityFrameworkCore.SqlServer` (9.0.10)
- `Microsoft.EntityFrameworkCore.Tools` (9.0.10)
- `Microsoft.IdentityModel.Tokens` (8.14.0)
- `System.IdentityModel.Tokens.Jwt` (8.14.0)

### Application Project
- `Microsoft.Extensions.Logging.Abstractions` (9.0.10)

### Blazor UI Project
- Built-in Blazor Server packages

## 🎨 Design Patterns Applied

### 1. Repository Pattern
**Purpose**: Abstracts data access logic and provides a collection-like interface.

**Implementation**: 
- `IRepository<T>` - Generic repository interface
- `Repository<T>` - Generic repository implementation
- `IEmployeeRepository` - Employee-specific repository with additional queries

**Example**:
```csharp
public interface IRepository<T> where T : class
{
    Task<T?> GetByIdAsync(int id);
    Task<IEnumerable<T>> GetAllAsync();
    Task<T> AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(T entity);
}
```

### 2. Unit of Work Pattern
**Purpose**: Manages transactions across multiple repositories.

**Implementation**: `IUnitOfWork` and `UnitOfWork`

**Example**:
```csharp
public interface IUnitOfWork : IDisposable
{
    IEmployeeRepository Employees { get; }
    IRepository<Department> Departments { get; }
    Task<int> SaveChangesAsync();
    Task BeginTransactionAsync();
    Task CommitTransactionAsync();
}
```

### 3. Dependency Injection
**Purpose**: Loose coupling and easier testing.

**Implementation**: ASP.NET Core built-in DI container

**Example**:
```csharp
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IEmployeeService, EmployeeService>();
```

### 4. Singleton Pattern
**Purpose**: Ensure only one instance of JWT service exists.

**Implementation**:
```csharp
builder.Services.AddSingleton<IJwtService, JwtService>();
```

### 5. DTO (Data Transfer Object) Pattern
**Purpose**: Transfer data between layers without exposing domain entities.




