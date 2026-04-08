# Student Management System — ASP.NET Core Web API

A RESTful API for managing students, built with ASP.NET Core 8, SQL Server, JWT Authentication, Serilog, and Swagger.

---

## Tech Stack

- ASP.NET Core 8 Web API
- Entity Framework Core 8 (SQL Server)
- JWT Bearer Authentication
- Serilog (Console + File)
- Swagger / OpenAPI
- xUnit + Moq (Unit Tests)
- Docker + Docker Compose

---

## Architecture

```
StudentManagement/
├── StudentManagement.API/          # Controllers, Services, Middleware, Program.cs
├── StudentManagement.Core/         # Models, DTOs, Interfaces
├── StudentManagement.Infrastructure/  # DbContext, Repositories
└── StudentManagement.Tests/        # Unit Tests (xUnit + Moq)
```

---

## Setup — Local (Without Docker)

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- SQL Server (local or remote)

### Steps

1. **Clone the repository**
   ```bash
   git clone <your-repo-url>
   cd StudentManagement
   ```

2. **Configure the database connection**

   Edit `StudentManagement.API/appsettings.json`:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=localhost;Database=StudentManagementDb;Trusted_Connection=True;TrustServerCertificate=True;"
   }
   ```

3. **Create the database**

   Run `database.sql` in SQL Server Management Studio, or use EF Core migrations:
   ```bash
   cd StudentManagement.API
   dotnet ef migrations add InitialCreate --project ../StudentManagement.Infrastructure
   dotnet ef database update
   ```

4. **Run the API**
   ```bash
   dotnet run --project StudentManagement.API
   ```

5. **Open Swagger UI**
   ```
   https://localhost:{port}/swagger
   ```

---

## Setup — Docker

### Prerequisites
- [Docker Desktop](https://www.docker.com/products/docker-desktop)

### Steps

```bash
docker-compose up --build
```

API will be available at `http://localhost:8080/swagger`

---

## Authentication

All `/api/students` endpoints require a JWT Bearer token.

### Get a token

**POST** `/api/auth/login`

```json
{
  "username": "admin",
  "password": "Admin@123"
}
```

Response:
```json
{
  "token": "<jwt_token>"
}
```

Use the token in Swagger via the **Authorize** button, or in headers:
```
Authorization: Bearer <jwt_token>
```

---

## API Endpoints

| Method | Endpoint              | Auth | Description         |
|--------|-----------------------|------|---------------------|
| POST   | /api/auth/login       | No   | Get JWT token       |
| GET    | /api/students         | Yes  | Get all students    |
| GET    | /api/students/{id}    | Yes  | Get student by ID   |
| POST   | /api/students         | Yes  | Add new student     |
| PUT    | /api/students/{id}    | Yes  | Update student      |
| DELETE | /api/students/{id}    | Yes  | Delete student      |

### Student Payload

```json
{
  "name": "Alice Smith",
  "email": "alice@example.com",
  "age": 21,
  "course": "Computer Science"
}
```

---

## Running Unit Tests

```bash
dotnet test StudentManagement.Tests
```

Tests cover:
- `StudentService` — all CRUD operations
- `StudentsController` — all HTTP responses

---

## Logs

Logs are written to:
- Console (stdout)
- `logs/app-YYYYMMDD.log` (rolling daily)

---

## JWT Configuration (`appsettings.json`)

```json
"Jwt": {
  "Key": "SuperSecretKey@12345678901234567890",
  "Issuer": "StudentManagementAPI",
  "Audience": "StudentManagementClient"
}
```

> Change the `Key` to a strong secret before deploying to production.
