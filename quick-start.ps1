# Quick Start Script for Task Management System
# This script helps you get started quickly

param(
    [Parameter(Mandatory=$false)]
    [ValidateSet("docker", "local", "check", "stop")]
    [string]$Action = "check"
)

function Write-ColorOutput {
    param([string]$Message, [string]$Color = "White")
    Write-Host $Message -ForegroundColor $Color
}

function Show-Header {
    Clear-Host
    Write-ColorOutput "╔══════════════════════════════════════════════════════╗" Cyan
    Write-ColorOutput "║     Task Management System - Quick Start             ║" Cyan
    Write-ColorOutput "╚══════════════════════════════════════════════════════╝" Cyan
    Write-Host ""
}

function Check-Prerequisites {
    Write-ColorOutput "Checking prerequisites..." Yellow
    Write-Host ""
    
    $allGood = $true
    
    # Check .NET
    try {
        $dotnetVersion = dotnet --version
        if ($dotnetVersion -match "^8\.") {
            Write-ColorOutput "✓ .NET 8 SDK: $dotnetVersion" Green
        } else {
            Write-ColorOutput "✗ .NET 8 SDK not found" Red
            $allGood = $false
        }
    } catch {
        Write-ColorOutput "✗ .NET SDK not installed" Red
        $allGood = $false
    }
    
    # Check Docker
    try {
        $dockerVersion = docker --version
        Write-ColorOutput "✓ Docker: $dockerVersion" Green
        
        docker ps | Out-Null
        Write-ColorOutput "✓ Docker is running" Green
    } catch {
        Write-ColorOutput "✗ Docker not running" Red
        $allGood = $false
    }
    
    Write-Host ""
    return $allGood
}

function Start-Docker {
    Write-ColorOutput "Starting services with Docker..." Yellow
    Write-Host ""
    
    # Check if docker-compose.yml exists
    if (-not (Test-Path "docker-compose.yml")) {
        Write-ColorOutput "✗ docker-compose.yml not found. Are you in the project root?" Red
        return
    }
    
    Write-ColorOutput "Building and starting containers..." White
    docker-compose up -d
    
    if ($LASTEXITCODE -eq 0) {
        Write-Host ""
        Write-ColorOutput "✓ Services started successfully!" Green
        Write-Host ""
        Write-ColorOutput "Waiting for services to be ready..." Yellow
        Start-Sleep -Seconds 5
        
        Write-Host ""
        Write-ColorOutput "Services are running:" Cyan
        Write-ColorOutput "  • API (Swagger):  http://localhost:5000" White
        Write-ColorOutput "  • PostgreSQL:     localhost:5432" White
        Write-ColorOutput "  • PgAdmin:        http://localhost:5050" White
        Write-Host ""
        Write-ColorOutput "View logs with: docker-compose logs -f" Gray
        Write-Host ""
        
        # Open Swagger in browser
        Write-ColorOutput "Opening Swagger UI in browser..." Yellow
        Start-Sleep -Seconds 3
        Start-Process "http://localhost:5000"
    } else {
        Write-ColorOutput "✗ Failed to start services" Red
        Write-ColorOutput "Check logs with: docker-compose logs" Yellow
    }
}

function Start-Local {
    Write-ColorOutput "Starting application locally..." Yellow
    Write-Host ""
    
    Write-ColorOutput "Step 1: Restoring packages..." White
    dotnet restore
    
    if ($LASTEXITCODE -ne 0) {
        Write-ColorOutput "✗ Failed to restore packages" Red
        return
    }
    
    Write-ColorOutput "Step 2: Building solution..." White
    dotnet build
    
    if ($LASTEXITCODE -ne 0) {
        Write-ColorOutput "✗ Failed to build solution" Red
        return
    }
    
    Write-ColorOutput "Step 3: Checking database..." White
    
    # Check if PostgreSQL is running
    try {
        docker exec taskmanagement_postgres pg_isready | Out-Null
        Write-ColorOutput "✓ PostgreSQL is ready" Green
    } catch {
        Write-ColorOutput "⚠ PostgreSQL not running. Starting Docker PostgreSQL..." Yellow
        docker run --name taskmanagement-postgres `
            -e POSTGRES_PASSWORD=postgres `
            -e POSTGRES_USER=postgres `
            -e POSTGRES_DB=TaskManagementDb `
            -p 5432:5432 `
            -d postgres:16-alpine
        Start-Sleep -Seconds 5
    }
    
    Write-ColorOutput "Step 4: Applying migrations..." White
    Push-Location "src\TaskManagement.API"
    dotnet ef database update --project ..\TaskManagement.Infrastructure
    Pop-Location
    
    if ($LASTEXITCODE -ne 0) {
        Write-ColorOutput "⚠ Migration warning (may be first run)" Yellow
    } else {
        Write-ColorOutput "✓ Database ready" Green
    }
    
    Write-Host ""
    Write-ColorOutput "Step 5: Starting API..." White
    Write-ColorOutput "API will be available at: http://localhost:5000" Cyan
    Write-Host ""
    Write-ColorOutput "Press Ctrl+C to stop the server" Gray
    Write-Host ""
    
    Push-Location "src\TaskManagement.API"
    dotnet run
    Pop-Location
}

function Stop-Services {
    Write-ColorOutput "Stopping services..." Yellow
    Write-Host ""
    
    if (Test-Path "docker-compose.yml") {
        docker-compose down
        Write-ColorOutput "✓ Docker services stopped" Green
    }
    
    Write-Host ""
    Write-ColorOutput "All services stopped" Green
}

function Show-Help {
    Write-ColorOutput "Usage:" Cyan
    Write-Host "  .\quick-start.ps1 [action]"
    Write-Host ""
    Write-ColorOutput "Actions:" Cyan
    Write-Host "  check  - Check prerequisites (default)"
    Write-Host "  docker - Start with Docker (recommended)"
    Write-Host "  local  - Start locally (requires PostgreSQL)"
    Write-Host "  stop   - Stop all services"
    Write-Host ""
    Write-ColorOutput "Examples:" Cyan
    Write-Host "  .\quick-start.ps1 docker"
    Write-Host "  .\quick-start.ps1 local"
    Write-Host "  .\quick-start.ps1 stop"
    Write-Host ""
}

# Main execution
Show-Header

switch ($Action) {
    "check" {
        $prereqsOk = Check-Prerequisites
        Write-Host ""
        if ($prereqsOk) {
            Write-ColorOutput "✓ All prerequisites installed!" Green
            Write-Host ""
            Write-ColorOutput "Ready to start! Choose an option:" Cyan
            Write-Host "  1. Docker (recommended):  .\quick-start.ps1 docker"
            Write-Host "  2. Local development:     .\quick-start.ps1 local"
        } else {
            Write-ColorOutput "✗ Some prerequisites missing" Red
            Write-Host ""
            Write-ColorOutput "Install missing components:" Yellow
            Write-Host "  • .NET 8 SDK: https://dotnet.microsoft.com/download/dotnet/8.0"
            Write-Host "  • Docker Desktop: https://www.docker.com/products/docker-desktop/"
        }
        Write-Host ""
    }
    
    "docker" {
        $prereqsOk = Check-Prerequisites
        if ($prereqsOk) {
            Start-Docker
        } else {
            Write-ColorOutput "✗ Prerequisites check failed" Red
            Write-ColorOutput "Run: .\quick-start.ps1 check" Yellow
        }
    }
    
    "local" {
        $prereqsOk = Check-Prerequisites
        if ($prereqsOk) {
            Start-Local
        } else {
            Write-ColorOutput "✗ Prerequisites check failed" Red
            Write-ColorOutput "Run: .\quick-start.ps1 check" Yellow
        }
    }
    
    "stop" {
        Stop-Services
    }
    
    default {
        Show-Help
    }
}

Write-Host ""
Write-ColorOutput "For more information, see README.md or QUICKSTART.md" Gray
Write-Host ""
