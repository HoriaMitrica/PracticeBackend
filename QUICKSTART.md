# Quick Start Guide

## Prerequisites Installation

### 1. Install .NET 8 SDK
Download from: https://dotnet.microsoft.com/download/dotnet/8.0

Verify installation:
```powershell
dotnet --version
# Should show 8.0.x
```

### 2. Install Docker Desktop
Download from: https://www.docker.com/products/docker-desktop/

Verify installation:
```powershell
docker --version
docker-compose --version
```

## Running the Project

### Option 1: Using Docker (Recommended for Testing)

This is the easiest way to get started:

```powershell
# Navigate to project directory
cd d:\GithubProjects\PracticeBackend

# Start all services (API + PostgreSQL + PgAdmin)
docker-compose up -d

# View logs
docker-compose logs -f api

# Stop services
docker-compose down
```

Access points:
- **API Swagger UI**: http://localhost:5000
- **PgAdmin**: http://localhost:5050
  - Email: admin@taskmanagement.com
  - Password: admin

### Option 2: Local Development (Without Docker)

#### Step 1: Install PostgreSQL

**Option A: Docker PostgreSQL only**
```powershell
docker run --name taskmanagement-postgres `
  -e POSTGRES_PASSWORD=postgres `
  -e POSTGRES_USER=postgres `
  -e POSTGRES_DB=TaskManagementDb `
  -p 5432:5432 `
  -d postgres:16-alpine
```

**Option B: Native PostgreSQL**
- Download from: https://www.postgresql.org/download/windows/
- Install with default settings
- Remember your password

#### Step 2: Restore NuGet Packages
```powershell
cd d:\GithubProjects\PracticeBackend
dotnet restore
```

#### Step 3: Create Database Migrations
```powershell
cd src\TaskManagement.API

# Install EF Core tools (first time only)
dotnet tool install --global dotnet-ef

# Create initial migration
dotnet ef migrations add InitialCreate --project ..\TaskManagement.Infrastructure --startup-project .

# Apply migration to database
dotnet ef database update --project ..\TaskManagement.Infrastructure --startup-project .
```

#### Step 4: Run the Application
```powershell
# From src\TaskManagement.API directory
dotnet run

# Or from solution root
dotnet run --project src\TaskManagement.API\TaskManagement.API.csproj
```

The API will be available at: http://localhost:5000

## Testing the API

### 1. Using Swagger UI (Easiest)

1. Open browser: http://localhost:5000
2. You'll see interactive API documentation
3. Test the authentication flow:

**Register a user:**
- Click on `POST /api/auth/register`
- Click "Try it out"
- Modify the JSON body:
```json
{
  "email": "test@example.com",
  "password": "Test123!",
  "firstName": "John",
  "lastName": "Doe",
  "role": 0
}
```
- Click "Execute"
- Copy the `accessToken` from response

**Authorize Swagger:**
- Click the "Authorize" button at the top
- Enter: `Bearer YOUR_ACCESS_TOKEN`
- Click "Authorize"
- Now you can test protected endpoints!

**Create a Project:**
- Click on `POST /api/projects`
- Click "Try it out"
- Enter project details
- Click "Execute"

**Create a Task:**
- Click on `POST /api/tasks`
- Use the project ID from previous step
- Click "Execute"

### 2. Using PowerShell/curl

```powershell
# Register
$register = @{
    email = "john@example.com"
    password = "SecurePass123!"
    firstName = "John"
    lastName = "Doe"
    role = 0
} | ConvertTo-Json

$response = Invoke-RestMethod -Uri "http://localhost:5000/api/auth/register" `
    -Method Post `
    -Body $register `
    -ContentType "application/json"

$token = $response.accessToken

# Create Project
$project = @{
    name = "My First Project"
    description = "Test project"
    code = "PROJ-001"
} | ConvertTo-Json

Invoke-RestMethod -Uri "http://localhost:5000/api/projects" `
    -Method Post `
    -Headers @{Authorization = "Bearer $token"} `
    -Body $project `
    -ContentType "application/json"
```

## Testing Concurrency (Two Users Scenario)

### Setup:
1. Register two users (User A and User B)
2. Login as User A, create a project
3. Login as User A, create a task

### Test Concurrent Updates:

**Terminal 1 (User A):**
```powershell
# Login as User A
$userA = @{
    email = "userA@test.com"
    password = "Test123!"
} | ConvertTo-Json

$responseA = Invoke-RestMethod -Uri "http://localhost:5000/api/auth/login" `
    -Method Post -Body $userA -ContentType "application/json"
$tokenA = $responseA.accessToken

# Get task (note the RowVersion)
$taskId = "TASK_ID_HERE"
$taskA = Invoke-RestMethod -Uri "http://localhost:5000/api/tasks/$taskId" `
    -Headers @{Authorization = "Bearer $tokenA"}
```

**Terminal 2 (User B - assigned to same project):**
```powershell
# Login as User B
$userB = @{
    email = "userB@test.com"
    password = "Test123!"
} | ConvertTo-Json

$responseB = Invoke-RestMethod -Uri "http://localhost:5000/api/auth/login" `
    -Method Post -Body $userB -ContentType "application/json"
$tokenB = $responseB.accessToken

# Get same task
$taskB = Invoke-RestMethod -Uri "http://localhost:5000/api/tasks/$taskId" `
    -Headers @{Authorization = "Bearer $tokenB"}
```

**Terminal 1 (User A updates first):**
```powershell
# Update task
$update = @{
    title = "Updated by User A"
    status = 1
} | ConvertTo-Json

Invoke-RestMethod -Uri "http://localhost:5000/api/tasks/$taskId" `
    -Method Put -Headers @{Authorization = "Bearer $tokenA"} `
    -Body $update -ContentType "application/json"
# This succeeds ✅
```

**Terminal 2 (User B tries to update):**
```powershell
# Try to update same task
$update = @{
    title = "Updated by User B"
    status = 2
} | ConvertTo-Json

try {
    Invoke-RestMethod -Uri "http://localhost:5000/api/tasks/$taskId" `
        -Method Put -Headers @{Authorization = "Bearer $tokenB"} `
        -Body $update -ContentType "application/json"
} catch {
    # This will fail with 409 Conflict ⚠️
    Write-Host "Concurrency conflict detected!" -ForegroundColor Red
    Write-Host $_.ErrorDetails.Message
}
```

Result: User B gets a 409 Conflict error with message:
> "The task was modified by another user. Please refresh and try again."

This demonstrates **optimistic concurrency control** working correctly!

## Database Management

### Using PgAdmin (Docker)
1. Open http://localhost:5050
2. Login: admin@taskmanagement.com / admin
3. Add server:
   - Host: postgres
   - Port: 5432
   - Database: TaskManagementDb
   - Username: postgres
   - Password: postgres

### Using Command Line
```powershell
# Connect to PostgreSQL container
docker exec -it taskmanagement_postgres psql -U postgres -d TaskManagementDb

# View tables
\dt

# Query users
SELECT * FROM "Users";

# Exit
\q
```

## Common Issues & Solutions

### Issue: Port 5432 already in use
**Solution:** Stop existing PostgreSQL service or change port in docker-compose.yml

```powershell
# Check what's using the port
netstat -ano | findstr :5432

# Stop Docker PostgreSQL
docker-compose down
```

### Issue: Migration fails
**Solution:** Ensure database is running and connection string is correct

```powershell
# Test database connection
docker exec taskmanagement_postgres pg_isready

# Re-run migration
dotnet ef database update --project src\TaskManagement.Infrastructure --startup-project src\TaskManagement.API
```

### Issue: "Unable to resolve service" error
**Solution:** Make sure all projects are restored

```powershell
dotnet restore
dotnet build
```

### Issue: JWT token expired
**Solution:** Login again to get a new token. Tokens expire after 60 minutes by default.

## Project Structure Overview

```
PracticeBackend/
├── src/
│   ├── TaskManagement.Domain/          # Entities, Enums
│   │   ├── Entities/                   # User, Project, Task, etc.
│   │   ├── Enums/                      # TaskStatus, Priority, etc.
│   │   └── Common/                     # BaseEntity
│   │
│   ├── TaskManagement.Application/     # Business Logic Layer
│   │   ├── DTOs/                       # Data Transfer Objects
│   │   ├── Common/
│   │   │   ├── Interfaces/             # IRepository, IJwtTokenService
│   │   │   ├── Models/                 # JwtSettings
│   │   │   └── Enums/                  # NotificationType
│   │
│   ├── TaskManagement.Infrastructure/  # Data Access & External Services
│   │   ├── Persistence/                # DbContext, Configurations
│   │   ├── Repositories/               # Repository Implementation
│   │   ├── Authentication/             # JWT, Password Hashing
│   │   ├── Notifications/              # Email, SMS, Push (Factory)
│   │   └── Configuration/              # Singleton Config Manager
│   │
│   └── TaskManagement.API/             # Web API Layer
│       ├── Controllers/                # Auth, Projects, Tasks
│       ├── Program.cs                  # DI Configuration
│       └── appsettings.json           # Configuration
│
├── docker-compose.yml                  # Docker orchestration
├── Dockerfile                          # API container definition
└── README.md                           # Documentation
```

## Design Patterns in Action

### 1. Singleton Pattern
**File:** `Infrastructure/Configuration/AppConfigurationManager.cs`
- Thread-safe lazy initialization
- Single instance throughout application lifecycle

### 2. Factory Pattern
**File:** `Infrastructure/Notifications/NotificationFactory.cs`
- Creates different notification services (Email, SMS, Push)
- Easily extensible for new notification types

### 3. Repository Pattern
**File:** `Infrastructure/Repositories/Repository.cs`
- Generic data access abstraction
- Handles optimistic concurrency
- Consistent error handling

## Next Steps

1. ✅ Start the application
2. ✅ Test authentication endpoints
3. ✅ Create projects and tasks
4. ✅ Test concurrency scenario
5. ✅ Check notification logs
6. 📚 Review design pattern implementations
7. 🔧 Extend with your own features

## Additional Resources

- [.NET 8 Documentation](https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-8)
- [Entity Framework Core](https://learn.microsoft.com/en-us/ef/core/)
- [JWT Authentication](https://jwt.io/)
- [Swagger/OpenAPI](https://swagger.io/)
- [Docker Documentation](https://docs.docker.com/)

---

**Need Help?** Check the logs:
```powershell
# View API logs
docker-compose logs -f api

# View PostgreSQL logs
docker-compose logs -f postgres
```
