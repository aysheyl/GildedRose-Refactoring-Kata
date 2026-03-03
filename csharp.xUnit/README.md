# Gilded Rose Refactoring Kata

A refactored implementation of the [Gilded Rose Kata](https://github.com/emilybache/GildedRose-Refactoring-Kata) using **C# 13**, **.NET 9**, and **Clean Architecture / DDD** principles.

## Project Structure

## Architecture

This project follows **Clean Architecture** with clear separation of concerns:

- **Domain Layer** — Contains business entities, rules, and interface contracts. No external dependencies.
- **Application Layer** — Orchestrates use cases. Depends only on the Domain layer.
- **Infrastructure Layer** — Implements repositories and factories. Depends on the Domain layer.
- **Presentation Layer** — Entry point (console app). Depends on Application and Infrastructure layers. Has no direct reference to the Domain layer.

### Dependency Graph

Each layer registers its own services via DI extension methods (`AddApplication()`, `AddInfrastructure()`), keeping the Presentation layer clean and free of Domain knowledge.

## Business Rules

| Item | SellIn | Quality |
|------|--------|---------|
| **General items** | Decreases by 1 | Decreases by 1 (by 2 after sell date) |
| **Aged Brie** | Decreases by 1 | Increases by 1 (max 40) |
| **Backstage passes** | Decreases by 1 | Increases by 1 (by 3 ≤7 days, by 4 ≤2 days, drops to 0 after concert) |
| **Sulfuras** | Never changes | Never changes (always 80) |
| **Conjured** | Decreases by 1 | Decreases by 2 (min 0) |

## Key Design Decisions

- **Clean Architecture** — Strict layer separation with dependencies pointing inward (Domain has no external references).
- **Factory Pattern** — `InventoryItemServiceFactory` selects the correct domain service based on item name, resolved via DI using `IServiceProvider`.
- **Dependency Injection** — All services registered via `Microsoft.Extensions.DependencyInjection` with appropriate lifetimes (Scoped for stateful services, Transient for stateless domain services).
- **DI Extension Methods** — Each layer exposes an `AddX()` extension method, keeping `Startup.cs` clean and decoupled from Domain types.
- **DTOs** — `InventoryUpdateResultDto` carries before/after item state from the Application layer to the Presentation layer, keeping output concerns out of business logic.
- **Async/Await** — Repository interface is async (`Task`-based) to support future database implementations.
- **Configurable simulation** — Number of days is passed as a command-line argument (defaults to 2).

## Run

Run the inventory simulation for a specified number of days (defaults to 2):

## Test

## Technologies

- .NET 9
- C# 13
- xUnit
- Moq
- Verify (Approval Testing)
- Microsoft.Extensions.DependencyInjection