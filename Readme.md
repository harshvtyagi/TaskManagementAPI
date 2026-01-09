# Task Management API

A simple RESTful API for managing users and tasks, built as part of the backend developer assignment.

This project demonstrates clean API design, database interaction, validation, authentication, and proper error handling using **ASP.NET Core** and **Entity Framework Core**.

---

## Tech Stack

- **.NET 8** (ASP.NET Core Web API)
- **Entity Framework Core**
- **SQLite**
- **Swagger (OpenAPI)**
- **Static API Key Authentication**

---

## Features

### Users
- **Create user** with email uniqueness enforcement.
- **List users** with built-in pagination.
- **Get user by ID**.

### Tasks
- **Create task** (with optional user assignment).
- **List tasks** with filters and pagination.
- **Get task by ID**.
- **Full Update** (PUT) and **Status Update** (PATCH).
- **Delete task**.

### Security
- Static API key authentication using the `X-API-KEY` header.

---

## Authentication

All endpoints are protected. You must include the following header in every request:

- **Header:** `X-API-KEY`
- **Value:** `HARSH_TYAGI_ASSIGNMENT_dkjebkwj342@#$`

---

## Database

- **Provider:** SQLite
- **Migrations:** Schema managed via EF Core migrations
- **Constraints:** Email uniqueness enforced at the database level

---

## Setup Instructions

### 1. Prerequisites

- [.NET SDK 8.0+](https://dotnet.microsoft.com/download/dotnet/8.0)
- *Optional:* DB Browser for SQLite (for inspecting the database)

### 2. Clone the Repository

```bash
git clone <your-repository-url>
cd TaskManagementAPI
```

### 3. Restore Dependencies

```bash
dotnet restore
```

### 4. Apply Database Migrations

```bash
dotnet ef database update
```

This will create the SQLite database file: `taskmanagement.db`.

### 5. Run the Application

```bash
dotnet run
```

### 6. Open Swagger

Navigate to:

```text
https://localhost:<port>/swagger
```

Use the **Authorize** button to enter the API key.

---

## API Endpoints

### Users

- `POST /api/users`
- `GET /api/users?page=1&pageSize=10`
- `GET /api/users/{id}`

### Tasks

- `POST /api/tasks`
- `GET /api/tasks`
- `GET /api/tasks/{id}`
- `PUT /api/tasks/{id}`
- `PATCH /api/tasks/{id}/status`
- `DELETE /api/tasks/{id}`

---

## Error Handling

| Scenario               | Status Code |
|------------------------|-------------|
| Validation error       | 400         |
| Resource not found     | 404         |
| Duplicate email        | 409         |
| Unauthorized           | 401         |
| Successful create      | 201         |
| Successful update/delete | 204       |
