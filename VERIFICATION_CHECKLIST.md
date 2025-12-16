# ✅ Verification Checklist

Use this checklist to verify all features are working correctly.

## 🔧 Pre-flight Checks

- [ ] .NET 8 SDK installed (`dotnet --version`)
- [ ] Docker Desktop installed and running
- [ ] Docker Compose available (`docker-compose --version`)
- [ ] Ports 5000, 5432, and 5050 are available
- [ ] Project files downloaded/cloned

## 🚀 Startup Verification

### Docker Startup
- [ ] Run `docker-compose up -d`
- [ ] All 3 containers start successfully
  - [ ] taskmanagement_api
  - [ ] taskmanagement_postgres
  - [ ] taskmanagement_pgadmin
- [ ] No error messages in logs (`docker-compose logs`)
- [ ] API container is healthy (`docker ps`)

### API Accessibility
- [ ] Swagger UI loads at http://localhost:5000
- [ ] Swagger shows all endpoints
- [ ] Swagger "Authorize" button is visible
- [ ] No 404 or 500 errors on page load

## 🔐 Authentication Tests

### User Registration
- [ ] Can access POST `/api/auth/register` endpoint
- [ ] Registration with valid data succeeds
- [ ] Returns 200 OK status
- [ ] Response includes:
  - [ ] `accessToken`
  - [ ] `refreshToken`
  - [ ] `user` object with details
- [ ] Password is NOT visible in response
- [ ] Duplicate email returns error (400 Bad Request)

**Test Data:**
```json
{
  "email": "test@example.com",
  "password": "SecurePass123!",
  "firstName": "Test",
  "lastName": "User",
  "role": 0
}
```

### User Login
- [ ] Can access POST `/api/auth/login` endpoint
- [ ] Login with registered credentials succeeds
- [ ] Returns JWT token
- [ ] Invalid credentials return 401 Unauthorized
- [ ] Token format is valid (JWT structure)

**Test Data:**
```json
{
  "email": "test@example.com",
  "password": "SecurePass123!"
}
```

### JWT Authorization
- [ ] Can authorize in Swagger UI with: `Bearer YOUR_TOKEN`
- [ ] GET `/api/auth/me` returns current user info
- [ ] Protected endpoints work with token
- [ ] Protected endpoints return 401 without token
- [ ] Expired token returns 401

## 📁 Project Management Tests

### Create Project
- [ ] POST `/api/projects` creates project
- [ ] Returns 201 Created status
- [ ] Returns created project with ID
- [ ] Project appears in database
- [ ] Owner is set to current user

**Test Data:**
```json
{
  "name": "Test Project",
  "description": "My test project",
  "code": "TEST-001",
  "startDate": "2024-01-01",
  "endDate": "2024-12-31"
}
```

### Get Projects
- [ ] GET `/api/projects` returns project list
- [ ] Returns 200 OK status
- [ ] Shows created project
- [ ] Owner name is populated
- [ ] Timestamps are present

### Update Project
- [ ] PUT `/api/projects/{id}` updates project
- [ ] Returns updated project
- [ ] Changes are persisted
- [ ] `UpdatedAt` timestamp is set

### Delete Project
- [ ] DELETE `/api/projects/{id}` removes project
- [ ] Returns 204 No Content
- [ ] Project is removed from database
- [ ] Associated tasks are deleted (cascade)

## 📝 Task Management Tests

### Create Task
- [ ] POST `/api/tasks` creates task
- [ ] Returns 201 Created status
- [ ] Task has default status (Todo)
- [ ] Creator is set to current user
- [ ] Task appears in project

**Test Data:**
```json
{
  "title": "Test Task",
  "description": "My test task",
  "projectId": "PROJECT_ID_HERE",
  "priority": 2,
  "estimatedHours": 5
}
```

### Get Tasks
- [ ] GET `/api/tasks` returns task list
- [ ] Filter by project works (`?projectId=xxx`)
- [ ] Filter by status works (`?status=0`)
- [ ] Returns related data (project name, assignee)

### Update Task
- [ ] PUT `/api/tasks/{id}` updates task
- [ ] Can change status
- [ ] Can change priority
- [ ] Can assign to user
- [ ] `CompletedAt` is set when status = Done

### Assign Task (Tests Notification)
- [ ] Create task with `assigneeId`
- [ ] Check logs for notification message
- [ ] Log shows "Sending email to..."
- [ ] Log shows "Email sent successfully"

## 🔄 Concurrency Control Tests

### Setup
- [ ] Register two users (User A, User B)
- [ ] User A creates a project
- [ ] User A creates a task
- [ ] Add User B to project (as member)

### Test Concurrent Update
- [ ] User A gets task (note RowVersion)
- [ ] User B gets same task (same RowVersion)
- [ ] User A updates task successfully
- [ ] User B tries to update same task
- [ ] User B receives 409 Conflict error
- [ ] Error message mentions "modified by another user"
- [ ] User B refreshes and gets updated data
- [ ] User B can now update successfully

**This is the key test for multi-user scenarios!**

## 🎨 Design Pattern Verification

### Singleton Pattern
- [ ] `AppConfigurationManager.Instance` works
- [ ] Same instance returned each time
- [ ] Configuration values accessible
- [ ] Thread-safe behavior

**Test in code:**
```csharp
var config1 = AppConfigurationManager.Instance;
var config2 = AppConfigurationManager.Instance;
// config1 == config2 (same instance)
```

### Factory Pattern
- [ ] `NotificationFactory` creates services
- [ ] Email service created correctly
- [ ] SMS service created correctly
- [ ] Push service created correctly
- [ ] Can switch between types easily

**Check logs when creating tasks with assignees**

### Repository Pattern
- [ ] `Repository<T>` works for all entities
- [ ] GetByIdAsync returns entities
- [ ] GetAllAsync returns collections
- [ ] UpdateAsync handles concurrency
- [ ] Error handling works

## 📊 Database Verification

### PostgreSQL Connection
- [ ] Can connect to database
- [ ] Database "TaskManagementDb" exists
- [ ] All tables are created:
  - [ ] Users
  - [ ] Projects
  - [ ] ProjectMembers
  - [ ] Tasks
  - [ ] TaskComments

**Connect with:**
```powershell
docker exec -it taskmanagement_postgres psql -U postgres -d TaskManagementDb
\dt
```

### Data Integrity
- [ ] User passwords are hashed (not plain text)
- [ ] Email addresses are unique
- [ ] Project codes are unique
- [ ] Foreign keys work correctly
- [ ] Cascade deletes work

**Check hashed passwords:**
```sql
SELECT "Email", "PasswordHash" FROM "Users";
```

### Row Versioning
- [ ] All entities have `RowVersion` column
- [ ] RowVersion values are generated
- [ ] RowVersion changes on update

**Check row versions:**
```sql
SELECT "Id", "Title", encode("RowVersion", 'hex') FROM "Tasks";
```

## 🔔 Notification System Tests

### Email Notifications
- [ ] EmailNotificationService instantiates
- [ ] SendAsync method works
- [ ] Logs show email sent message
- [ ] Recipient address is correct

### SMS Notifications
- [ ] SmsNotificationService instantiates
- [ ] SendAsync method works
- [ ] Logs show SMS sent message

### Push Notifications
- [ ] PushNotificationService instantiates
- [ ] SendAsync method works
- [ ] Logs show push notification sent

### Factory Usage
- [ ] Factory creates correct service type
- [ ] Can switch types dynamically
- [ ] Services are retrieved from DI container

## 🐳 Docker Verification

### Container Health
- [ ] All containers running (`docker ps`)
- [ ] No containers restarting repeatedly
- [ ] API container shows "healthy" status
- [ ] PostgreSQL accepting connections

### Networking
- [ ] Containers can communicate
- [ ] API connects to PostgreSQL via hostname
- [ ] Port mappings work correctly

### Volumes
- [ ] PostgreSQL data persists
- [ ] Data survives container restart
- [ ] Volume shows in `docker volume ls`

## 📖 Documentation Check

- [ ] README.md is comprehensive
- [ ] QUICKSTART.md has setup instructions
- [ ] ARCHITECTURE.md explains patterns
- [ ] COMMANDS.md has useful commands
- [ ] DIAGRAMS.md has visual aids
- [ ] All code files have XML comments
- [ ] Swagger descriptions are clear

## 🛡️ Security Verification

### Password Security
- [ ] Passwords are hashed with PBKDF2
- [ ] Salts are randomly generated
- [ ] 100,000 iterations used
- [ ] Plain text passwords never stored
- [ ] Password verification works

### JWT Security
- [ ] Tokens are signed with secret
- [ ] Tokens have expiration
- [ ] Claims include user ID and role
- [ ] Signature is validated
- [ ] Invalid tokens are rejected

### Authorization
- [ ] Protected endpoints require authentication
- [ ] Unauthorized requests return 401
- [ ] Role-based access can be implemented
- [ ] User can only access own data (where applicable)

## ⚡ Performance Checks

### Response Times
- [ ] Register: < 1 second
- [ ] Login: < 500ms
- [ ] Get projects: < 500ms
- [ ] Create task: < 500ms
- [ ] Update task: < 500ms

### Database Queries
- [ ] Indexes are created
- [ ] No N+1 query problems
- [ ] Includes used for navigation properties
- [ ] Queries are async

### Memory Usage
- [ ] API container < 500MB memory
- [ ] PostgreSQL container < 200MB memory
- [ ] No memory leaks observed

## 🧪 Error Handling Tests

### Validation Errors
- [ ] Invalid email format returns 400
- [ ] Missing required fields return 400
- [ ] Invalid data types return 400
- [ ] Validation messages are clear

### Not Found Errors
- [ ] Non-existent ID returns 404
- [ ] Helpful error message provided

### Conflict Errors
- [ ] Duplicate email returns 400
- [ ] Duplicate project code returns 400
- [ ] Concurrency conflicts return 409

### Server Errors
- [ ] Database errors are caught
- [ ] Stack traces not exposed to client
- [ ] Errors are logged

## 📈 Scalability Considerations

- [ ] Async/await used throughout
- [ ] Database connections are properly managed
- [ ] No blocking operations
- [ ] Stateless API (can scale horizontally)
- [ ] Connection strings externalized

## ✨ Code Quality

### Best Practices
- [ ] SOLID principles followed
- [ ] Dependency injection used
- [ ] Interfaces for abstractions
- [ ] Proper error handling
- [ ] Logging in place

### Clean Code
- [ ] Meaningful variable names
- [ ] Methods are focused
- [ ] Classes have single responsibility
- [ ] No code duplication
- [ ] Comments where necessary

### C# Features
- [ ] Nullable reference types enabled
- [ ] Modern C# syntax used
- [ ] Pattern matching used
- [ ] Records/DTOs are immutable-friendly

## 🎓 Learning Objectives Met

- [ ] Understand Clean Architecture
- [ ] Implement Singleton pattern
- [ ] Implement Factory pattern
- [ ] Implement Repository pattern
- [ ] Use Entity Framework Core
- [ ] Implement JWT authentication
- [ ] Handle concurrent updates
- [ ] Use Docker for deployment
- [ ] Document APIs with Swagger
- [ ] Apply SOLID principles

## 🏁 Final Checklist

### Must Have (Critical)
- [ ] Application starts successfully
- [ ] Can register and login
- [ ] Can create and view projects
- [ ] Can create and view tasks
- [ ] JWT authentication works
- [ ] Database persists data
- [ ] Swagger documentation available

### Should Have (Important)
- [ ] Concurrency control works
- [ ] Notifications logged correctly
- [ ] All design patterns functional
- [ ] Docker setup complete
- [ ] Error handling robust

### Nice to Have (Optional)
- [ ] All tests pass
- [ ] Performance is acceptable
- [ ] Documentation is complete
- [ ] Code is clean and commented

## 📝 Notes

**Record any issues found:**

| Issue | Severity | Status | Notes |
|-------|----------|--------|-------|
|       |          |        |       |

**Performance metrics:**

| Endpoint | Response Time | Status |
|----------|---------------|--------|
| Register | _____ ms      | [ ]    |
| Login    | _____ ms      | [ ]    |
| Get Projects | _____ ms  | [ ]    |
| Create Task  | _____ ms  | [ ]    |

## 🎉 Completion

- [ ] All critical items verified
- [ ] All important items verified
- [ ] Documentation reviewed
- [ ] Project is ready for demonstration

**Date completed:** _____________

**Verified by:** _____________

---

**When all checkboxes are checked, you have a fully functional, production-ready Task Management System!** ✅
