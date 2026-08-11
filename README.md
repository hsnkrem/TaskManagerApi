# Task Manager API

A secure RESTful API for managing personal tasks, built with ASP.NET Core Minimal API, Entity Framework Core, and JWT Authentication. Each user can only access their own tasks.

## Features

- User registration and login with hashed passwords (BCrypt)
- JWT-based authentication with user identity embedded in the token
- Full CRUD operations for tasks
- Multi-tenant data isolation: users can only view, edit, or delete their own tasks
- Proper distinction between 401 (not authenticated) and 403 (not authorized)
- Secrets kept out of source control via a local configuration file

## Tech Stack

- .NET 10 (Minimal API)
- Entity Framework Core + SQLite
- JWT Bearer Authentication
- BCrypt.Net-Next for password hashing
- Swagger / OpenAPI

## Getting Started

1. Restore dependencies:
```bash
   dotnet restore
```

2. Create a local secrets file `appsettings.Local.json` in the project root (this file is gitignored):
```json
   {
     "Jwt": {
       "Key": "your-own-secret-key-here"
     }
   }
```

3. Apply migrations and run:
```bash
   dotnet ef database update
   dotnet run
```

4. Navigate to `/swagger` to explore the API (note: authenticated endpoints require a Bearer token added manually via a tool like Thunder Client or Postman, since this project doesn't currently expose the Swagger auth button).

## Endpoints

| Method | Route          | Auth Required | Description                          |
|--------|----------------|----------------|----------------------------------------|
| POST   | /signup        | No             | Register a new user                   |
| POST   | /login         | No             | Log in and receive a JWT token        |
| GET    | /tasks         | Yes            | List the authenticated user's tasks   |
| GET    | /tasks/{id}    | Yes            | Get a single task (owner only)        |
| POST   | /tasks         | Yes            | Create a new task for the current user|
| PUT    | /tasks/{id}    | Yes            | Update a task (owner only)            |
| DELETE | /tasks/{id}    | Yes            | Delete a task (owner only)            |

## Security Notes

- Passwords are never stored in plain text — they're hashed using BCrypt before saving.
- The `UserId` on a task is never trusted from client input; it's always extracted server-side from the validated JWT.
- Attempting to access another user's task returns `403 Forbidden`, not `404`, to correctly distinguish "not yours" from "doesn't exist."
