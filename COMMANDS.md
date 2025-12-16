# Common Commands Reference

Quick reference for frequently used commands during development.

## 🚀 Build & Run

### Build Solution
```powershell
# Build entire solution
dotnet build

# Build specific project
dotnet build src/TaskManagement.API/TaskManagement.API.csproj

# Build in Release mode
dotnet build -c Release
```

### Run Application
```powershell
# Run from API project directory
cd src/TaskManagement.API
dotnet run

# Run from solution root
dotnet run --project src/TaskManagement.API

# Run with specific environment
$env:ASPNETCORE_ENVIRONMENT="Production"
dotnet run --project src/TaskManagement.API
```

### Watch Mode (Auto-reload on changes)
```powershell
cd src/TaskManagement.API
dotnet watch run
```

## 🗄️ Database Commands

### Entity Framework Migrations

```powershell
# Install EF Core tools (one-time)
dotnet tool install --global dotnet-ef

# Verify installation
dotnet ef

# Create a new migration
cd src/TaskManagement.API
dotnet ef migrations add MigrationName --project ../TaskManagement.Infrastructure

# Apply migrations to database
dotnet ef database update --project ../TaskManagement.Infrastructure

# Rollback to specific migration
dotnet ef database update PreviousMigrationName --project ../TaskManagement.Infrastructure

# Remove last migration (if not applied)
dotnet ef migrations remove --project ../TaskManagement.Infrastructure

# Generate SQL script for migrations
dotnet ef migrations script --project ../TaskManagement.Infrastructure --output migration.sql

# Drop database
dotnet ef database drop --project ../TaskManagement.Infrastructure
```

### PostgreSQL Commands

```powershell
# Connect to database via Docker
docker exec -it taskmanagement_postgres psql -U postgres -d TaskManagementDb

# Common SQL commands (inside psql):
# List all tables
\dt

# Describe table structure
\d "Users"

# View table data
SELECT * FROM "Users";
SELECT * FROM "Projects";
SELECT * FROM "Tasks";

# Check row versions (concurrency)
SELECT "Id", "Title", "RowVersion" FROM "Tasks";

# Exit psql
\q
```

## 🐳 Docker Commands

### Docker Compose

```powershell
# Start all services
docker-compose up -d

# Start services and rebuild
docker-compose up -d --build

# Stop all services
docker-compose down

# Stop and remove volumes (reset database)
docker-compose down -v

# View logs
docker-compose logs

# Follow logs in real-time
docker-compose logs -f

# View logs for specific service
docker-compose logs -f api
docker-compose logs -f postgres

# Restart specific service
docker-compose restart api

# View running containers
docker-compose ps

# Execute command in container
docker-compose exec api bash
docker-compose exec postgres psql -U postgres
```

### Docker Individual Commands

```powershell
# List running containers
docker ps

# List all containers (including stopped)
docker ps -a

# View container logs
docker logs taskmanagement_api
docker logs -f taskmanagement_api  # Follow mode

# Stop container
docker stop taskmanagement_api

# Remove container
docker rm taskmanagement_api

# Remove image
docker rmi practicebackend-api

# Build image manually
docker build -t taskmanagement-api .

# Run container manually
docker run -d -p 5000:80 --name taskmanagement_api taskmanagement-api

# Execute command in running container
docker exec -it taskmanagement_postgres psql -U postgres

# View container resource usage
docker stats

# Inspect container
docker inspect taskmanagement_api

# Clean up unused resources
docker system prune
docker volume prune
docker image prune
```

## 📦 NuGet Package Management

```powershell
# Restore packages
dotnet restore

# Add package to project
cd src/TaskManagement.API
dotnet add package PackageName
dotnet add package PackageName --version 1.2.3

# Remove package
dotnet remove package PackageName

# List packages in project
dotnet list package

# Update all packages
dotnet list package --outdated
dotnet add package PackageName  # Updates to latest
```

## 🧪 Testing

```powershell
# Run all tests
dotnet test

# Run tests with detailed output
dotnet test --verbosity detailed

# Run tests with coverage
dotnet test --collect:"XPlat Code Coverage"

# Run specific test
dotnet test --filter "FullyQualifiedName~TaskServiceTests.CreateTask"
```

## 🔍 Debugging

### View Application Logs

```powershell
# View logs in Docker
docker-compose logs -f api

# View database logs
docker-compose logs -f postgres
```

### Check Endpoints

```powershell
# Health check
Invoke-RestMethod -Uri "http://localhost:5000/api/auth/register"

# View Swagger JSON
Invoke-RestMethod -Uri "http://localhost:5000/swagger/v1/swagger.json"
```

## 📊 Database Inspection

### Query Examples

```sql
-- Users table
SELECT "Id", "Email", "FirstName", "LastName", "Role", "IsActive" 
FROM "Users";

-- Projects with owner information
SELECT p."Id", p."Name", p."Code", u."Email" as "OwnerEmail"
FROM "Projects" p
JOIN "Users" u ON p."OwnerId" = u."Id";

-- Tasks with all related information
SELECT 
    t."Id",
    t."Title",
    t."Status",
    t."Priority",
    p."Name" as "ProjectName",
    c."Email" as "CreatorEmail",
    a."Email" as "AssigneeEmail"
FROM "Tasks" t
JOIN "Projects" p ON t."ProjectId" = p."Id"
JOIN "Users" c ON t."CreatorId" = c."Id"
LEFT JOIN "Users" a ON t."AssigneeId" = a."Id";

-- Check for concurrency (RowVersion)
SELECT "Id", "Title", encode("RowVersion", 'hex') as "RowVersionHex"
FROM "Tasks";

-- Project members
SELECT 
    pm."ProjectId",
    p."Name" as "ProjectName",
    u."Email" as "MemberEmail",
    pm."JoinedAt"
FROM "ProjectMembers" pm
JOIN "Projects" p ON pm."ProjectId" = p."Id"
JOIN "Users" u ON pm."UserId" = u."Id";
```

## 🔐 Security Testing

### Password Hashing Verification

```powershell
# Register user and verify password is hashed
$user = @{
    email = "test@example.com"
    password = "PlainTextPassword123!"
    firstName = "Test"
    lastName = "User"
    role = 0
} | ConvertTo-Json

Invoke-RestMethod -Uri "http://localhost:5000/api/auth/register" `
    -Method Post -Body $user -ContentType "application/json"

# Check database - password should be hashed
docker exec -it taskmanagement_postgres psql -U postgres -d TaskManagementDb `
    -c "SELECT \"Email\", \"PasswordHash\" FROM \"Users\";"
```

### JWT Token Testing

```powershell
# Login and get token
$login = @{
    email = "test@example.com"
    password = "PlainTextPassword123!"
} | ConvertTo-Json

$response = Invoke-RestMethod -Uri "http://localhost:5000/api/auth/login" `
    -Method Post -Body $login -ContentType "application/json"

$token = $response.accessToken

# Decode JWT (view claims)
# Visit https://jwt.io and paste token

# Use token for authenticated request
$headers = @{
    Authorization = "Bearer $token"
}

Invoke-RestMethod -Uri "http://localhost:5000/api/auth/me" `
    -Headers $headers
```

## 🧹 Cleanup Commands

### Clean Build Artifacts

```powershell
# Remove bin and obj folders
Get-ChildItem -Path . -Include bin,obj -Recurse -Directory | Remove-Item -Recurse -Force

# Clean and rebuild
dotnet clean
dotnet build
```

### Reset Database

```powershell
# Option 1: Using Docker Compose
docker-compose down -v
docker-compose up -d

# Option 2: Using EF Core
cd src/TaskManagement.API
dotnet ef database drop --project ../TaskManagement.Infrastructure --force
dotnet ef database update --project ../TaskManagement.Infrastructure

# Option 3: Using PostgreSQL
docker exec -it taskmanagement_postgres psql -U postgres -c "DROP DATABASE \"TaskManagementDb\";"
docker exec -it taskmanagement_postgres psql -U postgres -c "CREATE DATABASE \"TaskManagementDb\";"
```

## 📝 Configuration

### Update Connection String

**appsettings.Development.json:**
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=TaskManagementDb;Username=postgres;Password=postgres"
  }
}
```

### Update JWT Settings

**appsettings.json:**
```json
{
  "JwtSettings": {
    "Secret": "YourNewSecretKeyHere_AtLeast32Characters!",
    "Issuer": "TaskManagementAPI",
    "Audience": "TaskManagementClient",
    "ExpirationInMinutes": 60
  }
}
```

## 🔄 Git Commands

```powershell
# Check status
git status

# Stage changes
git add .

# Commit changes
git commit -m "Add feature X"

# Push to remote
git push origin development

# Pull latest changes
git pull origin development

# Create new branch
git checkout -b feature/new-feature

# View branches
git branch

# Merge branch
git checkout development
git merge feature/new-feature
```

## 📊 Performance Monitoring

### Check Application Performance

```powershell
# View container stats
docker stats taskmanagement_api

# Check memory usage
docker exec taskmanagement_api ps aux

# Database connections
docker exec -it taskmanagement_postgres psql -U postgres -d TaskManagementDb `
    -c "SELECT count(*) FROM pg_stat_activity;"
```

## 🐛 Troubleshooting Commands

### Port Conflicts

```powershell
# Check what's using port 5000
netstat -ano | findstr :5000

# Check what's using port 5432
netstat -ano | findstr :5432

# Kill process by PID
taskkill /PID <PID> /F
```

### Docker Issues

```powershell
# Restart Docker Desktop
# Right-click Docker icon > Restart Docker Desktop

# Check Docker status
docker info

# Reset Docker (nuclear option)
# Right-click Docker icon > Troubleshoot > Reset to factory defaults
```

### Database Connection Issues

```powershell
# Test database connection
docker exec taskmanagement_postgres pg_isready -U postgres

# Check database logs
docker logs taskmanagement_postgres

# Verify database exists
docker exec -it taskmanagement_postgres psql -U postgres -l
```

### Migration Issues

```powershell
# Check migration status
cd src/TaskManagement.API
dotnet ef migrations list --project ../TaskManagement.Infrastructure

# Force update
dotnet ef database update --project ../TaskManagement.Infrastructure --force

# Generate new migration after fixing issues
dotnet ef migrations remove --project ../TaskManagement.Infrastructure
dotnet ef migrations add RecreatedMigration --project ../TaskManagement.Infrastructure
dotnet ef database update --project ../TaskManagement.Infrastructure
```

## 🎯 Quick Test Flow

```powershell
# 1. Start services
docker-compose up -d

# 2. Wait for services to be ready
Start-Sleep -Seconds 10

# 3. Register user
$register = @{
    email = "test@example.com"
    password = "Test123!"
    firstName = "Test"
    lastName = "User"
    role = 0
} | ConvertTo-Json

$response = Invoke-RestMethod -Uri "http://localhost:5000/api/auth/register" `
    -Method Post -Body $register -ContentType "application/json"

$token = $response.accessToken
Write-Host "Token: $token"

# 4. Create project
$project = @{
    name = "Test Project"
    description = "My test project"
    code = "TEST-001"
} | ConvertTo-Json

$projectResponse = Invoke-RestMethod -Uri "http://localhost:5000/api/projects" `
    -Method Post -Headers @{Authorization="Bearer $token"} `
    -Body $project -ContentType "application/json"

Write-Host "Project created: $($projectResponse.id)"

# 5. Create task
$task = @{
    title = "Test Task"
    description = "My test task"
    projectId = $projectResponse.id
    priority = 2
    estimatedHours = 5
} | ConvertTo-Json

$taskResponse = Invoke-RestMethod -Uri "http://localhost:5000/api/tasks" `
    -Method Post -Headers @{Authorization="Bearer $token"} `
    -Body $task -ContentType "application/json"

Write-Host "Task created: $($taskResponse.id)"

# 6. View all tasks
$tasks = Invoke-RestMethod -Uri "http://localhost:5000/api/tasks" `
    -Headers @{Authorization="Bearer $token"}

Write-Host "Total tasks: $($tasks.Count)"
```

## 📚 Resources

- [.NET CLI Reference](https://docs.microsoft.com/en-us/dotnet/core/tools/)
- [EF Core CLI Reference](https://docs.microsoft.com/en-us/ef/core/cli/dotnet)
- [Docker CLI Reference](https://docs.docker.com/engine/reference/commandline/cli/)
- [PostgreSQL Documentation](https://www.postgresql.org/docs/)

---

**Save this file for quick reference during development!** 📖
