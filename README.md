# Task Management System API

A professional .NET 8 backend application demonstrating clean architecture, design patterns, and best practices.

## 🎯 Project Theme

**Task Management System** - A comprehensive platform for managing projects, tasks, team members, and workflows with real-time collaboration features.

## ✨ Features

### Core Functionality
- **User Management** - Registration, authentication, and profile management
- **Project Management** - Create and organize projects with team members
- **Task Management** - Full CRUD operations for tasks with assignments
- **Team Collaboration** - Project memberships and task assignments
- **Comments System** - Discussion threads on tasks

### Design Patterns Implemented

1. **Singleton Pattern** - `AppConfigurationManager`
   - Thread-safe configuration management
   - Centralized access to application settings

2. **Factory Pattern** - `NotificationFactory`
   - Creates notification services (Email, SMS, Push)
   - Easy to extend with new notification types

3. **Repository Pattern** - `Repository<T>`
   - Generic data access layer
   - Abstraction over Entity Framework

### Security & Authentication
- **JWT Token Authentication**
  - Secure access and refresh tokens
  - Role-based authorization
  - Token validation middleware

- **Password Security**
  - PBKDF2 hashing with 100,000 iterations
  - Salt generation using cryptographic RNG
  - Industry-standard security practices

### Concurrency Control
- **Optimistic Concurrency**
  - Row versioning on all entities
  - Automatic conflict detection
  - User-friendly error messages
  - Prevents lost updates in multi-user scenarios

### API Documentation
- **Swagger/OpenAPI**
  - Interactive API documentation
  - JWT authentication testing
  - Request/response examples
  - Available at root URL in development

## 🏗️ Architecture

### Clean Architecture Layers

```
TaskManagement/
├── Domain/              # Entities, Enums, Core Business Logic
├── Application/         # DTOs, Interfaces, Business Rules
├── Infrastructure/      # EF Core, Auth, Notifications, Repositories
└── API/                # Controllers, Middleware, Configuration
```

### Technology Stack

- **.NET 8** - Latest LTS framework
- **Entity Framework Core 8** - ORM with PostgreSQL
- **PostgreSQL 16** - Relational database
- **JWT** - Authentication & authorization
- **Swagger** - API documentation
- **Docker** - Containerization

## 🚀 Getting Started

### Prerequisites
- .NET 8 SDK
- Docker Desktop
- PostgreSQL (or use Docker)

### Quick Start with Docker

1. **Clone and navigate to the project:**
```powershell
cd d:\GithubProjects\PracticeBackend
```

2. **Start all services:**
```powershell
docker-compose up -d
```

This will start:
- PostgreSQL database (port 5432)
- .NET API (port 5000)
- PgAdmin (port 5050) - optional database management tool

3. **Access the API:**
- Swagger UI: http://localhost:5000
- API Base URL: http://localhost:5000/api
- PgAdmin: http://localhost:5050 (admin@taskmanagement.com / admin)

### Local Development

1. **Restore dependencies:**
```powershell
dotnet restore
```

2. **Update database connection string in `appsettings.Development.json`**

3. **Run migrations:**
```powershell
cd src/TaskManagement.API
dotnet ef database update --project ../TaskManagement.Infrastructure
```

4. **Run the application:**
```powershell
dotnet run --project src/TaskManagement.API
```

## 📡 API Endpoints

### Authentication
- `POST /api/auth/register` - Register new user
- `POST /api/auth/login` - Login with credentials
- `GET /api/auth/me` - Get current user profile

### Projects
- `GET /api/projects` - List all projects
- `GET /api/projects/{id}` - Get project details
- `POST /api/projects` - Create new project
- `PUT /api/projects/{id}` - Update project
- `DELETE /api/projects/{id}` - Delete project

### Tasks
- `GET /api/tasks` - List all tasks (with filters)
- `GET /api/tasks/{id}` - Get task details
- `POST /api/tasks` - Create new task
- `PUT /api/tasks/{id}` - Update task
- `DELETE /api/tasks/{id}` - Delete task

## 🔐 Authentication Flow

1. Register a user via `/api/auth/register`
2. Login via `/api/auth/login` to receive JWT token
3. Include token in subsequent requests: `Authorization: Bearer {token}`
4. Swagger UI: Click "Authorize" button and enter: `Bearer {token}`

## 🎨 Design Patterns Details

### 1. Singleton - Configuration Manager
```csharp
var config = AppConfigurationManager.Instance;
string dbConnection = config.GetConnectionString("DefaultConnection");
```

### 2. Factory - Notification Services
```csharp
var emailService = notificationFactory.CreateNotificationService(NotificationType.Email);
await emailService.SendAsync(recipient, subject, message);
```

### 3. Repository - Data Access
```csharp
var taskRepo = new Repository<TaskItem>(context);
var task = await taskRepo.GetByIdAsync(taskId);
await taskRepo.UpdateAsync(task);
```

## 🔄 Concurrency Handling

All entities have `RowVersion` property for optimistic concurrency:

```csharp
try {
    await context.SaveChangesAsync();
}
catch (DbUpdateConcurrencyException) {
    // Handle conflict - inform user to refresh
}
```

When two users modify the same record:
1. First save succeeds
2. Second save throws `DbUpdateConcurrencyException`
3. API returns 409 Conflict with friendly message
4. User refreshes data and retries

## 📦 Database Schema

### Key Entities
- **Users** - Authentication and user profiles
- **Projects** - Project organization with owners
- **ProjectMembers** - Many-to-many project membership
- **Tasks** - Work items with status and priority
- **TaskComments** - Discussion threads

### Relationships
- One-to-Many: User → Projects (as owner)
- Many-to-Many: Users ↔ Projects (via ProjectMembers)
- One-to-Many: Project → Tasks
- Many-to-One: Task → User (assignee)
- One-to-Many: Task → Comments

## 🛠️ Best Practices Implemented

1. **Clean Architecture** - Separation of concerns
2. **SOLID Principles** - Especially SRP and DIP
3. **Async/Await** - Non-blocking operations
4. **Dependency Injection** - Loose coupling
5. **Configuration Management** - Environment-specific settings
6. **Logging** - Structured logging with context
7. **Validation** - Data annotations and FluentValidation ready
8. **Error Handling** - Consistent error responses
9. **Security** - Secure password hashing, JWT
10. **Database Indexing** - Optimized queries
11. **Nullable Reference Types** - Null safety
12. **Row Versioning** - Optimistic concurrency

## 🧪 Testing Scenarios

### Concurrency Test
1. User A fetches task X
2. User B fetches task X
3. User A updates task X (succeeds)
4. User B updates task X (fails with 409 Conflict)

### Notification Test
1. Create task with assignee
2. Factory creates EmailNotificationService
3. Email notification sent to assignee
4. Check logs for notification confirmation

## 📝 Environment Variables

Key settings in `appsettings.json`:
- `ConnectionStrings:DefaultConnection` - Database connection
- `JwtSettings:Secret` - JWT signing key (change in production!)
- `JwtSettings:ExpirationInMinutes` - Token lifetime

## 🐳 Docker Commands

```powershell
# Start services
docker-compose up -d

# View logs
docker-compose logs -f api

# Stop services
docker-compose down

# Rebuild and start
docker-compose up -d --build

# Remove volumes (reset database)
docker-compose down -v
```

## 📚 Next Steps

Potential enhancements:
- Add unit and integration tests
- Implement CQRS with MediatR
- Add Redis caching
- Implement SignalR for real-time updates
- Add file upload for task attachments
- Implement audit logging
- Add health checks
- Set up CI/CD pipeline

## 🤝 Contributing

This is a demonstration project showcasing best practices for .NET backend development.

## 📊 Project Statistics

- **Total Files:** 78+
- **Lines of Code:** 3,500+
- **Projects:** 4 (Domain, Application, Infrastructure, API)
- **Design Patterns:** 5 (Singleton, Factory, Repository, DI, MVC)
- **Endpoints:** 11 RESTful API endpoints
- **Documentation Pages:** 7 comprehensive guides

## 📖 Documentation

- **README.md** - This file (project overview)
- **QUICKSTART.md** - Step-by-step setup guide
- **ARCHITECTURE.md** - Design patterns and best practices explained
- **COMMANDS.md** - Command reference and troubleshooting
- **DIAGRAMS.md** - Visual architecture diagrams
- **PROJECT_SUMMARY.md** - Complete project summary and checklist
- **setup-check.ps1** - Environment verification script

## 📄 License

This project is for educational purposes.

---

**Built with .NET 8, Entity Framework Core, PostgreSQL, and Docker** 🚀

**See PROJECT_SUMMARY.md for complete project details and checklist!**