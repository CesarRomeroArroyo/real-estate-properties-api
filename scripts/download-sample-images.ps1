# Download sample property images for the API
# This script downloads placeholder images from Unsplash for demonstration purposes

$targetDir = "../MillionBackend/wwwroot/uploads/properties"

# Create directory if it doesn't exist
if (-not (Test-Path $targetDir)) {
    New-Item -ItemType Directory -Path $targetDir -Force | Out-Null
    Write-Host "Created directory: $targetDir" -ForegroundColor Green
}

# Sample property images from Unsplash (royalty-free)
$images = @(
    @{ Name = "modern-villa.jpg"; Url = "https://images.unsplash.com/photo-1600596542815-ffad4c1539a9?w=800&q=80" },
    @{ Name = "beach-house.jpg"; Url = "https://images.unsplash.com/photo-1499793983690-e29da59ef1c2?w=800&q=80" },
    @{ Name = "downtown-apartment.jpg"; Url = "https://images.unsplash.com/photo-1545324418-cc1a3fa10c00?w=800&q=80" },
    @{ Name = "suburban-house.jpg"; Url = "https://images.unsplash.com/photo-1568605114967-8130f3a36994?w=800&q=80" },
    @{ Name = "luxury-condo.jpg"; Url = "https://images.unsplash.com/photo-1512917774080-9991f1c4c750?w=800&q=80" },
    @{ Name = "mountain-cabin.jpg"; Url = "https://images.unsplash.com/photo-1449158743715-0a90ebb6d2d8?w=800&q=80" },
    @{ Name = "city-loft.jpg"; Url = "https://images.unsplash.com/photo-1502672260066-6bc35f0a1770?w=800&q=80" },
    @{ Name = "country-estate.jpg"; Url = "https://images.unsplash.com/photo-1564013799919-ab600027ffc6?w=800&q=80" }
)

Write-Host "`nDownloading sample property images..." -ForegroundColor Cyan
Write-Host "Target directory: $targetDir`n" -ForegroundColor Gray

foreach ($image in $images) {
    $filePath = Join-Path $targetDir $image.Name
    
    if (Test-Path $filePath) {
        Write-Host "[SKIP] $($image.Name) already exists" -ForegroundColor Yellow
        continue
    }
    
    try {
        Write-Host "Downloading $($image.Name)..." -ForegroundColor White -NoNewline
        Invoke-WebRequest -Uri $image.Url -OutFile $filePath -UseBasicParsing
        
        $fileSize = (Get-Item $filePath).Length / 1KB
        Write-Host " OK ($([math]::Round($fileSize, 2)) KB)" -ForegroundColor Green
    }
    catch {
        Write-Host " FAILED" -ForegroundColor Red
        Write-Host "  Error: $($_.Exception.Message)" -ForegroundColor Red
    }
}

Write-Host "`nSample images downloaded successfully!" -ForegroundColor Green
Write-Host "Images are now available at: http://localhost:5000/uploads/properties/{filename}" -ForegroundColor Cyan

