# Admin Service

This folder contains the Admin Service for our **AgriConnect** project. It is a separate ASP.NET Core Web API that handles the administration side of the system, especially the work related to agriculture officers.

We separated it from the other services so that admin features and their database can be maintained independently.

## What the service does

- **Admin dashboard:** Provides information for the admin dashboard.
- **Officer directory:** Retrieves officer details for the admin side.
- **Officer management:** Includes operations and request models for officer registration and status updates.
- **Admin users:** Provides admin user-related API endpoints.
- **Audit logs:** Records administrative actions in the Admin database.

Some officer-management operations depend on the Authentication and Agriculture Officer services. Those cross-service workflows still need final integration testing.

## Technologies used

- C# and .NET 10
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server Express
- JWT authentication and role-based authorization
- REST APIs

## Folder structure

```text
AdminService/
├── Controllers/        Admin API endpoints
├── Data/               AdminDbContext
├── DTOs/               Admin and dashboard request/response classes
├── IServices/          Service interfaces
├── Migrations/         Entity Framework Core migrations
├── Models/             AdminAuditLog
├── Services/           Admin business logic
├── Properties/         Local launch settings
├── Program.cs          Service setup and dependencies
├── appsettings.json
├── appsettings.Development.json
└── AdminService.csproj
```

Controllers receive API requests, services handle the application logic, and interfaces define the available operations. We use DTOs for the data sent to and from the API.

## Running the service locally

Install the **.NET 10 SDK** and make sure **SQL Server** is available. From the repository's root folder, run:

```powershell
dotnet restore ServiceHosts/AdminService/AdminService.csproj
dotnet build ServiceHosts/AdminService/AdminService.csproj
```

Before starting the service, configure the Admin database connection and JWT settings for your environment. Passwords and signing keys should be stored using **ASP.NET Core User Secrets** during local development, not in the repository.

Apply the Admin database migrations:

```powershell
dotnet ef database update --project ServiceHosts/AdminService/AdminService.csproj
```

Start the API:

```powershell
dotnet run --project ServiceHosts/AdminService/AdminService.csproj
```

In our local SOA setup, the Admin service runs on **port 5102**. Check the launch settings if your local address is different.

## How it fits into AgriConnect

The Admin Service works alongside the Agriculture Officer, Authentication and API Gateway services. It manages its own database, including the audit log records, rather than using another service's tables directly.

Protected endpoints use JWT authentication and authorization. When all services are connected, we need to test the gateway routes, permissions and API calls between services.

## Development branch

`feature/Admin-services`

We are adding the Admin Service files through separate Git commits for the models, DTOs, interfaces, database, business logic, controllers and configuration. Final integration testing will be done after these components are brought together.
