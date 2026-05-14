# University Health Insurance — ASP.NET Core Web App

[![.NET](https://img.shields.io/badge/.NET-9.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![EF Core](https://img.shields.io/badge/EF%20Core-9.0-512BD4)](https://learn.microsoft.com/en-us/ef/core/)

Full-stack **ASP.NET Core MVC** application for a **university health insurance** scenario: SQL Server via **Entity Framework Core**, **cookie + OAuth** sign-in (Google, Facebook, GitHub scaffolding), sessions, and structured MVC areas (`Controllers`, `Views`, `Models`).

> **Publish this repository from:** the folder that contains `healthfinal.sln` and the `healthfinal` project—recommended Git root:  
> `joy health/joy health/healthfinal/` (this README’s directory).

## Stack

- **ASP.NET Core** / MVC  
- **Entity Framework Core** + **SQL Server**  
- **Authentication:** cookies + optional OAuth providers (configure in `appsettings`—placeholders provided)  
- **Migrations** under `healthfinal/Migrations/`  

## Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download)  
- SQL Server (LocalDB or full instance) — adjust `ConnectionStrings:HealthConnection` in `appsettings.json`  

## Run locally

```bash
cd healthfinal
dotnet restore
dotnet ef database update   # if migrations are in sync
dotnet run
```

Use the HTTPS URL from the console (port may vary). Configure OAuth secrets via **User Secrets** or environment variables—**never commit real client secrets**.

## Repository hygiene

- `bin/`, `obj/`, `.vs/` are ignored  
- Optional: remove `Migrations.rar` from source control if it duplicates `Migrations/`  
- Replace hard-coded callback URLs in `Program.cs` with configuration if you deploy publicly  

## GitHub repository setup

**Suggested repo name:** `university-health-insurance-web`  
**Description:** *ASP.NET Core MVC health-insurance portal with EF Core, SQL Server, and OAuth-ready authentication.*

**Topics:** `aspnet-core`, `entity-framework-core`, `sql-server`, `mvc`, `oauth`, `healthcare`, `student-project`

## Screenshots & media (recommended)

1. **Landing / home** — hero section  
2. **Authenticated area** — e.g. virtual doctor consultations (if that’s a key feature)  
3. **Admin or member** flow (non-sensitive dummy data)  
4. **ERD** or simple schema diagram (export from SSMS or draw.io)  
5. Short **Loom** walkthrough for recruiters (2 min)

## License & privacy

Use synthetic data only in demos. Add a clear **LICENSE** and, if deploying, a privacy note for OAuth apps.

---

*CV line:* **“Developed an ASP.NET Core MVC health-insurance web app with EF Core, SQL Server, and multi-provider OAuth scaffolding.”**

*GitHub profile:* Pin this repo if you target backend / full-stack / healthcare tech roles.
