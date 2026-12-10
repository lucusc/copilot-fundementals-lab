# Lab 1 reference: quantity validation

**Patch:** [`lab-1-quantity-validation.patch`](lab-1-quantity-validation.patch). **Applies to:** the original starter (or after Lab 2, 3, or 4 changes, which touch other code).

## What it changes

| File | Change |
| --- | --- |
| `src/OrderFlow.Core/Services/OrderService.cs` | One guard in the existing line loop of `Validate` |
| `tests/OrderFlow.Tests/OrderServiceTests.cs` | Quantity 0, -1, and -25 are rejected and nothing is stored; an invalid second line is reported as `lines[1].quantity`; quantity 1 is accepted |
| `tests/OrderFlow.Tests/OrdersApiTests.cs` | A zero-quantity `POST /orders` returns `400` with a `lines[0].quantity` error |

The guard:

```csharp
if (line.Quantity <= 0)
{
    AddError($"{path}.quantity", "Quantity must be at least 1.");
}
```

The API needs no change: it already turns `OrderValidationException` into a `400` validation problem.

## Expected results

| Step | Result recorded during rehearsal |
| --- | --- |
| Starter | 44 tests pass; REST Client request 4 with quantity `0` returns `201` and total `0.00`; with `-2` returns `201` and total `-23.75` |
| Tests added, guard not yet added | 5 failures (the three quantity cases, the second-line case, and the API case); the quantity-1 case passes |
| Guard added | 50 tests pass; request 4 with quantity `0` returns `400` |

## Apply it

PowerShell or Bash, from the repository root:

```text
git stash push --include-untracked -m "lab 1 attempt"
git apply --check solutions/lab-1-reference/lab-1-quantity-validation.patch
git apply solutions/lab-1-reference/lab-1-quantity-validation.patch
dotnet build ./OrderFlow.sln
dotnet test ./OrderFlow.sln --no-build
```
