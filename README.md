# Bizgurukul Order Management API

## 1. Project Overview

Bizgurukul Order Management API is a RESTful Web API developed using ASP.NET Core 8, Entity Framework Core, and SQL Server.

The application provides secure order management functionality with role-based authorization for Admin and Customer users.

The project follows Clean Architecture with Generic Repository, Specific Repositories, and Unit of Work patterns.

## 2. Technologies Used

- C#
- ASP.NET Core 8 Web API
- .NET 8
- Entity Framework Core 8
- SQL Server
- ASP.NET Core Identity Password Hasher
- JWT Authentication
- Swagger / OpenAPI
- xUnit
- Moq
- Visual Studio

## 3. Architecture

The solution follows Clean Architecture.

```text
Bizgurukul.OrderManagement
│
├── src
│   ├── Bizgurukul.OrderManagement.API
│   ├── Bizgurukul.OrderManagement.Application
│   ├── Bizgurukul.OrderManagement.Domain
│   └── Bizgurukul.OrderManagement.Infrastructure
│
├── tests
│   └── Bizgurukul.OrderManagement.Tests
│
└── Bizgurukul.OrderManagement.sln
```

### Domain Layer

Contains:
- Entities
- Enums
- Core business models

### Application Layer

Contains:
- DTOs
- Service interfaces
- Repository interfaces
- Application services
- Custom exceptions
- JWT settings

### Infrastructure Layer

Contains:
- Entity Framework Core DbContext
- Entity configurations
- Database migrations
- Generic Repository
- Specific Repositories
- Unit of Work
- Database initializer

### API Layer

Contains:
- Controllers
- JWT authentication configuration
- Authorization
- Swagger configuration
- Global exception middleware

### Test Layer

Contains:
- Service unit tests
- Controller unit tests
- xUnit
- Moq

## 4. Features

- JWT-based authentication.
- Role-based authorization (Admin and Customer).
- Password hashing.
- Product creation and updating.
- Product listing.
- Order placement.
- Stock validation and automatic stock deduction.
- Prevention of partial orders when stock is insufficient.
- Order cancellation with stock restoration.
- Sequential order status transitions.
- Order history.
- Pagination.
- Order ownership validation.
- Global exception handling.
- SQL Server database integration.

## 5. User Roles

### Admin

- Login.
- Create products.
- Update products.
- View products.
- View customer orders.
- Update order status.

### Customer

- Login.
- View products.
- Place orders.
- View personal orders.
- View individual orders.
- Cancel eligible orders.

## 6. Database Configuration

Database: SQL Server

Database name: BizgurukulOrderManagementDb

Example connection string:

```text
Server=(localdb)\MSSQLLocalDB;Database=BizgurukulOrderManagementDb;Trusted_Connection=True;TrustServerCertificate=True;
```

The connection string and JWT secrets are stored using ASP.NET Core User Secrets.

## 7. Configure User Secrets

Navigate to the API project:

```powershell
cd src/Bizgurukul.OrderManagement.API
```

Initialize User Secrets if not already initialized:

```powershell
dotnet user-secrets init
```

Configure the database connection string:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=(localdb)\MSSQLLocalDB;Database=BizgurukulOrderManagementDb;Trusted_Connection=True;TrustServerCertificate=True;"
```

Configure JWT settings:

```powershell
dotnet user-secrets set "JwtSettings:Issuer" "Bizgurukul.OrderManagement"
dotnet user-secrets set "JwtSettings:Audience" "Bizgurukul.OrderManagement.Client"
dotnet user-secrets set "JwtSettings:SecretKey" "YOUR_PRIVATE_SECRET_KEY"
dotnet user-secrets set "JwtSettings:ExpiryMinutes" "60"
```

Configure seed users:

```powershell
dotnet user-secrets set "SeedUsers:AdminEmail" "admin@example.com"
dotnet user-secrets set "SeedUsers:AdminPassword" "YOUR_ADMIN_PASSWORD"

dotnet user-secrets set "SeedUsers:CustomerEmail" "customer@example.com"
dotnet user-secrets set "SeedUsers:CustomerPassword" "YOUR_CUSTOMER_PASSWORD"
```

Replace example credentials and the JWT placeholder with your own values. Never commit real secrets to source control.

## 8. Database Migration

Run the following commands from the solution root:

```powershell
dotnet ef database update --project src/Bizgurukul.OrderManagement.Infrastructure --startup-project src/Bizgurukul.OrderManagement.API
```

The application also runs database migrations and initializes the configured Admin and Customer users at startup.

## 9. Run the Application

From the solution root:

```powershell
dotnet restore
dotnet build
dotnet run --project src/Bizgurukul.OrderManagement.API
```

Open the Swagger URL displayed in the terminal.

## 10. API Endpoints

### Authentication

| Method | Endpoint | Description |
|---|---|---|
| POST | `/auth/login` | Login and generate JWT token |

### Products

| Method | Endpoint | Authorization | Description |
|---|---|---|---|
| POST | `/products` | Admin | Create product |
| PUT | `/products/{id}` | Admin | Update product |
| GET | `/products` | Authenticated | Get all products |

### Orders

| Method | Endpoint | Authorization | Description |
|---|---|---|---|
| POST | `/orders` | Customer | Place order |
| GET | `/orders` | Customer | Get personal orders with pagination |
| GET | `/orders/{id}` | Owner/Admin | Get order by ID |
| POST | `/orders/{id}/cancel` | Owner/Admin | Cancel eligible order |
| PUT | `/orders/{id}/status` | Admin | Move order to next status |

## 11. Order Business Rules

1. An order cannot be placed when product stock is insufficient.
2. Stock is deducted when an order is placed.
3. An order is not partially created if any product has insufficient stock.
4. Product unit price is saved at the time of purchase.
5. Customers can only access their own orders.
6. Customers can cancel only Pending or Confirmed orders.
7. Stock is restored after successful cancellation.
8. Order status follows this sequence:

```text
Pending → Confirmed → Shipped → Delivered
```

9. Order status cannot move backward or skip a stage.

## 12. HTTP Response Codes

| Status Code | Description |
|---|---|
| 200 | OK |
| 201 | Created |
| 400 | Bad Request |
| 401 | Unauthorized |
| 403 | Forbidden |
| 404 | Not Found |
| 409 | Conflict |
| 500 | Internal Server Error |

## 13. Run Unit Tests

Run all unit tests:

```powershell
dotnet test
```

The project currently contains 32 passing unit tests covering service and controller behavior.

## 14. Design Patterns

- Clean Architecture
- Generic Repository Pattern
- Specific Repository Pattern
- Unit of Work Pattern
- Dependency Injection
- DTO Pattern
- Middleware Pattern

## 15. Author

**Project:** Bizgurukul Order Management API  
**Framework:** ASP.NET Core 8 Web API  
**Database:** SQL Server  
**Testing:** xUnit and Moq