# Medical Clinic Management System

![C#](https://img.shields.io/badge/C%23-.NET%20Framework%204.8-512BD4) ![Desktop](https://img.shields.io/badge/Desktop-Windows%20Forms-0078D4) ![Database](https://img.shields.io/badge/Database-SQL%20Server-CC2927) ![ORM](https://img.shields.io/badge/ORM-Entity%20Framework%206.5.1-0F766E)

A **Windows desktop medical clinic management application** built in C# as an academic group project. The application uses **Windows Forms**, a three-layer structure (**UI / BLL / DAL**), and **Microsoft SQL Server** through Entity Framework (Database First). It includes screens and services for clinic-related operations.

> **Portfolio note:** This is an educational demonstration, not production medical software. Do not use it to store real patient information. This is a group project; individual contributions should be described accurately when publishing or discussing it.

## Technologies and architecture

- C#, Windows Forms, .NET Framework **4.8**
- Entity Framework **6.5.1**, Database First (`.edmx` model)
- Microsoft SQL Server, ADO.NET for authentication queries
- UI forms → Business Logic Layer (services and DTOs) → Data Access Layer (database entities and EF context)

## Project components

| Area | Project content |
| --- | --- |
| Authentication | Login form and authentication service |
| Patients | Patient form, DTO, service, and data entity |
| Doctors | Doctor form, DTO, service, and schedule entities |
| Appointments | Appointment form, service, conflict-checking logic |
| Rooms | Room management form, service, and data entity |
| Reporting | Reporting form and supporting database queries |
| Data model | SQL schema, relationships, views, stored procedures, and illustrative sample records |

These are components found in the source code, **not a claim that every workflow was independently tested**.

## Repository layout

```text
Medical-Clinic.sln                 Visual Studio solution
Medical-Clinic/
  Medical-Clinic.csproj            Windows Forms project
  App.config                       Local SQL Server connection settings
  UI/                              WinForms screens
  BLL/DTO/                         Data transfer objects
  BLL/SERVICES/                    Application services
  DAL/                             Entity Framework model and entities
  DOCUMENTATION/TechnicalDocumentation.md
  packages.config                  NuGet dependency list
 database/
  HealthCareClinicDB_group3.sql   Database setup and example data
```

## How to run (Windows)

1. Install **Visual Studio** with the **.NET desktop development** workload and .NET Framework 4.8 targeting pack.
2. Install or access **Microsoft SQL Server** and SQL Server Management Studio (SSMS).
3. Open `database/HealthCareClinicDB_group3.sql` in SSMS, **review the script before running it** and execute it against a disposable development instance. **Warning:** the script contains `DROP DATABASE HealthCareClinicDB_group3` and will delete that database if it exists.
4. Open `Medical-Clinic.sln` in Visual Studio and restore NuGet packages (the `packages/` folder is intentionally excluded from source control).
5. Configure the `Data Source` in `Medical-Clinic/App.config` for your local SQL Server instance. The provided config uses Windows integrated authentication and assumes `Data Source=.`.
6. Build and run the `Medical-Clinic` project. The application starts with a login form.

**Setup may require additional local configuration**, including regenerating the Entity Framework database-first model if your SQL Server connection differs from the original development setup. No build or end-to-end test was performed as part of preparing this GitHub package.

## Screenshots

Add screenshots of your running application in a `screenshots/` directory after verifying that they contain **only fictitious demonstration data**. Examples: login, main menu, patient management, appointments, room management, and reports.

## Security and limitations

- The current demo authentication checks passwords directly against database values and **does not implement production-grade password hashing**. Do not use real credentials or deploy it publicly.
- Sample patient records in the SQL script are intended for demonstration. Review all data for privacy and school-sharing requirements before publishing.
- The application connects to a local SQL Server instance; it is **not a hosted web app** and cannot run on GitHub Pages.
- The SQL script contains destructive setup commands; run it only on a development database.

## Documentation

See [`Medical-Clinic/DOCUMENTATION/TechnicalDocumentation.md`](Medical-Clinic/DOCUMENTATION/TechnicalDocumentation.md) for the original technical description.

## Academic project credits

Prepared for a **group academic project**. Before public release, add the participating team members (with permission) and specify your own implemented features. The repository retains the original application source; only packaging, ignore rules, and this README were added.

**Portfolio:** https://romain1maignan.github.io/  
**GitHub profile:** https://github.com/romain1maignan
