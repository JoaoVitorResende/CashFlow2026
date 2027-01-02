# CashFlow

![.NET](https://img.shields.io/badge/.NET_8-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![Angular](https://img.shields.io/badge/Angular-DD0031?style=for-the-badge&logo=angular&logoColor=white)
![TypeScript](https://img.shields.io/badge/TypeScript-3178C6?style=for-the-badge&logo=typescript&logoColor=white)
![Tailwind CSS](https://img.shields.io/badge/Tailwind_CSS-06B6D4?style=for-the-badge&logo=tailwindcss&logoColor=white)
![MySQL](https://img.shields.io/badge/MySQL-4479A1?style=for-the-badge&logo=mysql&logoColor=white)
![Docker](https://img.shields.io/badge/Docker-2496ED?style=for-the-badge&logo=docker&logoColor=white)

Personal expense control application. This repository holds the **ASP.NET Core** API, organized in layers, with **JWT** authentication, **MySQL** persistence and monthly **Excel** reports. The web client is in [CashFlowFront](https://github.com/JoaoVitorResende/CashFlowFront).

## Repository structure

| Path | Content |
|---|---|
| `CashFlow/src/` | API and its layers |
| `CashFlow/tests/` | Validator and repository tests |
| `Dockerfile`, `docker-compose.yml` | API image and local environment |

## Architecture

```mermaid
flowchart LR
    Angular["Angular<br/><small>CashFlowFront</small>"]
    Api["ASP.NET Core API<br/><small>JWT, use cases, EF Core</small>"]
    Db[("MySQL")]

    Angular -->|HTTP and Bearer token| Api
    Api --> Db
```

## Components

| Project | Responsibility |
|---|---|
| `CashFlow.Api` | Controllers, exception filter, culture middleware and token reading |
| `CashFlow.Application` | Use cases, validators (FluentValidation) and mappings (AutoMapper) |
| `CashFlow.Domain` | Entities, enums and interfaces |
| `CashFlow.Infrastructure` | EF Core, repositories, migrations, JWT and password hashing (BCrypt) |
| `CashFlow.Communication` | Request and response contracts |
| `CashFlow.Exception` | Project exceptions and localized messages |

## Main flows

### Authentication

1. The user registers or logs in.
2. The API returns the user name and a JWT.
3. The client sends the token in the `Authorization: Bearer` header.

### Expenses

Every read and write is filtered by the logged-in user. Requesting another user's expense returns `404`.

An expense requires a title, an amount greater than zero, a date that is not in the future and a valid payment type (cash, credit card, debit card or electronic transfer). The description is optional.

### Monthly report

`GET /api/Report/excel` receives a `month` header (`yyyy-MM-dd`, only year and month are used) and returns an `.xlsx` file with the user's expenses for that month. It returns `204` when there are none. Headers and payment types follow the `Accept-Language` header.

## API

| Method | Route | Description |
|---|---|---|
| POST | `/api/User` | Registration (public) |
| POST | `/api/Login` | Login (public) |
| GET | `/api/Expenses` | List expenses (`204` when empty) |
| POST | `/api/Expenses` | Create an expense |
| GET | `/api/Expenses/{id}` | Get an expense |
| PUT | `/api/Expenses/{id}` | Update an expense |
| DELETE | `/api/Expenses/{id}` | Delete an expense |
| GET | `/api/Report/excel` | Monthly Excel report |

## Data model

| Table | Main fields |
|---|---|
| `Users` | `Id`, `Name`, `Email`, `Password`, `UserIdentifier`, `Role` |
| `Expenses` | `Id`, `Title`, `Description`, `Date`, `Amount`, `PaymentType`, `UserId` |

## Getting started

Prerequisite: Docker with Compose.

```bash
git clone https://github.com/JoaoVitorResende/CashFlow2026.git
cd CashFlow2026
```

Create a `.env` file in this folder (never commit it):

```
DB_PASSWORD=change-this-password
JWT_KEY=change-this-to-a-random-key-with-at-least-32-characters
```

Start the database and the API. Migrations run on startup.

```bash
docker compose up --build
```

| Service | URL |
|---|---|
| API | http://localhost:8080 |
| Swagger (Development only) | http://localhost:8080/swagger |

Then run the web client by following the [CashFlowFront](https://github.com/JoaoVitorResende/CashFlowFront) README. CORS allows `http://localhost:4200`.

## Configuration

| Variable | Description |
|---|---|
| `DB_PASSWORD` | MySQL root password used by Compose |
| `JWT_KEY` | Key used to sign tokens |

## Tests

Requires the .NET 8 SDK.

```bash
dotnet test CashFlow/tests/Validator.Tests
dotnet test CashFlow/tests/Repository.Tests
```

- **Validator tests:** expense validation rules.
- **Repository tests:** one user cannot list, read, update, delete or export another user's expenses.

The repository tests use the EF Core in-memory database. They do not cover controllers, authentication or MySQL behavior.

## Architecture decisions

- **Layered solution:** business rules do not depend on the web or database details.
- **Ownership filter in the repository:** queries for expenses receive the logged-in user.
- **Status code in the exception:** each project exception defines its HTTP status, and a single filter builds the response.
- **Migrations on startup:** a fresh clone needs no manual database step. Compose waits for MySQL to be healthy.

## Roadmap

- Continuous integration with GitHub Actions
- Integration tests for controllers and authentication
- API URL in Angular environment files