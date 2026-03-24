# ✈️ UYS – Flight Management System (Uçuş Yönetim Sistemi)

A **microservices-based flight management system** built with **.NET 9**, designed to handle flight operations, reference data management, real-time event streaming, and user authentication for aviation operations.

> 🚧 **Status:** Actively in development — backend services are functional, frontend is planned.

---

## Architecture Overview

```
                         ┌──────────────────┐
                         │   Client (TBD)   │
                         └────────┬─────────┘
                                  │
                         ┌────────▼─────────┐
                         │   API Gateway    │
                         │   (YARP :5000)   │
                         └──┬───┬───┬───┬───┘
                            │   │   │   │
              ┌─────────────┘   │   │   └─────────────┐
              │                 │   │                   │
     ┌────────▼───────┐ ┌──────▼───▼──────┐  ┌────────▼────────┐
     │   Identity     │ │    Flight       │  │   Reference     │
     │   Service      │ │    Service      │  │   Manager       │
     │   (:5002)      │ │    (:5004)      │  │   (:5006)       │
     └───────┬────────┘ └───────┬─────────┘  └────────┬────────┘
             │                  │                      │
     ┌───────▼──┐        ┌─────▼────┐          ┌──────▼─────┐
     │ MySQL    │        │ MySQL    │          │  MySQL     │
     │ :3307    │        │ :3308    │          │  :3309     │
     └──────────┘        └─────┬───┘          └────────────┘
                               │ Kafka Event
                         ┌─────▼─────────┐
                         │ Flight Archive │
                         │ Service (:5008)│
                         └───────┬────────┘
                           ┌─────▼──────┐
                           │ PostgreSQL │
                           │   :5432    │
                           └────────────┘
              ┌──────────┐              ┌──────────┐
              │  Redis   │              │  Kafka   │
              │  :6379   │              │  :9092   │
              └──────────┘              └──────────┘
```

## Tech Stack

| Layer              | Technology                                      |
|--------------------|--------------------------------------------------|
| **Runtime**        | .NET 9                                           |
| **API Gateway**    | YARP (Yet Another Reverse Proxy)                 |
| **Auth**           | JWT (Access + Refresh Tokens), OTP via SMS       |
| **Databases**      | MySQL 8.0 (Identity, Flight, Reference), PostgreSQL 16 (Archive) |
| **Caching**        | Redis 7                                          |
| **Event Streaming**| Apache Kafka (Confluent 7.5)                     |
| **Architecture**   | Clean Architecture (Domain → Application → Infrastructure → API) |
| **Containerization**| Docker Compose                                  |

## Microservices

### 1. API Gateway (`src/Gateway/ApiGateway`)
- Routes all client requests to appropriate services via YARP reverse proxy
- Handles JWT token validation centrally
- Route-based authorization policies

### 2. Identity Service (`src/Services/IdentityService.API`)
- User registration & authentication (login/logout)
- JWT access token + refresh token flow
- OTP verification via SMS (VatanSMS integration)
- Role-based access control (Admin, Operator, Viewer)
- Redis-backed token store (DB 1)
- Password hashing with PBKDF2 (100K iterations)

### 3. Flight Service (`src/Services/FlightService`)
- CRUD operations for flight records
- Flight status management with business rules
- Publishes flight events to Kafka (`flight.events` topic)
- Redis caching for frequently accessed data (DB 0)
- FluentValidation for request validation
- Clean Architecture: Domain → Application → Infrastructure → API

### 4. Reference Manager (`src/Services/ReferenceManager`)
- Manages aviation reference data: Airlines, Stations (Airports), Aircraft Types, Routes, Flight Types
- Seed data for initial setup
- Redis caching with configurable expiration
- FluentValidation + AutoMapper
- Clean Architecture with full layer separation

### 5. Flight Archive Service (`src/Services/FlightArchive`)
- Kafka consumer — listens to `flight.events` topic
- Archives flight data in PostgreSQL for long-term storage
- Event-driven architecture (no direct API calls from other services)
- Automatic archival on flight creation/update events

### Shared Library (`src/Shared/UYS.Shared`)
- Common DTOs, event contracts, JWT settings, and constants
- Shared across all microservices

## Project Structure

```
UYS.sln (15 projects)
├── docker-compose.example.yml
├── src/
│   ├── Gateway/
│   │   └── ApiGateway/                  # YARP API Gateway
│   ├── Services/
│   │   ├── IdentityService.API/         # Auth & User Management
│   │   ├── FlightService/
│   │   │   ├── FlightService.API/       # API Layer
│   │   │   ├── FlightService.Application/  # Business Logic
│   │   │   ├── FlightService.Domain/       # Entities & Interfaces
│   │   │   └── FlightService.Infrastructure/# EF Core, Redis, Kafka
│   │   ├── ReferenceManager/
│   │   │   ├── ReferenceManager.API/
│   │   │   ├── ReferenceManager.Application/
│   │   │   ├── ReferenceManager.Domain/
│   │   │   └── ReferenceManager.Infrastructure/
│   │   └── FlightArchive/
│   │       ├── FlightArchive.API/
│   │       ├── FlightArchive.Application/
│   │       ├── FlightArchive.Domain/
│   │       └── FlightArchive.Infrastructure/
│   └── Shared/
│       └── UYS.Shared/                  # Shared DTOs, Events, Settings
```

## Getting Started

### Prerequisites
- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/)

### 1. Clone & Configure

```bash
git clone https://github.com/OkanT6/UYS-Flight-Management-System.git
cd UYS-Flight-Management-System
```

Copy the example configuration files and update with your own credentials:

```bash
# Copy docker-compose example
cp docker-compose.example.yml docker-compose.yml

# Copy appsettings examples for each service
cp src/Gateway/ApiGateway/appsettings.Example.json src/Gateway/ApiGateway/appsettings.json
cp src/Services/IdentityService.API/appsettings.Example.json src/Services/IdentityService.API/appsettings.json
cp src/Services/FlightService/FlightService.API/appsettings.Example.json src/Services/FlightService/FlightService.API/appsettings.json
cp src/Services/ReferenceManager/ReferenceManager.API/appsettings.Example.json src/Services/ReferenceManager/ReferenceManager.API/appsettings.json
cp src/Services/FlightArchive/FlightArchive.API/appsettings.Example.json src/Services/FlightArchive/FlightArchive.API/appsettings.json
```

### 2. Start Infrastructure

```bash
docker-compose up -d
```

This starts: MySQL (×3), PostgreSQL, Redis, Kafka, Zookeeper, Redis Commander (:8081), Kafka UI (:8090)

### 3. Run Services

Open the solution in Visual Studio 2022 and run with the multi-startup profile, or:

```bash
dotnet run --project src/Gateway/ApiGateway
dotnet run --project src/Services/IdentityService.API
dotnet run --project src/Services/FlightService/FlightService.API
dotnet run --project src/Services/ReferenceManager/ReferenceManager.API
dotnet run --project src/Services/FlightArchive/FlightArchive.API
```

### 4. Test the API

All requests go through the API Gateway at `https://localhost:5001`:

```bash
# Register a new user
POST /api/auth/register

# Login
POST /api/auth/login

# Get flights (requires JWT)
GET /api/flights
Authorization: Bearer <token>
```

## API Endpoints (via Gateway :5000/:5001)

| Method | Endpoint                    | Auth     | Service          |
|--------|-----------------------------|----------|------------------|
| POST   | `/api/auth/register`        | API Key  | Identity         |
| POST   | `/api/auth/login`           | —        | Identity         |
| POST   | `/api/auth/refresh`         | —        | Identity         |
| GET    | `/api/users/*`              | JWT      | Identity         |
| GET    | `/api/flights/*`            | JWT      | Flight           |
| GET    | `/api/airlines/*`           | JWT      | Reference        |
| GET    | `/api/stations/*`           | JWT      | Reference        |
| GET    | `/api/aircraft-types/*`     | JWT      | Reference        |
| GET    | `/api/routes/*`             | JWT      | Reference        |
| GET    | `/api/flight-types/*`       | JWT      | Reference        |
| GET    | `/api/archive/*`            | JWT      | Flight Archive   |

## Monitoring & Management UIs

| Tool             | URL                    | Purpose              |
|------------------|------------------------|----------------------|
| Redis Commander  | http://localhost:8081  | Browse Redis data    |
| Kafka UI         | http://localhost:8090  | Monitor Kafka topics |

## Configuration

All services require `appsettings.json` files (excluded from version control). Example templates (`appsettings.Example.json`) are provided for each service. Key settings to configure:

- **Database passwords** — MySQL root password, PostgreSQL password
- **JWT secret key** — Must be identical across all services
- **Redis connection** — Default `localhost:6379`
- **Kafka bootstrap** — Default `localhost:9092`
- **SMS provider** — VatanSMS API credentials (for OTP)

## License

This project is developed as a learning/internship project.

## Author

**Okan Topdemir** — Computer Engineering Graduate & Software Developer
