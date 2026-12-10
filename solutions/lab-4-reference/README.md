# Lab 4 reference: order summary

Two patches mirror the two stages of the lab:

1. [`lab-4-summary.patch`](lab-4-summary.patch): what the [issue template](../../.github/ISSUE_TEMPLATE/lab4-cloud-agent.md) asks for.
2. [`lab-4-status-filter.patch`](lab-4-status-filter.patch): what the steering message adds. Apply it after the first patch.

Use them for the static instructor fallback, to compare with the cloud agent's pull request, or to check behavior locally. They are reference answers, not evidence that an agent ran.

## Stage 1: the issue

**Contract:** `GET /orders/summary` returns `200` with `orderCount`, `subtotal`, `discountAmount`, `total`, and `tiers`: one entry each for `Standard`, `Silver`, and `Gold`, in that order, with the same fields. Amounts are sums of the values already stored on each order, so a later discount-rule change does not rewrite history. With no orders, everything is zero and all three tiers are still listed.

| File | Change |
| --- | --- |
| `src/OrderFlow.Core/Services/OrderService.cs` | `GetSummary()` and a static `Summarize(...)` using the existing `OrderSummary` and `TierSummary` records |
| `src/OrderFlow.Api/Program.cs` | `MapGet("/orders/summary", ...)`; the existing `{id:guid}` route constraint keeps it separate from `/orders/{id}` |
| `tests/OrderFlow.Tests/OrderSummaryTests.cs` | New: empty input, stored values not recalculated, a tier with no orders, seeded data |
| `tests/OrderFlow.Tests/OrdersApiTests.cs` | `GET /orders/summary` against the seed data |
| `src/OrderFlow.Api/OrderFlow.Api.http` | Request **8. Get the order summary** |
| `README.md` | Endpoint contract row |

With the starter's six sample orders, the summary is: 6 orders, subtotal 370.76, discount 26.41, total 344.35; two orders per tier (Standard total 49.50, Silver 108.80, Gold 186.05).

## Stage 2: the steering message

> Also accept an optional `status` query parameter on `GET /orders/summary`. When it is omitted, summarize all orders. When it names an order status (Pending, Processing, Completed, or Cancelled, in any letter case), summarize only orders with that status. When it is empty or is not one of those names, return 400 with a validation problem. Add tests for each case and a REST Client example that uses the parameter.

| Request | Result |
| --- | --- |
| `/orders/summary` | `200`, all 6 orders |
| `/orders/summary?status=Completed` | `200`, 2 orders |
| `/orders/summary?status=pending` | `200`, 2 orders |
| `/orders/summary?status=` | `400`, `errors.status` |
| `/orders/summary?status=Shipped` | `400`, `errors.status` |
| `/orders/summary?status=2` | `400`, `errors.status` (numbers are not status names) |

The handler reads the raw query string so that an empty `status=` is rejected rather than treated as "no filter".

## Results recorded during rehearsal

| Step | Result |
| --- | --- |
| Starter | `GET /orders/summary` returns `404` |
| Stage 1 tests without production code | Build fails: `OrderService` has no `Summarize` |
| Stage 1 complete | 49 tests pass; smoke test passes |
| Stage 2 tests on stage 1 code | Build fails: no `GetSummary` overload takes a status |
| Stage 2 complete | 56 tests pass; smoke test passes; the table above was observed over real HTTP |

## Apply them

PowerShell or Bash, from the repository root of an unchanged starter copy:

```text
git stash push --include-untracked -m "before lab 4 reference"
git apply --check solutions/lab-4-reference/lab-4-summary.patch
git apply solutions/lab-4-reference/lab-4-summary.patch
git apply --check solutions/lab-4-reference/lab-4-status-filter.patch
git apply solutions/lab-4-reference/lab-4-status-filter.patch
dotnet build ./OrderFlow.sln
dotnet test ./OrderFlow.sln --no-build
```

The patches edit `README.md`, `OrderFlow.Api.http`, `Program.cs`, `OrderService.cs`, and `OrdersApiTests.cs`. If you have already changed those files (for example in Lab 1, which also edits `OrderService.cs` and `OrdersApiTests.cs`), `git apply --check` may report a conflict and changes nothing; apply the patches in a fresh copy instead.
