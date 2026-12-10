---
name: "Lab 4: Order summary endpoint"
about: Scoped task to delegate to Copilot cloud agent in Lab 4.
title: "Add GET /orders/summary with totals per customer tier"
---

## Goal

Add a read-only `GET /orders/summary` endpoint to the OrderFlow API that reports order totals overall and for each customer tier.

## Context

- API routes are in `src/OrderFlow.Api/Program.cs`. Keep the existing `/orders/{id:guid}` route unchanged.
- Orders are read through `OrderService` in `src/OrderFlow.Core/Services/OrderService.cs`.
- Use the existing `OrderSummary` and `TierSummary` records in `src/OrderFlow.Core/Models/OrderSummary.cs` as the response shape.
- Tests live in `tests/OrderFlow.Tests`. Follow the Arrange-Act-Assert style in `DiscountCalculatorTests.cs` and the in-process API style in `OrdersApiTests.cs`.

## Acceptance criteria

- [ ] `GET /orders/summary` returns `200 OK` with `orderCount`, `subtotal`, `discountAmount`, and `total` across all stored orders.
- [ ] The response has a `tiers` array with exactly one entry for each of `Standard`, `Silver`, and `Gold`, in that order, each with the same four fields. A tier with no orders reports zeros.
- [ ] Amounts are sums of the values already stored on each order. Do not recalculate discounts.
- [ ] With no orders, every count and amount is zero and all three tiers are still listed.
- [ ] Unit tests cover the aggregation, including the empty case and a tier with no orders.
- [ ] An API test calls `GET /orders/summary` against the seeded data.
- [ ] `src/OrderFlow.Api/OrderFlow.Api.http` has a new numbered request for the summary with its expected status.
- [ ] `README.md` lists the endpoint in the endpoint contract table.
- [ ] `dotnet build ./OrderFlow.sln` and `dotnet test ./OrderFlow.sln --no-build` pass, and the CI workflow passes on both Windows and Linux.

## Out of scope

- Paging or sorting.
- Changes to discount rules, order creation, validation, or `LegacyPricingEngine`.
- New packages, persistence, authentication, or Swagger/OpenAPI UI.
