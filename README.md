# Employee Shift Management System (ASP.NET Core + EF Core)

## Overview
This is a starter project for the Employee Shift Management System built with ASP.NET Core Web API and Entity Framework Core (SQLite).

## Quick start (Windows / Linux / Mac)
1. Install [.NET 7 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/7.0).
2. Open a terminal in the project folder.
3. Restore packages: `dotnet restore`
4. Add EF tools (if not installed): `dotnet tool install --global dotnet-ef`
5. Create the database (run migrations):
   - `dotnet ef migrations add InitialCreate`
   - `dotnet ef database update`
6. Run the app:
   - `dotnet run`
7. Open Swagger UI: `https://localhost:5001/swagger` (port shown in console).

## What is included
- Basic models: Employee, Shift
- DTOs for create/update operations
- Service layer with overlap-check logic and reporting helpers
- Controllers: EmployeesController, ShiftsController, ReportsController
- SQLite database configuration (file: shiftmgmt.db)

## Notes for beginners
- The project uses UTC for storing DateTime values. Convert client times to UTC before saving if required.
- Soft delete for shifts is implemented by `IsDeleted` flag.
- Page size for active employees listing is 10 per page.
