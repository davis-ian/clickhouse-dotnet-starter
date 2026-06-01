# AGENTS.md — ClickHouseStarter

Guidance for any AI agent or code generation tool working in this repository.
Read this file before writing or modifying any code. These rules are not suggestions.

---

## Project Overview

This is a .NET 10 ASP.NET Core Minimal API starter kit demonstrating a production-ready
ClickHouse analytics integration. The code is a commercial product sold as a reference
implementation. Clarity, correctness, and buyability are the primary goals. A buyer
should be able to read every file and understand exactly what is happening and why.

---

## Language and Runtime

- Target **.NET 10** and the latest stable C# version that ships with it.
- Enable top-level statements in `Program.cs` only. All other files use standard class
  declarations.
- Use `<Nullable>enable</Nullable>` in every project. This is already set in
  `Directory.Build.props` -- do not disable it per-file.
- Treat nullable warnings as errors. Never use the null-forgiving operator (`!`) unless
  interfacing with a library that cannot express nullability, and always leave a comment
  explaining why when you do.

---

## Code Style

### Naming

| Construct | Convention |
|-----------|------------|
| Private fields | `_camelCase` |
| Properties | `PascalCase` |
| Local variables | `camelCase` |
| Async methods | `DoSomethingAsync()` -- always suffix |
| Interfaces | `IFoo` |
| Constants | `PascalCase` (not `ALL_CAPS`) |
| Generic type parameters | `T`, `TResult`, `TError` |

- Do not abbreviate. `connectionFactory` not `connFac`. This codebase is read by
  buyers who are learning from it.
- Method names are verbs or verb phrases: `GetMainStatsAsync`, `ApplyReportFilter`,
  `BuildConnection`.
- Avoid noise words: not `ReportServiceHelper` or `ReportManager` -- just `ReportService`.

### Language Features

- Use **collection expressions** (`[item1, item2]`) instead of `new List<T> { }`.
- Use **primary constructors** only when the constructor body is trivial assignment.
  If there is any validation logic, use a traditional constructor.
- Use **records** for all DTOs and filter objects. They are immutable by default and
  equality by value is the correct semantic for request/response shapes.
- Use **pattern matching** and switch expressions to flatten conditionals.
- Use `var` when the type is obvious from the right-hand side. Use explicit types when
  the type is not immediately clear.

---

## Project Structure

```
src/ClickHouseStarter.Api/
├── Endpoints/          # Minimal API route registration only -- no logic here
├── Services/           # ReportService and any other domain services
├── Infrastructure/     # ClickHouseConnectionFactory, DI extension methods
├── Models/             # Request records, response DTOs, ReportFilter
└── Program.cs          # Host setup, DI registration, middleware, route mapping
tools/Seeder/           # Console app -- schema creation and sample data insertion
sql/                    # Raw .sql files for schema and seed reference
```

- Do not create a `Controllers/` folder. This project uses Minimal APIs exclusively.
- Do not add projects that are not already in the solution unless explicitly instructed.
- Use `Directory.Build.props` for shared settings. Do not repeat `<Nullable>`,
  `<TreatWarningsAsErrors>`, or `<TargetFramework>` in individual `.csproj` files.

---

## Dependency Injection

- Use **constructor injection** exclusively. Never use `IServiceProvider` inside
  business logic.
- Lifetimes:
  - `ClickHouseConnectionFactory` -- **Singleton** (stateless, reuses connections)
  - `ReportService` -- **Scoped** (per-request, receives factory via constructor)
- Never inject a Scoped service into a Singleton.
- Do not create an interface for a class that will never have a second implementation.
  `ReportService` does not need `IReportService` unless tests require a mock boundary.

---

## Async and Cancellation

- Every method that touches ClickHouse is `async` and returns `Task` or `Task<T>`.
- Never use `.Result` or `.Wait()` on a Task anywhere in this codebase.
- Every public async method accepts a `CancellationToken ct` as its last parameter
  and passes it to every downstream async call. This propagates request cancellation
  through to the ClickHouse query.
- Do not use `async void`. Ever.
- Do not use `ValueTask` unless a specific allocation bottleneck has been identified
  via profiling.

---

## ClickHouse Query Rules

- All queries use **named parameters** via `command.AddParameter(name, value)`.
  Never interpolate values into SQL strings.
- `ApplyReportFilter` is the single place where `WHERE` clauses are constructed from
  a `ReportFilter`. Do not duplicate filter logic across query methods.
- Return empty collections (`[]`) when a query produces no rows. Never return `null`
  from a method with a collection return type.
- Log a warning when any query exceeds 500ms. Use the injected `ILogger` -- do not
  use `Console.WriteLine` anywhere in production code paths.
- Do not use `SELECT *`. Always name columns explicitly so the schema contract is clear
  to the buyer.

---

## API and Endpoints

- Endpoint handlers in `Endpoints/` do three things only: bind input, call a service,
  return a typed result. No query logic, no ClickHouse references, no `if` chains.
- Use `TypedResults` (not `Results`) so OpenAPI/Scalar reflects the correct response
  shape.
- Return `TypedResults.ValidationProblem(...)` for input validation failures.
- Return `TypedResults.Ok(result)` for success.
- All endpoints accept `ReportFilter` bound from the query string plus any
  endpoint-specific parameters (`dimension`, `topN`, `steps`).
- Mount Scalar UI at `/scalar` for interactive exploration. Do not remove it -- it is
  part of the buyer experience.

---

## Error Handling

- Use a result type (`Result<T, TError>` or equivalent) for expected failure paths
  inside `ReportService` (e.g., invalid date range, unknown dimension).
- Use exceptions only for genuinely unexpected conditions (infrastructure failure,
  violated invariant).
- Do not swallow exceptions. Every `catch` either re-throws or logs and communicates
  the failure to the caller.
- Global exception handling middleware in `Program.cs` maps unhandled exceptions to
  RFC 7807 problem detail responses. Do not add try/catch inside endpoint handlers.

---

## What Not to Do

- Do not add authentication, rate limiting, or caching. These are explicitly out of
  scope for v1 and are called out in the README. Adding them bloats the starter and
  increases the surface area a buyer has to understand.
- Do not add a frontend project. The scope is the API layer only.
- Do not use `static` mutable state anywhere.
- Do not use a service locator or resolve services from `IServiceProvider` at runtime.
- Do not create deep inheritance hierarchies. Prefer composition.
- Do not use magic strings. Connection config keys, dimension names, and event names
  are constants or enums.
- Do not add a NuGet package without a clear reason. Every dependency a buyer has to
  restore is a dependency they have to understand and maintain.

---

## Commit and PR Hygiene

- Commit messages are imperative present tense: `Add ClickHouseConnectionFactory`,
  not `Added` or `Adding`.
- One logical change per commit. Do not bundle infrastructure work with feature work.
- The `main` branch must always build and pass `dotnet run` against the Docker Compose
  ClickHouse instance.
