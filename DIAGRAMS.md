# System Architecture Diagrams

This document contains ASCII diagrams showing the system architecture.

## 🏗️ Clean Architecture Layers

```
┌─────────────────────────────────────────────────────────────┐
│                         API Layer                            │
│  ┌────────────────────────────────────────────────────┐    │
│  │  Controllers (AuthController, TasksController)     │    │
│  │  • HTTP Request/Response handling                  │    │
│  │  • Route mapping                                   │    │
│  │  • Model validation                                │    │
│  └────────────────────────────────────────────────────┘    │
└────────────────────┬────────────────────────────────────────┘
                     │ depends on
┌────────────────────▼────────────────────────────────────────┐
│                  Infrastructure Layer                        │
│  ┌────────────────────────────────────────────────────┐    │
│  │  • DbContext, EF Core Configurations               │    │
│  │  • Repository Implementation                       │    │
│  │  • JWT Token Service                               │    │
│  │  • Password Hasher                                 │    │
│  │  • Notification Factory & Services                 │    │
│  │  • Singleton Config Manager                        │    │
│  └────────────────────────────────────────────────────┘    │
└────────────────────┬────────────────────────────────────────┘
                     │ depends on
┌────────────────────▼────────────────────────────────────────┐
│                  Application Layer                           │
│  ┌────────────────────────────────────────────────────┐    │
│  │  • DTOs (Data Transfer Objects)                    │    │
│  │  • Interfaces (IRepository, IJwtTokenService)      │    │
│  │  • Business Logic Models                           │    │
│  └────────────────────────────────────────────────────┘    │
└────────────────────┬────────────────────────────────────────┘
                     │ depends on
┌────────────────────▼────────────────────────────────────────┐
│                    Domain Layer                              │
│  ┌────────────────────────────────────────────────────┐    │
│  │  • Entities (User, Project, Task)                  │    │
│  │  • Enums (TaskStatus, Priority, UserRole)          │    │
│  │  • Business Rules                                  │    │
│  │  • NO external dependencies                        │    │
│  └────────────────────────────────────────────────────┘    │
└─────────────────────────────────────────────────────────────┘
```

## 🔄 Request Flow

```
HTTP Request → API Layer → Infrastructure → Application → Domain
     ↓
[Authorization]
     ↓
[Controller Action]
     ↓
[Repository/Service]
     ↓
[DbContext/Entity Framework]
     ↓
[PostgreSQL Database]
     ↓
[Response DTO] ← ← ← ← ←
     ↓
[JSON Response]
```

## 🎨 Design Patterns Architecture

### Singleton Pattern
```
┌───────────────────────────────────┐
│  AppConfigurationManager          │
│  ┌─────────────────────────────┐ │
│  │  private static Instance    │ │
│  │  (Lazy<T> for thread safety)│ │
│  └─────────────────────────────┘ │
│         ▲                         │
│         │ Single instance         │
│         │ throughout app          │
└─────────┼─────────────────────────┘
          │
     Application
```

### Factory Pattern
```
┌────────────────────────────────────────┐
│      NotificationFactory               │
│  ┌──────────────────────────────────┐ │
│  │  CreateNotificationService()     │ │
│  └──────────────────────────────────┘ │
└───────┬────────┬──────────┬───────────┘
        │        │          │
        ▼        ▼          ▼
    ┌─────┐  ┌─────┐  ┌──────┐
    │Email│  │ SMS │  │ Push │
    └─────┘  └─────┘  └──────┘
    INotificationService implementations
```

### Repository Pattern
```
┌───────────────────────────────────┐
│      IRepository<T>               │
│  ┌─────────────────────────────┐ │
│  │  GetByIdAsync()             │ │
│  │  GetAllAsync()              │ │
│  │  AddAsync()                 │ │
│  │  UpdateAsync()              │ │
│  │  DeleteAsync()              │ │
│  └─────────────────────────────┘ │
└───────────────┬───────────────────┘
                │ implements
┌───────────────▼───────────────────┐
│      Repository<T>                │
│  ┌─────────────────────────────┐ │
│  │  + Concurrency handling     │ │
│  │  + Error handling           │ │
│  │  + EF Core integration      │ │
│  └─────────────────────────────┘ │
└───────────────────────────────────┘
```

## 🔐 Authentication Flow

```
Client Request
     ↓
[POST /api/auth/register]
     ↓
┌──────────────────┐
│  AuthController  │
│     Register()   │
└────────┬─────────┘
         ↓
┌──────────────────┐
│  PasswordHasher  │ ← Hashes password with PBKDF2
│   HashPassword() │
└────────┬─────────┘
         ↓
┌──────────────────┐
│   DbContext      │ ← Saves user to database
│   SaveChanges()  │
└────────┬─────────┘
         ↓
┌──────────────────┐
│ JwtTokenService  │ ← Generates JWT token
│ GenerateToken()  │
└────────┬─────────┘
         ↓
    [JWT Token]
         ↓
  Return to Client


Subsequent Requests:
     ↓
[GET /api/tasks] + Bearer Token
     ↓
┌──────────────────────┐
│ JWT Middleware       │ ← Validates token
│ Validates signature  │
│ Checks expiration    │
└────────┬─────────────┘
         ↓
    [Authorized]
         ↓
┌──────────────────────┐
│  TasksController     │
│  GetTasks()          │
└──────────────────────┘
```

## 🔄 Optimistic Concurrency Control

```
Time ────────────────────────────────────────────────────►

User A                    User B                   Database
  │                         │                          │
  │ GET /api/tasks/1        │                          │
  ├────────────────────────────────────────────────────►│
  │◄─────────────────────────────────────────────────────┤
  │ Task (RowVersion=1)     │                          │
  │                         │                          │
  │                         │ GET /api/tasks/1         │
  │                         ├─────────────────────────►│
  │                         │◄─────────────────────────┤
  │                         │ Task (RowVersion=1)      │
  │                         │                          │
  │ PUT /api/tasks/1        │                          │
  │ (RowVersion=1)          │                          │
  ├────────────────────────────────────────────────────►│
  │                         │                  ✓ Success│
  │◄─────────────────────────────────────────────────────┤
  │ Updated (RowVersion=2)  │                          │
  │                         │                          │
  │                         │ PUT /api/tasks/1         │
  │                         │ (RowVersion=1) ❌        │
  │                         ├─────────────────────────►│
  │                         │            Conflict!     │
  │                         │◄─────────────────────────┤
  │                         │ 409 Conflict             │
  │                         │ "Record was modified"    │
  │                         │                          │
  │                         │ GET /api/tasks/1 (refresh)│
  │                         ├─────────────────────────►│
  │                         │◄─────────────────────────┤
  │                         │ Task (RowVersion=2)      │
  │                         │                          │
  │                         │ PUT /api/tasks/1         │
  │                         │ (RowVersion=2) ✓         │
  │                         ├─────────────────────────►│
  │                         │            Success       │
  │                         │◄─────────────────────────┤
  │                         │ Updated (RowVersion=3)   │
```

## 📊 Database Schema

```
┌─────────────────┐
│     Users       │
├─────────────────┤
│ Id (PK)         │
│ Email (UNIQUE)  │
│ PasswordHash    │
│ FirstName       │
│ LastName        │
│ Role            │
│ IsActive        │
│ RowVersion      │
└────┬────────────┘
     │ 1
     │ owns
     │ *
┌────▼────────────┐         ┌──────────────────┐
│    Projects     │    *    │  ProjectMembers  │
├─────────────────┤◄────────┤──────────────────┤
│ Id (PK)         │         │ Id (PK)          │
│ Name            │         │ ProjectId (FK)   │
│ Code (UNIQUE)   │         │ UserId (FK)      │
│ OwnerId (FK) ───┼─────┐   │ JoinedAt         │
│ Description     │     │   │ RowVersion       │
│ StartDate       │     │   └──────────────────┘
│ EndDate         │     │
│ IsActive        │     │
│ RowVersion      │     │
└────┬────────────┘     │
     │ 1                │
     │ has              │
     │ *                │
┌────▼────────────┐     │   ┌─────────────────┐
│     Tasks       │     └──►│  (back to Users)│
├─────────────────┤         └─────────────────┘
│ Id (PK)         │
│ Title           │
│ Description     │
│ Status          │         User ───┐
│ Priority        │          1      │
│ ProjectId (FK) ─┼─────┐           │ creates
│ CreatorId (FK) ─┼─────┼───────────┘
│ AssigneeId (FK)─┼─────┘   *
│ DueDate         │
│ CompletedAt     │
│ EstimatedHours  │
│ ActualHours     │
│ RowVersion      │
└────┬────────────┘
     │ 1
     │ has
     │ *
┌────▼────────────┐
│  TaskComments   │
├─────────────────┤
│ Id (PK)         │
│ Content         │
│ TaskId (FK)     │
│ UserId (FK)     │
│ IsEdited        │
│ RowVersion      │
└─────────────────┘
```

## 🐳 Docker Architecture

```
┌─────────────────────────────────────────────────────────┐
│                    Docker Host                           │
│                                                          │
│  ┌────────────────────────────────────────────────┐    │
│  │         taskmanagement_network (bridge)        │    │
│  │                                                 │    │
│  │  ┌──────────────┐  ┌──────────────┐  ┌──────┐│    │
│  │  │              │  │              │  │      ││    │
│  │  │     API      │  │  PostgreSQL  │  │PgAdmin││   │
│  │  │              │  │              │  │      ││    │
│  │  │ Port: 5000   │  │ Port: 5432   │  │5050  ││    │
│  │  │              │  │              │  │      ││    │
│  │  │.NET 8 Runtime│  │  postgres:16 │  │      ││    │
│  │  │              │  │              │  │      ││    │
│  │  └──────┬───────┘  └──────┬───────┘  └──────┘│    │
│  │         │                 │                   │    │
│  │         └────────┬────────┘                   │    │
│  │                  │                            │    │
│  │         Connection via hostname "postgres"    │    │
│  └──────────────────────────────────────────────┘    │
│                                                        │
│  ┌──────────────────────────────────────────────┐    │
│  │           Volumes                             │    │
│  │  • postgres_data (persists database)          │    │
│  └──────────────────────────────────────────────┘    │
└─────────────────────────────────────────────────────────┘

External Access:
  ↓                    ↓                     ↓
localhost:5000   localhost:5432      localhost:5050
(Swagger UI)     (PostgreSQL)        (PgAdmin)
```

## 🔁 Notification System Flow

```
┌──────────────────┐
│  TasksController │
│  CreateTask()    │
└────────┬─────────┘
         │
         ▼
┌──────────────────────────┐
│  if (task.AssigneeId)    │
│  send notification       │
└────────┬─────────────────┘
         │
         ▼
┌──────────────────────────┐
│  NotificationFactory     │
│  CreateService(type)     │
└────────┬─────────────────┘
         │
     ┌───┴────┬──────────┐
     │        │          │
     ▼        ▼          ▼
┌────────┐┌────────┐┌─────────┐
│ Email  ││  SMS   ││  Push   │
│Service ││Service ││ Service │
└────────┘└────────┘└─────────┘
     │        │          │
     └────────┴──────────┘
              │
              ▼
    ┌──────────────────┐
    │  Notification    │
    │  Sent            │
    └──────────────────┘
              │
              ▼
    ┌──────────────────┐
    │  Log Entry       │
    │  Created         │
    └──────────────────┘
```

## 📈 Scalability Considerations

```
Current (Monolithic):
┌─────────────────────────┐
│    Single Server        │
│  ┌──────────────────┐  │
│  │   API Layer      │  │
│  ├──────────────────┤  │
│  │ Infrastructure   │  │
│  ├──────────────────┤  │
│  │  Application     │  │
│  ├──────────────────┤  │
│  │    Domain        │  │
│  └──────────────────┘  │
└───────┬─────────────────┘
        │
┌───────▼─────────────────┐
│    PostgreSQL           │
└─────────────────────────┘


Future (Microservices):
┌──────────┐  ┌──────────┐  ┌──────────┐
│   Auth   │  │  Tasks   │  │ Projects │
│ Service  │  │ Service  │  │ Service  │
└────┬─────┘  └────┬─────┘  └────┬─────┘
     │             │             │
     └──────┬──────┴──────┬──────┘
            │             │
       ┌────▼─────┐  ┌────▼─────┐
       │PostgreSQL│  │PostgreSQL│
       │  (Auth)  │  │ (Tasks)  │
       └──────────┘  └──────────┘
```

---

**These diagrams provide a visual representation of the system architecture and design patterns used in the Task Management System.** 📊
