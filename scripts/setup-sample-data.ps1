# Setup script to load sample data with images automatically
# Works with both Docker and local setups

Write-Host "`n========================================" -ForegroundColor Cyan
Write-Host "  Million Backend - Sample Data Setup" -ForegroundColor Cyan
Write-Host "========================================`n" -ForegroundColor Cyan

# Detect if Docker is being used
$usingDocker = $false
try {
    $dockerCheck = docker ps --filter "name=million-api" --format "{{.Names}}" 2>$null
    if ($dockerCheck -eq "million-api") {
        $usingDocker = $true
        Write-Host "Detected Docker environment" -ForegroundColor Cyan
    }
} catch {
    Write-Host "Detected local environment (no Docker)" -ForegroundColor Cyan
}

# Step 1: Download sample images
Write-Host "`n[1/3] Downloading sample property images..." -ForegroundColor Yellow
& "$PSScriptRoot\download-sample-images.ps1"

# Step 2: Wait for API to be ready
Write-Host "`n[2/3] Waiting for API to be ready..." -ForegroundColor Yellow
$apiUrl = "http://localhost:5000/health"
$maxRetries = 30
$retryCount = 0

while ($retryCount -lt $maxRetries) {
    try {
        $response = Invoke-WebRequest -Uri $apiUrl -UseBasicParsing -TimeoutSec 2 -ErrorAction Stop
        if ($response.StatusCode -eq 200) {
            Write-Host "`nAPI is ready!" -ForegroundColor Green
            break
        }
    }
    catch {
        $retryCount++
        Write-Host "." -NoNewline -ForegroundColor Gray
        Start-Sleep -Seconds 2
    }
}

if ($retryCount -ge $maxRetries) {
    Write-Host "`n`nERROR: API did not start within the expected time" -ForegroundColor Red
    if ($usingDocker) {
        Write-Host "Check Docker logs: docker logs million-api" -ForegroundColor Yellow
    } else {
        Write-Host "Make sure the API is running: cd MillionBackend && dotnet run" -ForegroundColor Yellow
    }
    exit 1
}

# Step 3: Copy images (only if using Docker)
if ($usingDocker) {
    Write-Host "`n[3/4] Copying images to Docker container..." -ForegroundColor Yellow
    $imagesPath = Join-Path $PSScriptRoot "..\MillionBackend\wwwroot\uploads\properties"
    docker cp $imagesPath million-api:/app/wwwroot/uploads/

    if ($LASTEXITCODE -eq 0) {
        Write-Host "Images copied successfully!" -ForegroundColor Green
    } else {
        Write-Host "WARNING: Failed to copy images to container" -ForegroundColor Yellow
    }
} else {
    Write-Host "`n[3/4] Images already in local directory (skipping copy)" -ForegroundColor Green
}

# Step 4: Import properties
Write-Host "`n[4/4] Importing sample properties..." -ForegroundColor Yellow
& "$PSScriptRoot\import-properties.ps1"

Write-Host "`n========================================" -ForegroundColor Cyan
Write-Host "  Setup Complete!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "`nYou can now access:" -ForegroundColor White
Write-Host "  - Swagger UI: http://localhost:5000/" -ForegroundColor Cyan
Write-Host "  - API: http://localhost:5000/api/properties" -ForegroundColor Cyan
Write-Host "  - Sample images: http://localhost:5000/uploads/properties/" -ForegroundColor Cyan
Write-Host ""

