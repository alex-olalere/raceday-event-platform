# RaceDay – Event Management Platform

RaceDay connects **organisers**, who create running, walking and cycling events, with **participants**, who find events, enter a category and track their results.

It is a full-stack .NET solution: a secured REST API, an MVC web front end that consumes it, an automated test suite, a Docker image and a CI pipeline.

> Built by **Alex Olalere** as the PROG6212 portfolio project for the Bachelor of Computer and Information Sciences in Application Development (Emeris / The IIE), 2026.

![.NET](https://img.shields.io/badge/.NET-10-512BD4) ![C#](https://img.shields.io/badge/C%23-ASP.NET%20Core-239120) ![SQL Server](https://img.shields.io/badge/SQL%20Server-EF%20Core-CC2927) ![Docker](https://img.shields.io/badge/Docker-ready-2496ED) ![CI](https://img.shields.io/badge/CI-GitHub%20Actions-2088FF)

## Features

**Organisers**
- Create, edit and delete events with categories (for example 5 km, 10 km, 21.1 km) and locations
- Dashboard with enrolment counts per event
- Capture results once an event has taken place
- Upload event banners (stored in Azure Blob Storage)

**Participants**
- Browse and filter events by search term, type, location and date range
- Enrol in an event category and manage enrolments
- View personal results, finish positions and total finishers
- Manage a profile with a profile picture

**Platform**
- JWT authentication with role-based access (Organiser / Participant)
- Passwords hashed with PBKDF2 (SHA-256, per-user salt)
- Image uploads validated by type (JPG, PNG, WEBP, GIF) and size (max 5 MB)
- 57 xUnit tests covering authentication, role access, event management, enrolments and results

## Tech stack

| Layer | Technology |
| --- | --- |
| API | ASP.NET Core Web API, Entity Framework Core, SQL Server, JWT bearer auth, Swagger |
| Web front end | ASP.NET Core MVC, Areas, session auth filters, typed `HttpClient`, Bootstrap 5 |
| Storage | Azure Blob Storage (Azurite locally) |
| Testing | xUnit integration and unit tests |
| DevOps | Docker (multi-stage build, non-root user), Docker Compose, GitHub Actions CI |

## Architecture

```
Browser ──► RaceDay - MVC (ASP.NET Core MVC, :8080)
                 │  typed HttpClient + JWT
                 ▼
            RaceDay - MS (ASP.NET Core Web API, :5041)
                 │                 │
                 ▼                 ▼
          SQL Server (EF Core)   Azure Blob Storage
```

## Getting started

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server Express (or LocalDB)
- [Azurite](https://learn.microsoft.com/azure/storage/common/storage-use-azurite) for local Blob Storage
- Docker Desktop (optional, for the MVC container)

### 1. Configure secrets
The JWT signing key in `appsettings.json` is a **development placeholder**. Set your own key with user secrets:

```bash
cd "RaceDay - MS"
dotnet user-secrets init
dotnet user-secrets set "Jwt:Key" "<a long random string of at least 32 characters>"
```

Update `ConnectionStrings:RaceDayConnection` if your SQL Server instance is not `localhost\SQLEXPRESS`.

### 2. Run the API
```bash
dotnet run --project "RaceDay - MS/RaceDay - MS.csproj"
```
Swagger UI: http://localhost:5041/swagger

### 3. Run the web front end
Either run it directly:
```bash
dotnet run --project "RaceDay - MVC/RaceDay - MVC.csproj"
```
or with Docker:
```bash
docker compose up --build
```
Then open http://localhost:8080

### 4. Run the tests
```bash
dotnet test "RaceDay - MS - UnitTests/RaceDay - MS - UnitTests.csproj"
```

## Project structure

```
RaceDay - MS/              ASP.NET Core Web API
  Controllers/             Auth, Events, Categories, Enrollments, Results, Locations, Users, Files
  Data/                    EF Core DbContext
  DTOs/                    Request/response models with validation
  Model/                   Entities: User, Event, Category, Location, Enrollment, Result
  Services/                JWT, password hashing, Blob Storage
RaceDay - MS - UnitTests/  xUnit test suite
RaceDay - MVC/             ASP.NET Core MVC front end
  Areas/Organiser/         Dashboard, events, categories, enrolments, results, locations
  Areas/Participant/       Event discovery, enrolment, results
  Controllers/             Home, Account, Profile, Media
  Filters/                 Session-based role authorisation
  Services/                Typed API client and session helpers
  Dockerfile               Multi-stage container build
.github/workflows/         CI: build API and MVC, run tests, build Docker image
docker-compose.yml
```

## Key API endpoints

| Method | Endpoint | Purpose |
| --- | --- | --- |
| POST | `/api/auth/register`, `/api/auth/login` | Create an account, get a JWT |
| GET | `/api/events?search=&type=&locationId=&from=&to=` | Search and filter events |
| GET | `/api/events/mine` | Organiser dashboard summary |
| GET | `/api/events/{id}/results` | Results for one event |
| GET | `/api/locations` | Locations for filtering |
| GET | `/api/files/{container}/{blob}` | Stream images from Blob Storage |

## References

- Microsoft Learn – ASP.NET Core MVC: https://learn.microsoft.com/aspnet/core/mvc/overview
- Microsoft Learn – Session state: https://learn.microsoft.com/aspnet/core/fundamentals/app-state
- Microsoft Learn – IHttpClientFactory typed clients: https://learn.microsoft.com/dotnet/core/extensions/httpclient-factory
- Microsoft Learn – Areas: https://learn.microsoft.com/aspnet/core/mvc/controllers/areas
- Microsoft Learn – Filters: https://learn.microsoft.com/aspnet/core/mvc/controllers/filters
- Microsoft Learn – Password hashing: https://learn.microsoft.com/aspnet/core/security/data-protection/consumer-apis/password-hashing
- OWASP Password Storage Cheat Sheet: https://cheatsheetseries.owasp.org/cheatsheets/Password_Storage_Cheat_Sheet.html
- Microsoft Learn – Azure Blob Storage .NET quickstart: https://learn.microsoft.com/azure/storage/blobs/storage-quickstart-blobs-dotnet
- Microsoft Learn – Containerise a .NET app: https://learn.microsoft.com/dotnet/core/docker/build-container
- Docker – Dockerfile best practices: https://docs.docker.com/build/building/best-practices/
- GitHub Docs – Building and testing .NET: https://docs.github.com/actions/use-cases-and-examples/building-and-testing/building-and-testing-net
- Bootstrap 5: https://getbootstrap.com/ · Bootstrap Icons: https://icons.getbootstrap.com/ · Barlow font (SIL OFL): https://fonts.google.com/specimen/Barlow

## Contact

**Alex Olalere** · [LinkedIn](https://www.linkedin.com/in/alex-olalere-626974360) · olalerealex92@gmail.com
