# Lab 2: Prompting and test-first development

**Time:** about 15 minutes. **Surface:** VS Code with GitHub Copilot.

## Starting state

- The **Test OrderFlow** task passes. Lab 2 does not depend on Lab 1: start from the original starter or after Lab 1.
- The API is not running.

## Goal

Add a bulk discount by writing failing tests first, then the smallest change that makes them pass.

**Current rule** in `DiscountCalculator`: the tier sets the rate. Standard 0%, Silver 5%, Gold 10%.

**New rule:**

- When the **sum of quantities across all lines** is **10 or more**, add **10 percentage points** to the tier rate.
- Cap the combined rate at **15%**.
- Calculate the discount amount as `subtotal * rate` and round it **once** to two decimal places with `MidpointRounding.AwayFromZero`. The total is the subtotal minus that discount.

| Tier | Fewer than 10 items | 10 or more items |
| --- | --- | --- |
| Standard | 0% | 10% |
| Silver | 5% | 15% |
| Gold | 10% | 15% (capped, not 20%) |

**Files you will change:**

- `tests/OrderFlow.Tests/DiscountCalculatorTests.cs` (first)
- `src/OrderFlow.Core/Services/DiscountCalculator.cs` (second)

## 1. Start fresh and pin the context (2 minutes)

1. Start a **new chat** so earlier conversation does not steer this one. Keep **Session Target** on **Copilot** and choose **Agent** in the agent picker. Keep **Manual permissions**.
2. Attach the two files: type `#` in the chat input and pick `DiscountCalculatorTests.cs`, then `DiscountCalculator.cs`. You can also use **Add Context**. Attaching exactly these files keeps Copilot focused on the existing test style.

## 2. Red: write the tests only (5 minutes)

1. Send:

   > Using #DiscountCalculatorTests.cs and #DiscountCalculator.cs, add xUnit tests only. Do not change production code yet.
   > New rule: when the sum of quantities across all lines is at least 10, add 10 percentage points to the tier rate, and cap the combined rate at 15%. Round the discount amount once to two decimal places with MidpointRounding.AwayFromZero.
   > Cover: 9, 10, and 11 items for Standard; 10 items spread across two lines; Silver with 10 items at 15%; Gold with 10 items capped at 15% rather than 20%; and a midpoint rounding case such as Silver, 10 items at 0.75 (15% of 7.50 is 1.125, which must round to 1.13).
   > Follow the existing Arrange-Act-Assert style and do not change existing tests.

2. Review the proposed tests before accepting them. Check the expected numbers yourself; for example Gold, 10 items at 10.00 has a subtotal of 100.00, a 15% discount of 15.00, and a total of 85.00.
3. Choose **Terminal > Run Task... > Test OrderFlow**.
   - **Expected:** the build succeeds and only the **new** bulk tests fail. The 9-item case and all existing tests still pass.

Why existing tests stay green: every existing calculator test uses fewer than 10 items, an empty order has 0 items, and a `null` line collection is rejected before any rate is calculated.

The new 9-item test should already pass: it protects behavior below the threshold. The new eligible bulk cases must fail before you change the calculator; if they pass, check that they actually exercise the missing rule.

## 3. Green: implement the minimum (4 minutes)

1. Send:

   > Now change DiscountCalculator.Calculate so the new tests pass. Make the smallest change. Use named constants for the threshold, bulk rate, and cap. Keep rounding in one place. Do not change the tests.

2. Review the diff. A minimal version adds three constants and calculates the rate like this:

   ```csharp
   var totalQuantity = lines.Sum(line => line.Quantity);
   var bulkRate = totalQuantity >= BulkQuantityThreshold ? BulkDiscountRate : 0m;
   var rate = Math.Min(DiscountRule.ForTier(tier).Rate + bulkRate, MaximumDiscountRate);
   ```

3. Run **Test OrderFlow** again.
   - **Expected:** every test passes.

## 4. See the result with REST Client (3 minutes)

1. Start **OrderFlow API** from Run and Debug and open `src/OrderFlow.Api/OrderFlow.Api.http`.
2. Send request **3. Get one sample order**. It is a Gold order with 12 items.
   - **Before Lab 2:** `discountAmount` 12.68, `total` 114.07.
   - **After Lab 2:** `discountAmount` 19.01, `total` 107.74 (15%, capped).
   Sample orders are recalculated each time the API starts, so restart the API after a change to see this.
3. In request **4. Create an order**, change `"quantity": 2` to `"quantity": 10` and send it.
   - **Expected:** `201 Created` with `subtotal` 125.00, `discountAmount` 18.75, `total` 106.25. Before Lab 2 this order had a 6.25 discount.
4. Change the quantity back to `2`, then stop debugging.

**Evidence to keep:** the failing test run with only new tests red, the passing run, and the diff.

## If something goes wrong

- **Many tests fail, including old ones:** the change altered existing behavior. Ask Copilot to compare the failing tests with the rule table above.
- **The amount is off by 0.01:** look for rounding before the cap, rounding twice, or banker's rounding.
- **Build fails because a file is in use (Windows):** stop the debugger and run the task again.
- **You run out of time:** save your attempt and apply the reference change. These commands are the same in PowerShell and Bash:

  ```text
  git stash push --include-untracked -m "lab 2 attempt"
  git apply --check solutions/lab-2-reference/lab-2-bulk-discount.patch
  git apply solutions/lab-2-reference/lab-2-bulk-discount.patch
  ```

  See [the Lab 2 reference](../solutions/lab-2-reference/README.md).

## Command-line fallback

**Run only the calculator tests, then everything (PowerShell or Bash):**

```text
dotnet build ./OrderFlow.sln
dotnet test ./OrderFlow.sln --no-build --filter "FullyQualifiedName~DiscountCalculatorTests"
dotnet test ./OrderFlow.sln --no-build
```

**Create a 10-item order** with the API running (see [Lab 1](lab-1-essentials-plan.md#command-line-fallback) for how to start it).

Windows - PowerShell 7:

```powershell
$body = '{"customerEmail":"learner@example.test","customerTier":"Silver","lines":[{"productName":"Notebook","quantity":10,"unitPrice":12.50}]}'
Invoke-RestMethod -Method Post -Uri http://localhost:5050/orders -ContentType 'application/json' -Body $body
```

Linux - Bash:

```bash
curl --silent --show-error --fail \
  --request POST http://localhost:5050/orders \
  --header 'Content-Type: application/json' \
  --data '{"customerEmail":"learner@example.test","customerTier":"Silver","lines":[{"productName":"Notebook","quantity":10,"unitPrice":12.50}]}'
```

Next: [Lab 3: Customizations](lab-3-customizations.md).
