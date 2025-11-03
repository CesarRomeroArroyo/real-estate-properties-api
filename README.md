# Million Backend - Real Estate Properties API

REST API for managing real estate properties built with .NET 8, MongoDB, and Docker.

## Tech Stack

- **.NET 8.0** - Web API
- **MongoDB** - Database
- **Docker & Docker Compose** - Containerization
- **AutoMapper** - Object mapping
- **Serilog** - Logging
- **Swagger/OpenAPI** - API documentation
- **NUnit + Moq + FluentAssertions** - Unit testing

## Prerequisites

### Option A: With Docker (Recommended)

- [Docker Desktop](https://www.docker.com/products/docker-desktop) - Easiest setup

### Option B: Without Docker

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) - Required
- [MongoDB Community Server](https://www.mongodb.com/try/download/community) - Required

> **Note:** If you don't have Docker or don't know how to use it, see the [Alternative Setup (Without Docker)](#alternative-setup-without-docker) section below.

## Quick Start

### 1. Clone the repository

```bash
git clone <repository-url>
cd real-estate-properties-api
```

### 2. Start the application

```bash
docker-compose up -d --build
```

This will start:

- **API**: http://localhost:5000
- **MongoDB**: localhost:27017

### 3. Load sample data (Recommended)

Run the automated setup script to download images and import 7 sample properties:

```bash
powershell -ExecutionPolicy Bypass -File scripts/setup-sample-data.ps1
```

This script will:

1. Download sample property images from Unsplash
2. Wait for the API to be ready
3. Copy images to the Docker container
4. Import 7 properties with real estate data

### 4. Access the application

- **Swagger UI**: http://localhost:5000/
- **API Endpoints**: http://localhost:5000/api/properties
- **Health Check**: http://localhost:5000/health
- **Sample Images**: http://localhost:5000/uploads/properties/

## API Endpoints

### Properties

| Method | Endpoint               | Description                                      |
| ------ | ---------------------- | ------------------------------------------------ |
| GET    | `/api/properties`      | Get all properties (with pagination and filters) |
| GET    | `/api/properties/{id}` | Get property by ID                               |
| POST   | `/api/properties`      | Create new property                              |
| PUT    | `/api/properties/{id}` | Update property                                  |
| DELETE | `/api/properties/{id}` | Delete property (soft delete)                    |

### Query Parameters (GET /api/properties)

- `page` (default: 1)
- `pageSize` (default: 10, max: 100)
- `name` (filter by name, case-insensitive)
- `address` (filter by address, case-insensitive)
- `minPrice` (filter by minimum price)
- `maxPrice` (filter by maximum price)

### File Upload

| Method | Endpoint                           | Description           |
| ------ | ---------------------------------- | --------------------- |
| POST   | `/api/fileupload/image`            | Upload image file     |
| DELETE | `/api/fileupload/image/{fileName}` | Delete uploaded image |

## Example Requests

### Get all properties with filters

```bash
curl "http://localhost:5000/api/properties?page=1&pageSize=10&name=Modern&minPrice=100000&maxPrice=500000"
```

### Create a new property

```bash
curl -X POST "http://localhost:5000/api/properties" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Modern Villa",
    "address": "123 Main Street",
    "price": 500000,
    "codeInternal": "VILLA-001",
    "year": 2024,
    "owner": {
      "name": "John Doe",
      "address": "456 Oak Avenue"
    }
  }'
```

### Upload an image

```bash
curl -X POST "http://localhost:5000/api/fileupload/image" \
  -F "file=@/path/to/image.jpg"
```

## Project Structure

```
real-estate-properties-api/
├── MillionBackend/              # Main API project
│   ├── Controllers/             # API controllers
│   ├── Services/                # Business logic layer
│   ├── Repositories/            # Data access layer
│   ├── Models/                  # Domain entities
│   ├── Dtos/                    # Data transfer objects
│   ├── Mapping/                 # AutoMapper profiles
│   ├── Config/                  # Configuration classes
│   ├── Program.cs               # Application entry point
│   └── appsettings.json         # Configuration settings
├── MillionBackend.Tests/        # Unit tests project
│   ├── Services/                # Service layer tests
│   ├── Repositories/            # Repository layer tests
│   └── Utils/                   # Utility tests
├── docker-compose.yml           # Docker orchestration
├── Dockerfile                   # API container definition
└── README.md                    # This file
```

## Architecture

The project follows a clean layered architecture:

- **Controllers**: Handle HTTP requests/responses
- **Services**: Implement business logic
- **Repositories**: MongoDB data access
- **Models**: Domain entities
- **DTOs**: Request/response objects

## Unit Tests

The project includes 48 unit tests covering services, repositories, and utilities.

### Run tests locally

```bash
dotnet test MillionBackend.Tests/MillionBackend.Tests.csproj
```

### Test coverage

- **PropertyServiceTests**: 12 tests (Create, Read, Update, Delete operations)
- **PropertyRepositoryTests**: 14 tests (MongoDB filter building and data operations)
- **MongoFilterBuilderTests**: 22 tests (Dynamic query filters)

**Total**: 48 tests | **Status**: All passing ✓

## Configuration

### Environment Variables

The application can be configured using `appsettings.json` or environment variables:

```json
{
  "DatabaseSettings": {
    "ConnectionString": "mongodb://mongodb:27017",
    "DatabaseName": "MillionBackend",
    "PropertiesCollectionName": "Properties"
  }
}
```

### Docker Compose Configuration

Modify `docker-compose.yml` to change:

- Port mappings
- MongoDB credentials
- Environment variables

## Features

- **CRUD Operations**: Full property management
- **Pagination**: Efficient data retrieval with page/pageSize
- **Dynamic Filtering**: Search by name, address, and price range
- **Soft Delete**: Properties are marked as deleted, not removed
- **File Upload**: Image upload with validation (max 5MB, only images)
- **Health Checks**: MongoDB connectivity monitoring
- **Rate Limiting**: 100 requests per minute per IP
- **Caching**: In-memory cache for improved performance
- **CORS**: Configurable cross-origin support
- **Logging**: Structured logging with Serilog
- **API Documentation**: Swagger/OpenAPI with examples
- **Error Handling**: Global exception middleware

## Alternative Setup (Without Docker)

If you don't have Docker or prefer to run the application locally, follow these steps:

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [MongoDB Community Server](https://www.mongodb.com/try/download/community)

### Step 1: Install MongoDB

**Windows:**

1. Download MongoDB Community Server from [mongodb.com](https://www.mongodb.com/try/download/community)
2. Run the installer (choose "Complete" installation)
3. MongoDB will run automatically as a Windows Service

**macOS (using Homebrew):**

```bash
brew tap mongodb/brew
brew install mongodb-community
brew services start mongodb-community
```

**Linux (Ubuntu/Debian):**

```bash
wget -qO - https://www.mongodb.org/static/pgp/server-7.0.asc | sudo apt-key add -
echo "deb [ arch=amd64,arm64 ] https://repo.mongodb.org/apt/ubuntu jammy/mongodb-org/7.0 multiverse" | sudo tee /etc/apt/sources.list.d/mongodb-org-7.0.list
sudo apt-get update
sudo apt-get install -y mongodb-org
sudo systemctl start mongod
```

Verify MongoDB is running:

```bash
mongosh --eval "db.version()"
```

### Step 2: Configure the application

No configuration changes needed! The default `appsettings.json` already points to `mongodb://localhost:27017`.

### Step 3: Run the API

```bash
cd MillionBackend
dotnet restore
dotnet run
```

The API will be available at: **http://localhost:5000**

### Step 4: Load sample data

```bash
powershell -ExecutionPolicy Bypass -File scripts/setup-sample-data.ps1
```

### Step 5: Run unit tests

```bash
dotnet test
```

### Troubleshooting

**MongoDB not starting?**

- Windows: Check Services (`services.msc`) - Look for "MongoDB Server"
- macOS: `brew services list`
- Linux: `sudo systemctl status mongod`

**Port 5000 already in use?**
Edit `MillionBackend/Properties/launchSettings.json` and change the port.

**Connection refused to MongoDB?**
Check if MongoDB is listening on port 27017:

```bash
# Windows
netstat -an | findstr "27017"

# macOS/Linux
netstat -an | grep 27017
```

## Development

### Hybrid approach (MongoDB in Docker only)

If you want to run the API locally but use MongoDB in Docker:

1. Start MongoDB only:

```bash
docker run -d -p 27017:27017 --name mongodb mongo:latest
```

2. Run the API locally:

```bash
cd MillionBackend
dotnet run
```

### Database Connection

The API connects to MongoDB on startup and creates indexes automatically for optimized queries.

## Stopping the Application

### If using Docker:

```bash
docker-compose down
```

To remove volumes (database data):

```bash
docker-compose down -v
```

### If running locally:

- Stop the API: Press `Ctrl+C` in the terminal where `dotnet run` is executing
- Stop MongoDB:
  - **Windows**: Services → MongoDB Server → Stop
  - **macOS**: `brew services stop mongodb-community`
  - **Linux**: `sudo systemctl stop mongod`

## Sample Data

The project includes a setup script that loads 7 sample properties with real images:

```bash
powershell -ExecutionPolicy Bypass -File scripts/setup-sample-data.ps1
```

Sample properties include:

- Modern House in Chapinero (Bogotá) - $350M COP
- Apartment with Park View (Medellín) - $450M COP
- Beach House in Cartagena - $850M COP
- Downtown Loft in Cali - $280M COP
- Luxury Condo in Barranquilla - $520M COP
- Mountain Cabin in Villa de Leyva - $180M COP
- Country Estate in Pereira - $620M COP

All images are downloaded from Unsplash (royalty-free) and stored locally in the container.

## Notes

- Property images are stored in `/wwwroot/uploads/properties/` directory
- All timestamps are in UTC
- Property deletion is soft (sets `IsDeleted = true`)
- Price filtering uses decimal precision for accurate results
- Name and address searches are case-insensitive with regex matching
- The setup script automatically waits for the API to be ready before importing data

## Support

For issues or questions, please check the Swagger documentation at `http://localhost:5000/` for detailed endpoint information and request/response schemas.
