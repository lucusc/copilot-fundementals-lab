# Lab 2 reference: bulk discount

**Patch:** [`lab-2-bulk-discount.patch`](lab-2-bulk-discount.patch). **Applies to:** the original starter (or after Lab 1, 3, or 4 changes, which touch other code).

## Rule

`rate = min(tierRate + (sumOfQuantities >= 10 ? 0.10 : 0), 0.15)`, then `discountAmount = round(subtotal * rate, 2, AwayFromZero)` once, and `total = subtotal - discountAmount`.

| Tier | Fewer than 10 items | 10 or more items |
| --- | --- | --- |
| Standard | 0% | 10% |
| Silver | 5% | 15% |
| Gold | 10% | 15% (capped from 20%) |

## What it changes

| File | Change |
| --- | --- |
| `src/OrderFlow.Core/Services/DiscountCalculator.cs` | Three named constants and a capped rate |
| `tests/OrderFlow.Tests/DiscountCalculatorTests.cs` | Standard with 9, 10, and 11 items; 4 + 6 items across two lines; Silver and Gold capped at 15%; a midpoint case (15% of 7.50 = 1.125 rounds to 1.13) |

```csharp
private const int BulkQuantityThreshold = 10;
private const decimal BulkDiscountRate = 0.10m;
private const decimal MaximumDiscountRate = 0.15m;

var totalQuantity = lines.Sum(line => line.Quantity);
var bulkRate = totalQuantity >= BulkQuantityThreshold ? BulkDiscountRate : 0m;
var rate = Math.Min(DiscountRule.ForTier(tier).Rate + bulkRate, MaximumDiscountRate);
```

## Why existing tests stay green

Every existing calculator test uses fewer than 10 items. An empty line list has 0 items and still returns zeros. A `null` list is rejected before the rate is calculated. The seed-data test compares stored money with the calculator itself, so it follows the new rule automatically.

## Expected results

| Step | Result recorded during rehearsal |
| --- | --- |
| Tests added, rule not yet added | 6 failures, all new bulk tests; the 9-item case and every existing test pass |
| Rule added | 51 tests pass |
| Sample order 3 (Gold, 12 items) | Discount 12.68 and total 114.07 before; 19.01 and 107.74 after |
| Sample order 5 (Silver, exactly 10 items) | Discount 2.73 and total 51.83 before; 8.18 and 46.38 after |
| Request 4 with quantity 10 | Discount 6.25 and total 118.75 before; 18.75 and 106.25 after |

## Apply it

PowerShell or Bash, from the repository root:

```text
git stash push --include-untracked -m "lab 2 attempt"
git apply --check solutions/lab-2-reference/lab-2-bulk-discount.patch
git apply solutions/lab-2-reference/lab-2-bulk-discount.patch
dotnet build ./OrderFlow.sln
dotnet test ./OrderFlow.sln --no-build
```
