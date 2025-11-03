# PowerShell script to import properties with local images

$apiUrl = "http://localhost:5000/api/properties"

$properties = @(
    @{
        name = "Modern House in Chapinero"
        address = "Carrera 7 #45-12, Bogota, Colombia"
        price = 350000000
        codeInternal = "HOUSE-BOG-001"
        year = 2022
        owner = @{
            name = "Maria Rodriguez"
            address = "Calle 100 #20-30, Bogota"
            photo = "https://i.pravatar.cc/150?img=1"
            birthday = "1985-03-15"
        }
        image = "http://localhost:5000/uploads/properties/modern-villa.jpg"
    },
    @{
        name = "Apartment with Park View"
        address = "Avenida El Poblado #30-50, Medellin, Colombia"
        price = 450000000
        codeInternal = "APT-MED-002"
        year = 2023
        owner = @{
            name = "Carlos Gomez"
            address = "Calle 10 #43-15, Medellin"
            photo = "https://i.pravatar.cc/150?img=2"
            birthday = "1978-07-22"
        }
        image = "http://localhost:5000/uploads/properties/downtown-apartment.jpg"
    },
    @{
        name = "Beach House in Cartagena"
        address = "Bocagrande Avenue #5-20, Cartagena, Colombia"
        price = 850000000
        codeInternal = "BEACH-CTG-003"
        year = 2021
        owner = @{
            name = "Ana Martinez"
            address = "Calle 80 #15-30, Cartagena"
            photo = "https://i.pravatar.cc/150?img=5"
            birthday = "1990-11-08"
        }
        image = "http://localhost:5000/uploads/properties/beach-house.jpg"
    },
    @{
        name = "Downtown Loft in Cali"
        address = "Avenida 6ta #12-45, Cali, Colombia"
        price = 280000000
        codeInternal = "LOFT-CAL-004"
        year = 2020
        owner = @{
            name = "Pedro Sanchez"
            address = "Calle 25 #10-40, Cali"
            photo = "https://i.pravatar.cc/150?img=3"
            birthday = "1982-05-12"
        }
        image = "http://localhost:5000/uploads/properties/suburban-house.jpg"
    },
    @{
        name = "Luxury Condo in Barranquilla"
        address = "Calle 93 #50-20, Barranquilla, Colombia"
        price = 520000000
        codeInternal = "CONDO-BAQ-005"
        year = 2024
        owner = @{
            name = "Laura Fernandez"
            address = "Avenida Circunvalar #30-10, Barranquilla"
            photo = "https://i.pravatar.cc/150?img=9"
            birthday = "1995-01-25"
        }
        image = "http://localhost:5000/uploads/properties/luxury-condo.jpg"
    },
    @{
        name = "Mountain Cabin in Villa de Leyva"
        address = "Vereda El Carmen, Villa de Leyva, Boyaca, Colombia"
        price = 180000000
        codeInternal = "CABIN-VDL-006"
        year = 2019
        owner = @{
            name = "Jorge Ramirez"
            address = "Plaza Mayor #8-15, Villa de Leyva"
            photo = "https://i.pravatar.cc/150?img=7"
            birthday = "1975-09-30"
        }
        image = "http://localhost:5000/uploads/properties/mountain-cabin.jpg"
    },
    @{
        name = "Country Estate in Pereira"
        address = "Km 5 Via Cerritos, Pereira, Risaralda, Colombia"
        price = 620000000
        codeInternal = "ESTATE-PER-007"
        year = 2018
        owner = @{
            name = "Sofia Lopez"
            address = "Avenida 30 de Agosto #25-40, Pereira"
            photo = "https://i.pravatar.cc/150?img=10"
            birthday = "1988-12-03"
        }
        image = "http://localhost:5000/uploads/properties/country-estate.jpg"
    }
)

Write-Host "Importing properties with local images..." -ForegroundColor Cyan
$successCount = 0

foreach ($property in $properties) {
    try {
        $body = @{
            name = $property.name
            address = $property.address
            price = $property.price
            codeInternal = $property.codeInternal
            year = $property.year
            owner = $property.owner
            image = $property.image
        } | ConvertTo-Json -Depth 10

        $response = Invoke-RestMethod -Uri $apiUrl -Method Post -Body $body -ContentType "application/json"
        Write-Host "[OK] Created: $($property.name)" -ForegroundColor Green
        $successCount++
    }
    catch {
        Write-Host "[ERROR] Failed to create: $($property.name)" -ForegroundColor Red
        if ($_.Exception.Response) {
            $stream = $_.Exception.Response.GetResponseStream()
            $reader = New-Object System.IO.StreamReader($stream)
            $errorBody = $reader.ReadToEnd()
            Write-Host "  $errorBody" -ForegroundColor Yellow
        }
    }
}

Write-Host "`nImport completed!" -ForegroundColor Cyan
Write-Host "Total properties created: $successCount of $($properties.Count)" -ForegroundColor White
Write-Host "Visit http://localhost:5000/api/properties to view them" -ForegroundColor Gray
