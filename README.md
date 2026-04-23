# Employee Management System Mini Project 2


- `EMS.API/` contains the .NET 8 Web API
- `EMS.Tests/` contains NUnit, Moq, and EF InMemory tests
- `frontend/` contains the HTML, CSS, and JavaScript client

## Backend stack

- ASP.NET Core Web API (.NET 8)
- Entity Framework Core with SQL Server
- JWT authentication and role-based authorization
- BCrypt password hashing
- Swagger / OpenAPI

## Frontend stack

- HTML5
- Bootstrap 5
- JavaScript service modules

## Project structure

```
EMS-MiniProject2.slnx
EMS.API/
EMS.Tests/
frontend/
README.md
```

## Run the backend

1. Open a terminal in `EMS.API`
2. Create the first migration:

```powershell
Add-Migrations InitialCreate
```

3. Apply the database update:

```powershell
update -Database
```

4. Run the API:

```powershell
dotnet run
```

5. Open Swagger from the URL shown in the console

## Run the frontend

1. Open `frontend/index.html` with Live Server, or serve the folder on port `5500`
2. The default frontend config points to `https://localhost:7170/api`
3. If your API uses a different HTTPS port, update `frontend/js/config.js`
4. Log in with:

```text
admin / admin123
viewer / viewer123
```

## Features implemented

- Register and login
- JWT-based authentication
- Role-based access: Admin and Viewer
- Employee CRUD
- Server-side search, filter, sort, and pagination
- Dashboard summary endpoint
- Seed data for 15 employees and 2 users
- NUnit test coverage for services, controller, and integration-style flows

## Notes

- The API is configured for manual EF migrations, matching the assignment brief
- The frontend keeps the JWT in memory rather than local storage
- `frontend/js/config.js` may need a port update after the first `dotnet run`
