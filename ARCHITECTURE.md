# Architecture & Design Patterns Guide

This document explains the architectural decisions, design patterns, and best practices implemented in the Task Management System.

## 🏗️ Clean Architecture

The solution follows Clean Architecture principles with clear separation of concerns:

### Layer Dependencies
```
API → Infrastructure → Application → Domain
                     ↓
                   Domain
```

**Domain Layer** (innermost)
- No dependencies on other layers
- Contains business entities and core logic
- Pure C# classes with business rules

**Application Layer**
- Depends only on Domain
- Contains interfaces and DTOs
- Defines application business rules
- Technology-agnostic

**Infrastructure Layer**
- Depends on Application and Domain
- Implements interfaces from Application
- Contains EF Core, authentication, notifications
- Technology-specific implementations

**API Layer** (outermost)
- Depends on all other layers
- Entry point for HTTP requests
- Configures dependency injection
- Handles HTTP concerns

## 🎨 Design Patterns Implemented

### 1. Singleton Pattern

**Implementation:** `AppConfigurationManager`

**Location:** `Infrastructure/Configuration/AppConfigurationManager.cs`

**Purpose:** Provide a single, thread-safe instance of configuration manager throughout the application lifecycle.

**Key Features:**
```csharp
public sealed class AppConfigurationManager
{
    // Lazy initialization ensures thread safety
    private static readonly Lazy<AppConfigurationManager> _instance = 
        new Lazy<AppConfigurationManager>(() => new AppConfigurationManager());
    
    // Private constructor prevents external instantiation
    private AppConfigurationManager() { }
    
    // Public static accessor
    public static AppConfigurationManager Instance => _instance.Value;
    
    // Lock for thread-safe configuration updates
    private readonly object _lock = new object();
}
```

**Benefits:**
- ✅ Single source of truth for configuration
- ✅ Thread-safe without performance penalty
- ✅ Lazy initialization (created only when needed)
- ✅ No dependency injection required for access

**Usage:**
```csharp
var config = AppConfigurationManager.Instance;
string connectionString = config.GetConnectionString("DefaultConnection");
var jwtSettings = config.GetSection<JwtSettings>("JwtSettings");
```

---

### 2. Factory Pattern

**Implementation:** `NotificationFactory`

**Location:** `Infrastructure/Notifications/NotificationFactory.cs`

**Purpose:** Create appropriate notification service instances based on notification type without exposing creation logic.

**Structure:**
```csharp
public class NotificationFactory
{
    private readonly IServiceProvider _serviceProvider;
    
    public INotificationService CreateNotificationService(NotificationType type)
    {
        return type switch
        {
            NotificationType.Email => GetService<EmailNotificationService>(),
            NotificationType.Sms => GetService<SmsNotificationService>(),
            NotificationType.Push => GetService<PushNotificationService>(),
            _ => throw new ArgumentException($"Unsupported type: {type}")
        };
    }
}
```

**Concrete Implementations:**
- `EmailNotificationService` - Email notifications
- `SmsNotificationService` - SMS notifications  
- `PushNotificationService` - Push notifications

**Benefits:**
- ✅ Encapsulates object creation logic
- ✅ Easy to add new notification types
- ✅ Clients don't need to know concrete classes
- ✅ Works seamlessly with DI container

**Usage:**
```csharp
var factory = new NotificationFactory(serviceProvider);
var emailService = factory.CreateNotificationService(NotificationType.Email);
await emailService.SendAsync(recipient, subject, message);
```

**Extensibility Example:**
To add Slack notifications:
1. Create `SlackNotificationService : INotificationService`
2. Add `Slack` to `NotificationType` enum
3. Add case to factory switch statement
4. Register in DI container

---

### 3. Repository Pattern

**Implementation:** `Repository<T>`

**Location:** `Infrastructure/Repositories/Repository.cs`

**Purpose:** Abstract data access logic and provide a collection-like interface for domain entities.

**Generic Repository:**
```csharp
public class Repository<T> : IRepository<T> where T : class
{
    protected readonly ApplicationDbContext _context;
    protected readonly DbSet<T> _dbSet;
    
    public virtual async Task<T?> GetByIdAsync(Guid id)
    public virtual async Task<IEnumerable<T>> GetAllAsync()
    public virtual async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate)
    public virtual async Task<T> AddAsync(T entity)
    public virtual async Task UpdateAsync(T entity)
    public virtual async Task DeleteAsync(T entity)
    public virtual async Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate)
}
```

**Benefits:**
- ✅ Separates business logic from data access
- ✅ Centralized data access logic
- ✅ Easy to mock for unit testing
- ✅ Consistent error handling
- ✅ Built-in concurrency handling

**Concurrency Handling:**
```csharp
public virtual async Task UpdateAsync(T entity)
{
    _dbSet.Update(entity);
    try
    {
        await _context.SaveChangesAsync();
    }
    catch (DbUpdateConcurrencyException ex)
    {
        throw new InvalidOperationException(
            "Record was modified by another user. Please refresh.", ex);
    }
}
```

**Usage:**
```csharp
public class TaskService
{
    private readonly IRepository<TaskItem> _taskRepository;
    
    public async Task<TaskItem> GetTaskAsync(Guid id)
    {
        return await _taskRepository.GetByIdAsync(id);
    }
    
    public async Task<IEnumerable<TaskItem>> GetPendingTasksAsync()
    {
        return await _taskRepository.FindAsync(t => t.Status == TaskStatus.Todo);
    }
}
```

---

### 4. Dependency Injection Pattern

**Implementation:** Built-in .NET DI Container

**Location:** `API/Program.cs`

**Purpose:** Achieve loose coupling and enable testability through constructor injection.

**Configuration:**
```csharp
// Repositories
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

// Authentication services
builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();
builder.Services.AddScoped<IPasswordHasher, PasswordHasher>();

// Notification services
builder.Services.AddScoped<EmailNotificationService>();
builder.Services.AddScoped<SmsNotificationService>();
builder.Services.AddScoped<PushNotificationService>();
builder.Services.AddScoped<NotificationFactory>();

// Singleton configuration
builder.Services.AddSingleton<IAppConfigurationManager>(
    AppConfigurationManager.Instance);
```

**Service Lifetimes:**
- **Transient:** Created each time they're requested
- **Scoped:** Created once per request
- **Singleton:** Created once for application lifetime

**Benefits:**
- ✅ Loose coupling between components
- ✅ Easy to swap implementations
- ✅ Testability through mocking
- ✅ Centralized configuration

---

### 5. MVC (Model-View-Controller) Pattern

**Implementation:** ASP.NET Core MVC

**Structure:**
- **Models:** DTOs in `Application/DTOs/`
- **Views:** Not applicable (API returns JSON)
- **Controllers:** `API/Controllers/`

**Controller Example:**
```csharp
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TasksController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly NotificationFactory _notificationFactory;
    
    // Constructor injection
    public TasksController(
        ApplicationDbContext context,
        NotificationFactory notificationFactory)
    {
        _context = context;
        _notificationFactory = notificationFactory;
    }
    
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TaskDto>>> GetTasks()
    {
        // Controller orchestrates the request
    }
}
```

**Benefits:**
- ✅ Clear separation of concerns
- ✅ RESTful API design
- ✅ Attribute-based routing
- ✅ Built-in model validation

---

## 🔒 Security Best Practices

### 1. Password Hashing

**Implementation:** PBKDF2 with SHA256

**Location:** `Infrastructure/Authentication/PasswordHasher.cs`

**Configuration:**
```csharp
private const int SaltSize = 32;      // 256 bits
private const int HashSize = 32;      // 256 bits  
private const int Iterations = 100000; // OWASP recommendation
```

**Process:**
1. Generate random salt using `RandomNumberGenerator`
2. Derive key using PBKDF2 with 100,000 iterations
3. Combine salt and hash for storage
4. Verification uses same process with stored salt

**Why PBKDF2?**
- ✅ Industry standard (NIST approved)
- ✅ Configurable iteration count
- ✅ Resistant to brute-force attacks
- ✅ Built into .NET framework

---

### 2. JWT Authentication

**Implementation:** ASP.NET Core JWT Bearer

**Location:** `Infrastructure/Authentication/JwtTokenService.cs`

**Token Structure:**
```csharp
var claims = new[]
{
    new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
    new Claim(JwtRegisteredClaimNames.Email, user.Email),
    new Claim(ClaimTypes.Role, user.Role.ToString()),
    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
};

var token = new JwtSecurityToken(
    issuer: _jwtSettings.Issuer,
    audience: _jwtSettings.Audience,
    claims: claims,
    expires: DateTime.UtcNow.AddMinutes(60),
    signingCredentials: credentials
);
```

**Security Features:**
- ✅ HMAC-SHA256 signing
- ✅ Token expiration (1 hour)
- ✅ Refresh token support (7 days)
- ✅ Role-based claims
- ✅ Unique token ID (jti)

**Configuration:**
```json
"JwtSettings": {
  "Secret": "YourSuperSecretKeyThatIsAtLeast32CharactersLong!",
  "Issuer": "TaskManagementAPI",
  "Audience": "TaskManagementClient",
  "ExpirationInMinutes": 60
}
```

---

### 3. Authorization

**Implementation:** Role-based and Policy-based

**Usage:**
```csharp
// Require authentication
[Authorize]
public class TasksController : ControllerBase { }

// Allow anonymous
[AllowAnonymous]
public async Task<ActionResult> Login() { }

// Require specific role
[Authorize(Roles = "Admin")]
public async Task<ActionResult> DeleteUser() { }
```

---

## 🔄 Concurrency Control

### Optimistic Concurrency with Row Versioning

**Implementation:** Entity Framework Core row versioning

**Entity Base Class:**
```csharp
public abstract class BaseEntity
{
    public Guid Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public byte[] RowVersion { get; set; } = null!; // Concurrency token
}
```

**Configuration:**
```csharp
builder.Property(e => e.RowVersion)
    .IsRowVersion(); // Automatically managed by EF Core
```

**How It Works:**
1. User A fetches record (RowVersion = 1)
2. User B fetches same record (RowVersion = 1)
3. User A updates record → RowVersion becomes 2
4. User B tries to update with RowVersion = 1
5. Database detects mismatch → `DbUpdateConcurrencyException`
6. API returns 409 Conflict

**Handling in Repository:**
```csharp
try
{
    await _context.SaveChangesAsync();
}
catch (DbUpdateConcurrencyException ex)
{
    throw new InvalidOperationException(
        "Record was modified by another user. Please refresh.", ex);
}
```

**Controller Response:**
```csharp
catch (DbUpdateConcurrencyException)
{
    return Conflict(new { 
        message = "Record was modified by another user. Please refresh." 
    });
}
```

**Why Optimistic Concurrency?**
- ✅ Better performance (no locks)
- ✅ Suitable for web applications
- ✅ Scales well
- ✅ Users are notified of conflicts

**Alternative: Pessimistic Concurrency**
- Uses database locks
- Blocks other users during updates
- Not implemented (less suitable for web APIs)

---

## 📊 Database Design

### Entity Relationships

**User Relationships:**
```
User 1───* Projects (as owner)
User *───* Projects (as member, via ProjectMembers)
User 1───* Tasks (as creator)
User 1───* Tasks (as assignee)
User 1───* TaskComments
```

**Project Relationships:**
```
Project 1───* Tasks
Project 1───* ProjectMembers
```

**Task Relationships:**
```
Task 1───* TaskComments
```

### Indexes

**Strategic Indexes for Performance:**
```csharp
// Unique indexes
builder.HasIndex(u => u.Email).IsUnique();
builder.HasIndex(p => p.Code).IsUnique();

// Composite index for project members
builder.HasIndex(pm => new { pm.ProjectId, pm.UserId }).IsUnique();

// Query optimization indexes
builder.HasIndex(t => t.Status);
builder.HasIndex(t => t.Priority);
builder.HasIndex(t => t.AssigneeId);
builder.HasIndex(t => t.ProjectId);
```

**Why These Indexes?**
- Email/Code: Frequent lookups, enforce uniqueness
- Status/Priority: Common filter conditions
- Foreign keys: Optimize join operations

---

## 🎯 SOLID Principles

### Single Responsibility Principle (SRP)
Each class has one reason to change:
- `JwtTokenService` - Only JWT operations
- `PasswordHasher` - Only password hashing
- `Repository<T>` - Only data access
- Controllers - Only HTTP handling

### Open/Closed Principle (OCP)
Open for extension, closed for modification:
- `NotificationFactory` - Add new notification types without modifying factory
- `Repository<T>` - Can be extended for specific repositories

### Liskov Substitution Principle (LSP)
Derived classes can substitute base classes:
- All notification services implement `INotificationService`
- Can swap implementations without breaking code

### Interface Segregation Principle (ISP)
Clients shouldn't depend on unused interfaces:
- `INotificationService` - Simple, focused interface
- `IRepository<T>` - Only necessary data operations

### Dependency Inversion Principle (DIP)
Depend on abstractions, not concretions:
- Controllers depend on `IRepository<T>`, not concrete `Repository<T>`
- Services depend on interfaces, not implementations

---

## 📝 Additional Best Practices

### 1. Async/Await Throughout
All I/O operations are asynchronous:
```csharp
public async Task<TaskItem> CreateTaskAsync(CreateTaskDto dto)
{
    var task = new TaskItem { ... };
    await _context.Tasks.AddAsync(task);
    await _context.SaveChangesAsync();
    return task;
}
```

### 2. Nullable Reference Types
Enabled for compile-time null safety:
```csharp
public string Email { get; set; } = string.Empty; // Never null
public User? Assignee { get; set; }               // Nullable
```

### 3. DTOs for API Boundaries
Never expose entities directly:
```csharp
// ❌ Bad - exposes internal structure
public Task<User> GetUser() { }

// ✅ Good - controlled exposure
public Task<UserDto> GetUser() { }
```

### 4. Validation
Data annotations for basic validation:
```csharp
[Required]
[EmailAddress]
public string Email { get; set; }

[Range(0, 1000)]
public int EstimatedHours { get; set; }
```

### 5. Logging
Structured logging with context:
```csharp
_logger.LogInformation(
    "Task created: {TaskId} by user {UserId}", 
    task.Id, userId);
```

### 6. Configuration Management
Environment-specific settings:
- `appsettings.json` - Default settings
- `appsettings.Development.json` - Dev overrides
- Environment variables - Production secrets

### 7. Docker Support
Multi-stage Dockerfile for optimal image size:
```dockerfile
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
# Build steps...

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
# Runtime only (smaller image)
```

---

## 🧪 Testing Considerations

The architecture is designed for testability:

**Unit Testing:**
```csharp
[Fact]
public async Task CreateTask_ValidInput_ReturnsTask()
{
    // Arrange
    var mockRepo = new Mock<IRepository<TaskItem>>();
    var service = new TaskService(mockRepo.Object);
    
    // Act
    var result = await service.CreateTaskAsync(dto);
    
    // Assert
    Assert.NotNull(result);
    mockRepo.Verify(r => r.AddAsync(It.IsAny<TaskItem>()), Times.Once);
}
```

**Integration Testing:**
- Use WebApplicationFactory
- In-memory database or test container
- Test entire request pipeline

---

## 📚 Further Reading

- [Clean Architecture by Robert C. Martin](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)
- [Design Patterns: Gang of Four](https://en.wikipedia.org/wiki/Design_Patterns)
- [SOLID Principles](https://en.wikipedia.org/wiki/SOLID)
- [Microsoft .NET Architecture Guides](https://dotnet.microsoft.com/learn/dotnet/architecture-guides)

---

**This architecture provides a solid foundation for building scalable, maintainable enterprise applications.** 🚀
