# Setup and Verification Script for Task Management System
# Run this script to verify your development environment is ready

Write-Host "=== Task Management System - Environment Check ===" -ForegroundColor Cyan
Write-Host ""

$allGood = $true

# Check .NET SDK
Write-Host "Checking .NET SDK..." -ForegroundColor Yellow
try {
    $dotnetVersion = dotnet --version
    if ($dotnetVersion -match "^8\.") {
        Write-Host "✓ .NET 8 SDK installed: $dotnetVersion" -ForegroundColor Green
    } else {
        Write-Host "✗ .NET 8 SDK not found. Current version: $dotnetVersion" -ForegroundColor Red
        Write-Host "  Install from: https://dotnet.microsoft.com/download/dotnet/8.0" -ForegroundColor Yellow
        $allGood = $false
    }
} catch {
    Write-Host "✗ .NET SDK not installed" -ForegroundColor Red
    Write-Host "  Install from: https://dotnet.microsoft.com/download/dotnet/8.0" -ForegroundColor Yellow
    $allGood = $false
}

Write-Host ""

# Check Docker
Write-Host "Checking Docker..." -ForegroundColor Yellow
try {
    $dockerVersion = docker --version
    Write-Host "✓ Docker installed: $dockerVersion" -ForegroundColor Green
    
    # Check if Docker is running
    try {
        docker ps | Out-Null
        Write-Host "✓ Docker is running" -ForegroundColor Green
    } catch {
        Write-Host "✗ Docker is not running" -ForegroundColor Red
        Write-Host "  Start Docker Desktop" -ForegroundColor Yellow
        $allGood = $false
    }
} catch {
    Write-Host "✗ Docker not installed" -ForegroundColor Red
    Write-Host "  Install from: https://www.docker.com/products/docker-desktop/" -ForegroundColor Yellow
    $allGood = $false
}

Write-Host ""

# Check Docker Compose
Write-Host "Checking Docker Compose..." -ForegroundColor Yellow
try {
    $composeVersion = docker-compose --version
    Write-Host "✓ Docker Compose installed: $composeVersion" -ForegroundColor Green
} catch {
    Write-Host "✗ Docker Compose not installed" -ForegroundColor Red
    Write-Host "  Usually included with Docker Desktop" -ForegroundColor Yellow
    $allGood = $false
}

Write-Host ""

# Check EF Core tools
Write-Host "Checking EF Core tools..." -ForegroundColor Yellow
try {
    $efVersion = dotnet ef --version
    Write-Host "✓ EF Core tools installed: $efVersion" -ForegroundColor Green
} catch {
    Write-Host "⚠ EF Core tools not installed (optional for Docker setup)" -ForegroundColor Yellow
    Write-Host "  Install with: dotnet tool install --global dotnet-ef" -ForegroundColor Gray
}

Write-Host ""

# Check ports availability
Write-Host "Checking port availability..." -ForegroundColor Yellow

$ports = @(
    @{Port=5000; Service="API"},
    @{Port=5432; Service="PostgreSQL"},
    @{Port=5050; Service="PgAdmin"}
)

foreach ($portInfo in $ports) {
    $port = $portInfo.Port
    $service = $portInfo.Service
    
    $connection = Get-NetTCPConnection -LocalPort $port -ErrorAction SilentlyContinue
    if ($connection) {
        Write-Host "⚠ Port $port is in use (needed for $service)" -ForegroundColor Yellow
        Write-Host "  Process: $(Get-Process -Id $connection[0].OwningProcess).ProcessName" -ForegroundColor Gray
    } else {
        Write-Host "✓ Port $port is available ($service)" -ForegroundColor Green
    }
}

Write-Host ""

# Summary
Write-Host "=== Summary ===" -ForegroundColor Cyan
if ($allGood) {
    Write-Host "✓ All required tools are installed!" -ForegroundColor Green
    Write-Host ""
    Write-Host "You're ready to start! Run these commands:" -ForegroundColor Cyan
    Write-Host "  1. docker-compose up -d" -ForegroundColor White
    Write-Host "  2. Open http://localhost:5000 in your browser" -ForegroundColor White
    Write-Host ""
    Write-Host "Or for local development:" -ForegroundColor Cyan
    Write-Host "  1. dotnet restore" -ForegroundColor White
    Write-Host "  2. cd src\TaskManagement.API" -ForegroundColor White
    Write-Host "  3. dotnet ef database update --project ..\TaskManagement.Infrastructure" -ForegroundColor White
    Write-Host "  4. dotnet run" -ForegroundColor White
} else {
    Write-Host "✗ Some required tools are missing" -ForegroundColor Red
    Write-Host "  Please install the missing tools before proceeding" -ForegroundColor Yellow
}

Write-Host ""
Write-Host "For more information, see QUICKSTART.md" -ForegroundColor Gray
Write-Host ""
