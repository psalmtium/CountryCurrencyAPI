# Country Currency & Exchange API

REST API that fetches country data and exchange rates, stores them in MySQL, and provides CRUD operations.

## Features

- Fetch country data from RestCountries API
- Fetch exchange rates from Open Exchange Rates API
- Store data in MySQL database
- CRUD operations for countries
- Filter by region and currency
- Sort by GDP, population, or name
- Generate summary images
- Status endpoint

## Tech Stack

- C# ASP.NET Core 8.0
- Entity Framework Core
- MySQL Database
- SkiaSharp for image generation
- Azure App Service

## Prerequisites

- .NET 8.0 SDK
- MySQL 8.0 or higher
- Visual Studio 2022

## Local Setup

### 1. Clone repository
```bash
git clone https://github.com/psalmtium/CountryCurrencyAPI.git
cd country-currency-api
```

### 2. Install dependencies
```bash
dotnet restore
```

### 5. Run application
```bash
dotnet run
```

API runs on: http://localhost:5000

Swagger UI: http://localhost:5000/swagger

## Endpoints

### POST /countries/refresh
Fetches data from external APIs and updates database.

### GET /countries
Returns all countries. Supports filtering and sorting.

Query parameters:
- `region` - Filter by region (e.g., Africa, Europe)
- `currency` - Filter by currency code (e.g., USD, NGN)
- `sort` - Sort results (gdp_desc, gdp_asc, population_desc, population_asc, name_asc, name_desc)

### GET /countries/{name}
Returns specific country by name.

### DELETE /countries/{name}
Deletes a country record.

### GET /status
Returns total countries and last refresh timestamp.

### GET /countries/image
Returns generated summary image.

## Deployment

Deployed on Azure App Service with Azure Database for MySQL.


## Author

Samuel Akinyemi
