# UserManagementAPI

Standalone ASP.NET Core Web API project for the Coursera back-end development assignment. The API manages users with CRUD endpoints and includes validation, authentication, request logging, and global exception handling.

## Features

- CRUD endpoints for user management.
- Validation for required fields, invalid email addresses, and duplicate emails.
- Consistent JSON responses for validation failures, unauthorized requests, and missing users.
- Bearer-token middleware protecting all `/api/users` routes.
- Request and response logging middleware.
- Global exception-handling middleware.
- In-memory seeded data so the API runs without a database.

## Tech stack

- .NET 9
- ASP.NET Core Minimal API

## Endpoints

| Method | Route | Description |
| --- | --- | --- |
| GET | `/` | API metadata |
| GET | `/health` | Health check |
| GET | `/api/users` | Get all users |
| GET | `/api/users/{id}` | Get a user by ID |
| POST | `/api/users` | Create a user |
| PUT | `/api/users/{id}` | Update a user |
| DELETE | `/api/users/{id}` | Delete a user |

## Authentication

Protected routes require this header:

```http
Authorization: Bearer techhive-internal-token
```

The token is configured in `appsettings.json`.

## Run locally

```powershell
dotnet restore
dotnet build
dotnet run
```

By default the API runs on:

- `http://localhost:5106`
- `https://localhost:7149`

## Test locally

Use the requests in `UserManagementAPI.http`, or call the API manually.

Example:

```http
GET http://localhost:5106/api/users
Authorization: Bearer techhive-internal-token
```

## Project structure

- `Contracts/` request and response contracts.
- `Middleware/` authentication, logging, and exception middleware.
- `Models/` domain models.
- `Options/` application configuration types.
- `Services/` in-memory user store.
- `Validation/` request validation logic.

## Assignment coverage

- Activity 1: implemented user CRUD endpoints.
- Activity 2: fixed validation and error-handling gaps.
- Activity 3: added logging, authentication, and exception middleware.