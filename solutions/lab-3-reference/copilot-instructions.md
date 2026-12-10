# OrderFlow repository instructions

OrderFlow is a .NET 10 (C# 14) training app: a Minimal API over a thread-safe, in-memory order store.

## Layout
- `src/OrderFlow.Core`: models, `InMemoryOrderRepository`, and services (`OrderService`, `DiscountCalculator`). Business rules live here.
- `src/OrderFlow.Api/Program.cs`: HTTP routes only. Keep handlers thin and call `OrderService`.
- `tests/OrderFlow.Tests`: xUnit tests, including in-process API tests that use `WebApplicationFactory<Program>`.
- `solutions/` holds workshop answer material. Do not read or copy from it unless the user asks.

## Conventions
- Use `decimal` for money. Round a discount once with `decimal.Round(value, 2, MidpointRounding.AwayFromZero)`.
- Report invalid input by throwing `OrderValidationException` with JSON-style field paths such as `lines[0].quantity`. The API already maps it to a 400 validation problem.
- Keep `Order` immutable: no setters and no mutable collections.
- Enums are JSON strings. Do not accept numeric enum values.
- Use synthetic data only, with `@example.test` addresses. Never add real customer data or secrets, and never log request bodies or customer emails.
- Do not add NuGet packages, databases, or external services without asking.

## Verify changes
- Build: `dotnet build ./OrderFlow.sln`
- Test: `dotnet test ./OrderFlow.sln --no-build` (build first).
- On Windows, stop the running API before building, or the build cannot overwrite its files.
- When an endpoint changes, update `src/OrderFlow.Api/OrderFlow.Api.http` and the README endpoint table.
