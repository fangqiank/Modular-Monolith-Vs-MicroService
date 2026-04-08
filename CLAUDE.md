# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Build & Run

```bash
# Restore and build
dotnet build ModularMonolithVsMicroService.slnx

# Run the Host (web API)
dotnet run --project Host

# Run with HTTPS
dotnet run --project Host --launch-profile https
```

- HTTP: `http://localhost:5245`
- HTTPS: `https://localhost:7182`
- Scalar API docs available at `/scalar/v1` in Development

No test projects exist yet.

## Architecture

This is a **modular monolith** demo comparing modular monolith vs microservices patterns. The solution contains 5 projects targeting .NET 10:

```
Host/          - ASP.NET Core composition root (controllers, DI wiring)
Orders/        - Orders module (domain + infrastructure + public API)
Inventory/     - Inventory module (domain + infrastructure + public API)
Shipping/      - Shipping module (public API only, in-memory storage)
Shared/        - Shared kernel (abstractions, DTOs, events, infrastructure)
```

### Module Structure Pattern

Each module follows the same internal structure:

```
Module/
  Domain/           - Entities, value objects, domain logic
  Infrastructure/   - EF Core DbContext, repositories
  PublicApi/        - IXxxModuleApi interface + implementation (module's public contract)
  XxxModuleServiceCollectionExtensions.cs  - DI registration entry point
```

Modules expose functionality exclusively through their `IXxxModuleApi` interface (extending `Shared.Abstractions.IModuleApi`). Cross-module calls go through these interfaces, never through direct domain/infrastructure references.

### Inter-Module Communication

- **Event-driven**: Modules publish events via `IEventPublisher` (currently `InMemoryEventPublisher`)
- **Handlers**: Implement `INotificationHandler<TEvent>` and are auto-registered via assembly scanning in `Host/Program.cs`
- **Events flow**: `OrderCreatedEvent` -> `OrderCreatedHandler` (Inventory) -> reserves stock

### Shared Kernel (`Shared/`)

- `Abstractions/` - `IModuleApi`, `IEventPublisher`, `INotificationHandler<T>`, `IRepository<TEntity, TId>`
- `Events/` - Cross-module event records (`OrderCreatedEvent`, `StockReservedEvent`, `StockReleaseFailedEvent`)
- `Dtos/` - Shared DTOs
- `Infrastructure/` - `InMemoryEventPublisher` implementation

### Data Storage

- SQLite via EF Core, configured in `Host/appsettings.json`
- `OrdersDb` - Orders with OrderLines (owned entities)
- `InventoryDb` - Products with stock tracking
- Shipping module uses in-memory dictionary (no database)

## Conventions

- C# primary constructors used throughout
- Domain entities use private constructors + static factory methods (`Entity.Create(...)`)
- Module DI registration follows the pattern: `services.AddXxxModule(configuration)` extension method
- Each module's `IXxxModuleApi` implementation is `internal` to the module project
- Events are `sealed record` types

## Note

The `.slnx` solution file only lists the Shared project. To build all projects together, you may need to add Host, Orders, Inventory, and Shipping to the solution.
