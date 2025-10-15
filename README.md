# Medication API

Simple REST API to manage medications.

## Requirements

- .NET 8 SDK

## How to run
```bash
dotnet run --project CodeChallenge
```

Open https://localhost:7xxx/swagger to test the API.

## How to test
```bash
dotnet test
```

## Endpoints

- `GET /api/medications` - List all
- `GET /api/medications/{id}` - List one medication by id
- `POST /api/medications` - Create new
- `DELETE /api/medications/{id}` - Delete one

## Rules

- Name is required
- Quantity must be greater than zero

## Tech

- ASP.NET Core Web API
- Entity Framework Core
- SQLite
- xUnit tests