
# ECommerce Microservices

A simple microservices learning project built using ASP.NET Core.

## Services

### OrderService
Handles order-related operations and communicates with ProductService.

### ProductService
Provides product information through REST API endpoints.

## Technology Stack

- C#
- ASP.NET Core
- .NET 10
- REST API
- HttpClient
- Git and GitHub

## Project Structure

```text
ECommerce/
├── OrderService/
└── ProductService/
```

## How to Run

Run ProductService first:

```bash
cd ProductService
dotnet run
```

Then open another terminal and run OrderService:

```bash
cd OrderService
dotnet run
```

## Learning Objectives

- Understand microservices
- Implement service-to-service communication
- Use HttpClient
- Learn Git and GitHub
