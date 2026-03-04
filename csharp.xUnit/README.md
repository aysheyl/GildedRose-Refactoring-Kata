# Gilded Rose Refactoring Kata

A refactored implementation of the [Gilded Rose Kata](https://github.com/emilybache/GildedRose-Refactoring-Kata) using **C# 13**, **.NET 9**, and **Clean Architecture / DDD** principles.

---

## Project Structure

---

## Architecture

This project follows **Clean Architecture** with clear separation of concerns:

- **Domain Layer** — Contains business entities, rules, and interface contracts.
- **Application Layer** — Orchestrates use cases.
- **Infrastructure Layer** — Implements repositories and factories.
- **Presentation Layer** — Entry point (console app). Depends on Application and Infrastructure layers.

### Dependency Graph

Each layer registers its own services via DI extension methods (`AddApplication()`, `AddInfrastructure()`), keeping `Startup.cs` clean and free of Domain knowledge.

---

## Business Rules

Business Rules (Literal from Original Requirements)
Item	          SellIn Change	            Quality Change	                        Notes / Constraints
General items	  Decreases by 1 per day	Decreases by 1 per day	                After sell date, Quality degrades twice as fast; Quality never negative
Aged Brie	      Decreases by 1 per day	Increases by 1 per day	                Quality never more than 40
Backstage passes  Decreases by 1 per day	Increases by 1 per day	                +3 when 7 days or less, +4 when 2 days or less; drops to 0 after concert; Quality never more than 40
Sulfuras	      Does not change	        Does not change	                        Legendary item; Quality does not change; SellIn does not matter
Conjured	      Decreases by 1 per day	Degrades twice as fast as normal items	Quality never negative; no explicit rule about post-sell-date behavior in the original spec

---

## Key Design Decisions

- **Clean Architecture** — Strict layer separation with dependencies pointing inward (Domain has no external references).
- **Factory Pattern** — `InventoryItemServiceFactory` selects the correct domain service based on item name, resolved via DI using `IServiceProvider`.
- **Repository Pattern enabling future database swap without changing business logic
- **Dependency Injection** — All services registered via `Microsoft.Extensions.DependencyInjection` with appropriate lifetimes (`Scoped` for stateful services, `Transient` for stateless domain services).
- **DI Extension Methods** — Each layer exposes an `AddX()` extension method, keeping `Startup.cs` clean and decoupled from Domain types.
- **DTOs** — `InventoryUpdateResultDto` carries before/after item state from the Application layer to the Presentation layer, keeping output concerns out of business logic.
- **Async/Await** — Repository interface is async (`Task`-based) to support future database implementations.
- **Configurable Quality Bounds** — `QualitySettings` defines `MinQuality` (default `0`) and `MaxQuality` (default `40`), validated on startup via `IValidatableObject`.

---

## Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)

---

## Run

Navigate to the `csharp.xUnit` directory and run:

To simulate a specific number of days (defaults to 2):

**In Visual Studio:**
1. Set `GildedRose` as the startup project.
2. Press __F5__ to run.
3. To pass a day count, go to __Debug > GildedRose Debug Properties > Application Arguments__ and enter a number (e.g. `30`).

---

## Test

**Command line:**

**Visual Studio:** use __Test > Run All Tests__ (__Ctrl+R, A__).

---

## Technologies

- .NET 9
- C# 13
- xUnit
- Moq