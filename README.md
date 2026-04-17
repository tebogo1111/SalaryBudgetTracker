# SalaryBudgetTracker

A modern personal finance and salary tracking application.

---

## 1. Project Overview

**SalaryBudgetTracker** is a personal finance and salary tracking app that helps users:
- Capture gross salary
- Capture payslip deductions (tax, UIF, pension, medical aid, etc.)
- Calculate net salary
- Record monthly household expenses
- Record debit orders
- Set and track savings goals
- View remaining balance and dashboard summaries

---

## 2. Author

**Tebogo Kraai**  
Full Stack Developer 

---

## 3. Solution Architecture

This solution is organized into multiple projects for clean separation of concerns:

- **SalaryBudgetTracker.Api**: ASP.NET Core Web API for authentication, finance endpoints, and dashboard data.
- **SalaryBudgetTracker.Application**: Application logic, DTOs, interfaces, and service contracts. No direct data access.
- **SalaryBudgetTracker.Blazor**: Blazor Server frontend for all user interaction and dashboard UI.
- **SalaryBudgetTracker.Domain**: Core domain entities and enums.
- **SalaryBudgetTracker.Infrastructure**: Data access, EF Core, Identity, and service implementations.
- **SalaryBudgetTracker.Shared**: Shared response models and types.

---

## 4. Folder Structure

- **Api/Controllers**: All API endpoints (Auth, SalaryEntries, Expenses, DebitOrders, SavingsGoals, Dashboard, Health)
- **Api/Configuration**: API-specific configuration
- **Application/DTOs**: Data transfer objects for all features
- **Application/Interfaces**: Service and data provider interfaces
- **Application/Services**: Application service implementations (no direct data access)
- **Domain/Entities**: Core business entities (ApplicationUser, SalaryEntry, etc.)
- **Domain/Enums**: Enum types for deductions, expenses, etc.
- **Infrastructure/Persistence/Context**: EF Core DbContext and design-time factory
- **Infrastructure/Persistence/Configurations**: EntityTypeConfigurations for EF Core
- **Infrastructure/Persistence/Migrations**: EF Core migration files
- **Shared/Responses**: Shared API response models
- **Blazor/Pages**: All Blazor UI pages (login, register, dashboard, etc.)
- **Blazor/Services**: API client services for Blazor
- **Blazor/Shared**: Shared Blazor components and layouts
- **Blazor/wwwroot**: Static files, CSS, and assets

---

## 5. Database Layer

- Uses **SQL Server** as the database engine
- **Entity Framework Core** for ORM and migrations
- **ASP.NET Core Identity** for user management
- **ApplicationDbContext** is the main DbContext
- Database name: `SalaryBudgetTrackerDbV2` (see `appsettings.json`)
- Database schema created and updated via EF Core migrations

---

## 6. Database Tables

- **AspNetUsers**: Registered users (ApplicationUser)
- **AspNetRoles**: User roles
- **AspNetUserClaims**: Claims for users
- **AspNetUserLogins**: External login providers
- **AspNetUserRoles**: User-role mapping
- **AspNetUserTokens**: User tokens
- **SalaryEntries**: User salary records
- **PayslipDeductions**: Deductions linked to salary entries
- **Expenses**: User expenses
- **DebitOrders**: User debit orders
- **SavingsGoals**: User savings goals
- **MonthlyBudgetSummaries**: Calculated monthly summaries

---

## 7. Domain Model Summary

- **ApplicationUser**: Inherits from IdentityUser, adds FirstName/LastName
- **SalaryEntry**: Gross salary, deductions, net salary, user, month/year
- **PayslipDeduction**: Deduction type, description, amount, linked to SalaryEntry
- **Expense**: Name, category, amount, fixed/variable, user, month/year
- **DebitOrder**: Name, amount, day of month, active status, user
- **SavingsGoal**: Target and actual saved amount, user, month/year
- **MonthlyBudgetSummary**: Aggregated monthly finance data for dashboard

---

## 8. API Overview

Main API areas and endpoints:

- **Auth**
  - `POST /api/auth/register` — Register a new user
  - `POST /api/auth/login` — Login and receive auth response
- **SalaryEntries**
  - `POST /api/salaryentries` — Create salary entry
  - `GET /api/salaryentries/{year}/{month}` — Get salary entry for period
- **Expenses**
  - `POST /api/expenses` — Create expense
  - `GET /api/expenses/{year}/{month}` — Get expenses for period
- **DebitOrders**
  - `POST /api/debitorders` — Create debit order
  - `GET /api/debitorders` — Get all debit orders
- **SavingsGoals**
  - `POST /api/savingsgoals` — Create savings goal
  - `GET /api/savingsgoals/{year}/{month}` — Get savings goal for period
- **Dashboard**
  - `GET /api/dashboard/{year}/{month}` — Get dashboard summary for period
- **Health**
  - `GET /api/health` — Health check

All finance endpoints require authentication.

---

## 9. Frontend Overview

The Blazor Server app provides the UI for:
- Login and registration
- Dashboard summary
- Salary entry
- Expenses
- Debit orders
- Savings goals

All API calls are made via typed API client services using a shared HttpClient.

---

## 10. .NET and Tooling

- **API / Domain / Application / Infrastructure / Shared**: .NET 10 (net10.0)
- **Blazor**: .NET 6 (net6.0)
- **Visual Studio 2026** and **dotnet CLI** for development
- **SQL Server** for database
- **Entity Framework Core** for ORM and migrations
- **ASP.NET Core Identity** for authentication

---

## 11. How to Run the Backend

```sh
# Build the solution
 dotnet build

# Run the API backend
 dotnet run --project SalaryBudgetTracker.Api
```

- The API will be available at the URL shown in the console (e.g. http://localhost:5081)
- Swagger UI: `http://localhost:5081/swagger` (if enabled)

---

## 12. How to Run the Frontend

```sh
# Run the Blazor frontend
 dotnet run --project SalaryBudgetTracker.Blazor
```

- The Blazor app will be available at the URL shown in the console (e.g. http://localhost:5123)

---

## 13. How to Apply Migrations / Update Database

```sh
# Remove last migration (if needed)
dotnet ef migrations remove --project SalaryBudgetTracker.Infrastructure --startup-project SalaryBudgetTracker.Api

# Add a new migration
 dotnet ef migrations add InitialCreate --project SalaryBudgetTracker.Infrastructure --startup-project SalaryBudgetTracker.Api --output-dir Persistence/Migrations

# Update the database
 dotnet ef database update --project SalaryBudgetTracker.Infrastructure --startup-project SalaryBudgetTracker.Api
```

---

## 14. Current Notes / Known Warnings

- The Blazor project currently targets `net6.0` (upgrade to .NET 8 recommended for long-term support)
- If present, the Microsoft.AspNetCore.Identity package in the API may be unnecessary (Identity is handled in Infrastructure)
- If present, the System.Security.Cryptography.Xml package may have known vulnerabilities (check for updates)
- These are warnings, not blockers

---

## 15. Future Improvements

- Stronger authentication UX (JWT, refresh tokens, etc.)
- Improved dashboard visuals and charts
- Better validation and error handling
- Richer CRUD flows for all finance entities
- Reporting and export features
- Responsive UI polish and mobile support

---

## 16. License

This project is for educational and demonstration purposes.
