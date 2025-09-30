# DDD Microservices Project

This project demonstrates a Domain-Driven Design (DDD) architecture for a microservices system handling orders and inventory management. Built with .NET 8, it follows Clean Architecture.

## DDD Concepts

- **Bounded Context**: Isolated domains (OrderService, InventoryService).
- **Aggregate**: Root entities managing consistency (e.g., `OrderAggregate`, `ProductAggregate`).
- **Entity**: Objects with identity (e.g., `Order`, `Product`).
- **Value Object**: Immutable values (e.g., `Money`, `StockQuantity`).
- **Domain Event**: Business events (e.g., `OrderCreatedEvent`, `ProductStockUpdatedEvent`).
- **Repository**: Data access abstractions (e.g., `IOrderRepository`).
- **Application Service**: Command/query handlers (e.g., `CreateOrderCommandHandler`).

## Architecture

```
src/
├── Shared/
│   └── SharedKernel/          # Common domain logic, middleware
├── OrderService/              # Order management microservice
│   ├── .Domain/               # Business rules, aggregates
│   ├── .Application/          # Commands, queries, DTOs
│   ├── .Infrastructure/       # Persistence, external services
│   └── .API/                  # Controllers, startup
└── InventoryService/          # Inventory management microservice
    ├── .Domain/
    ├── .Application/
    ├── .Infrastructure/
    └── .API/
```

- **Shared Kernel**: Reusable components across services.
- **Clean Architecture**: Dependency inversion between layers.

## Services

- **OrderService**: Handles order creation, retrieval, and notifications.
- **InventoryService**: Manages products, stock levels, and alerts.

## Getting Started

1. **Prerequisites**: .NET 8 SDK
2. **Clone**: `git clone <repo-url>`
3. **Restore**: `dotnet restore`
4. **Run**: Navigate to each service's API folder and `dotnet run`

## Technologies

- .NET 8
- Entity Framework Core
- MediatR for
