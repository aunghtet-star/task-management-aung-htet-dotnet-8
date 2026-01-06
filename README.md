# Task Management API

A simple RESTful Task Management System built with .NET 8.

## Features

- ✅ CRUD operations for tasks
- ✅ Filtering by status, priority, and search term
- ✅ Sorting by various fields
- ✅ Input validation with clear error messages
- ✅ Global exception handling
- ✅ Swagger/OpenAPI documentation
- ✅ Pre-loaded with 5 sample tasks

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

## Getting Started

### 1. Clone the repository

```bash
cd /path/to/task-management
```

### 2. Build the project

```bash
cd task-management
dotnet build
```

### 3. Run the application

```bash
dotnet run
```

The API will be available at:
- **HTTP**: `http://localhost:5000`
- **Swagger UI**: `http://localhost:5000/swagger`

## API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/tasks` | Get all tasks (with optional filters) |
| GET | `/api/tasks/{id}` | Get a specific task by ID |
| POST | `/api/tasks` | Create a new task |
| PUT | `/api/tasks/{id}` | Update an existing task |
| DELETE | `/api/tasks/{id}` | Delete a task |

## Query Parameters for Filtering

| Parameter | Type | Description |
|-----------|------|-------------|
| `status` | string | Filter by status: `Pending`, `InProgress`, `Completed`, `Cancelled` |
| `priority` | string | Filter by priority: `Low`, `Medium`, `High` |
| `search` | string | Search in title and description |
| `dueDateFrom` | datetime | Filter tasks with due date from |
| `dueDateTo` | datetime | Filter tasks with due date to |
| `sortBy` | string | Sort by: `title`, `priority`, `status`, `dueDate`, `createdAt`, `updatedAt` |
| `sortDescending` | boolean | Sort in descending order (default: false) |

## Sample Requests

### Get all tasks
```bash
curl http://localhost:5000/api/tasks
```

### Get task by ID
```bash
curl http://localhost:5000/api/tasks/1
```

### Create a new task
```bash
curl -X POST http://localhost:5000/api/tasks \
  -H "Content-Type: application/json" \
  -d '{
    "title": "My new task",
    "description": "Task description",
    "priority": "High",
    "dueDate": "2026-01-15T23:59:59Z"
  }'
```

### Update a task
```bash
curl -X PUT http://localhost:5000/api/tasks/1 \
  -H "Content-Type: application/json" \
  -d '{
    "title": "Updated title",
    "status": "InProgress",
    "priority": "High"
  }'
```

### Delete a task
```bash
curl -X DELETE http://localhost:5000/api/tasks/3
```

### Filter tasks
```bash
# Get pending tasks with high priority
curl "http://localhost:5000/api/tasks?status=Pending&priority=High"

# Search tasks
curl "http://localhost:5000/api/tasks?search=documentation"

# Sort by due date descending
curl "http://localhost:5000/api/tasks?sortBy=dueDate&sortDescending=true"
```

## Sample Tasks

The API comes pre-loaded with 5 sample tasks:

| ID | Title | Priority | Status |
|----|-------|----------|--------|
| 1 | Complete project documentation | High | InProgress |
| 2 | Review pull requests | Medium | Pending |
| 3 | Fix login bug | High | Completed |
| 4 | Update dependencies | Low | Pending |
| 5 | Write unit tests | Medium | InProgress |

## Task Model

```json
{
  "id": 1,
  "title": "Task title",
  "description": "Task description",
  "priority": "High",
  "status": "Pending",
  "dueDate": "2026-01-15T23:59:59Z",
  "createdAt": "2026-01-06T10:00:00Z",
  "updatedAt": "2026-01-06T10:00:00Z"
}
```

### Priority Values
- `Low` (0)
- `Medium` (1)
- `High` (2)

### Status Values
- `Pending` (0)
- `InProgress` (1)
- `Completed` (2)
- `Cancelled` (3)

## Project Structure

```
task-management/
├── Controllers/
│   └── TasksController.cs    # API endpoints
├── Dtos/
│   ├── ApiResponse.cs        # Standard API response wrapper
│   ├── CreateTaskDto.cs      # Create task request model
│   ├── TaskFilterDto.cs      # Query filter parameters
│   ├── TaskResponseDto.cs    # Task response model
│   └── UpdateTaskDto.cs      # Update task request model
├── Exceptions/
│   └── CustomExceptions.cs   # Custom exception types
├── Middleware/
│   └── GlobalExceptionMiddleware.cs  # Global error handling
├── Models/
│   └── TaskItem.cs           # Task entity model
├── Services/
│   ├── ITaskService.cs       # Service interface
│   └── TaskService.cs        # Service implementation
├── Program.cs                # Application entry point
└── appsettings.json          # Configuration
```

## Testing with HTTP File

If you're using JetBrains Rider or VS Code with REST Client extension, you can use the `task-management.http` file to test the API endpoints directly.



