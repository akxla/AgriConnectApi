# Agriculture Officer Service

This is the Agriculture Officer part of our **AgriConnect** project. We built it as a separate ASP.NET Core Web API so that officer-related work can be handled without putting all of the application's features into one service.

The service covers officer profiles, agricultural recommendations, dashboard information, quotation verification and supply request reviews. It has its own database context and migrations.

## What the service does

- **Officer profiles:** Get and update agriculture officer details.
- **Recommendations:** Create, view and update recommendations.
- **Dashboard:** Show officer-related summary information and recent recommendations.
- **Quotation verification:** Provide endpoints and data contracts for checking quotations.
- **Supply request reviews:** Provide endpoints and data contracts for reviewing supply requests.
- **Admin operations:** Support officer-related actions requested by the admin side of the system.

Some quotation and supply request workflows still need to be connected to the Farmer and Supplier services. Those integrations are not yet fully tested end to end.

## Technologies used

- C# and .NET 10
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server Express
- JWT authentication and role-based authorization
- REST APIs

## Folder structure

```text
AgricultureOfficerService/
├── Controllers/        API endpoints
├── Data/               AppDbContext
├── DTOs/               Request and response classes, grouped by feature
├── IServices/          Service interfaces
├── Migrations/         Entity Framework Core migrations
├── Models/             AgricultureOfficer and Recommendation
├── Services/           Business logic
├── Properties/         Local launch settings
├── Program.cs          Service setup and dependencies
├── appsettings.json
├── appsettings.Development.json
└── AgricultureOfficerService.csproj
```

We use DTOs to pass data between the API and its clients, while the service classes contain the main application logic. The controllers handle incoming HTTP requests.

## Running the service locally

You need the **.NET 10 SDK** and a working **SQL Server** instance. Run these commands from the repository's root folder:

```powershell
dotnet restore ServiceHosts/AgricultureOfficerService/AgricultureOfficerService.csproj
dotnet build ServiceHosts/AgricultureOfficerService/AgricultureOfficerService.csproj
```

Set up the Officer database connection and JWT configuration for your machine before running the API. During development, we keep sensitive settings in **ASP.NET Core User Secrets** rather than committing them to GitHub.

After configuring the database, apply the migrations:

```powershell
dotnet ef database update --project ServiceHosts/AgricultureOfficerService/AgricultureOfficerService.csproj
```

Start the API:

```powershell
dotnet run --project ServiceHosts/AgricultureOfficerService/AgricultureOfficerService.csproj
```

In our local SOA setup, the Officer service runs on **port 5101**. The actual port may depend on your launch settings.

## How it fits into AgriConnect

AgriConnect also has separate Admin, Authentication and API Gateway services. The Officer service is responsible for its own data, and other services should communicate with it through APIs instead of accessing its database directly.

The API uses JWT tokens for protected operations. When the services are integrated, their authentication settings and API routes need to match.

## Development branch

`feature/officer-services`

We are adding the code to this branch in separate commits for the models, DTOs, interfaces, database, services, controllers and configuration. The full integration work will be checked after the services are brought together.
