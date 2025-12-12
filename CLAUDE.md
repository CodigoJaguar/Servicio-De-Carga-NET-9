# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Development Commands

### Build and Run
- Build: `dotnet build`
- Run: `dotnet run --project ServicioDeCarga`
- Clean: `dotnet clean`

### Docker Commands
- Build Docker image: `docker build -t serviciodecarga .`
- Run in container: `docker run serviciodecarga`

### SQL Server Docker Setup
The application uses SQL Server running in Docker. To set up the database container:
```bash
docker run -d -e SA_PASSWORD=C0ntrasena -e SQLSERVER_DATABASE=Test -e SQLSERVER_USER=davinci -e SQLSERVER_PASSWORD=C0ntraena -p 27017:1433 exoplatform/sqlserver
```

## Project Architecture

### Core Components
- **Program.cs**: Entry point - initializes Carga service and tests database connection
- **Services/Carga.cs**: Main service class handling file processing and data loading
- **Data/DapperRepository.cs**: Database access layer using Dapper ORM
- **Functions.cs**: Utility functions for file parsing and data validation

### Data Flow
1. Application reads text files from `D:\CARGA` directory
2. Files are parsed as CSV with comma separators
3. Column structure is retrieved from `ArchiveVersions` table
4. Data is bulk inserted into `PagosClientes` table using SqlBulkCopy

### Configuration
- **appsettings.json**: Contains connection strings for different environments:
  - `LocalConnection`: Local SQL Server Express
  - `DockerConnection`: Basic Docker setup
  - `DockerConnectionGPT`: Current Docker configuration
- Default connection used: `DockerConnectionGPT`

### Key Dependencies
- **Dapper 2.1.66**: ORM for database operations
- **Microsoft.Data.SqlClient 6.1.1**: SQL Server connectivity
- **Microsoft.Extensions.Configuration.Json 9.0.8**: Configuration management
- **Target Framework**: .NET 9.0

### Important Notes
- File processing expects CSV format with comma delimiters
- First row in files is treated as header and removed during insertion
- Column validation ensures file structure matches database schema
- Application handles multiple files in batch processing
- Error handling includes file-level and record-level exception management