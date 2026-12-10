# Lab 1: Essentials and planning

**Time:** about 15 minutes. **Surface:** VS Code with GitHub Copilot.

## Starting state

- You have your own copy of the repository open in VS Code, and the **Test OrderFlow** task passes. See the [README](../README.md) if you have not done this yet.
- The API is not running. If the debug toolbar is visible, select **Stop** (red square) first.

## Goal

Use Copilot to explore the code without changing it, then plan and make one small fix: **an order line must have a quantity of at least 1.**

Today, `OrderService.CreateOrder(...)` accepts a quantity of `0` or a negative number and stores an order with a zero or negative total. It already rejects missing fields, empty orders, unknown tiers, and negative prices, so this lab adds only the quantity rule.

**Files you will change:**

- `src/OrderFlow.Core/Services/OrderService.cs`
- `tests/OrderFlow.Tests/OrderServiceTests.cs` (it has no validation tests yet)
- `tests/OrderFlow.Tests/OrdersApiTests.cs` (one API-level check)

## 1. Check your setup (2 minutes)

Open the Chat view and look at the controls in the chat input. Names can vary slightly between VS Code versions and organization settings. If the status bar shows **Restricted Mode**, review the repository and your policy before deciding to trust it (see the [README](../README.md#start-and-explore-in-vs-code)); Copilot Chat is disabled while it remains restricted.

1. **Session Target**: choose **Copilot**.
2. **Agent picker**: confirm you can see **Ask**, **Agent**, and **Plan**.
3. **Model picker**: note which model is selected and, if shown, its thinking effort. Keep the workshop default unless your facilitator says otherwise.
4. **Permissions picker**: keep **Manual permissions**, the default. Do not choose **Allow all** for these labs. With Manual permissions, Copilot asks before actions that are not already approved, so you see each edit or command.

If any of these controls are missing, tell your facilitator. Do not change organization policy settings.

## 2. Explore without editing (3 minutes)

1. Start a new chat (**+**) and choose **Ask** in the agent picker. Ask only reads; it cannot change files.
2. Send:

   > Explain how an order is created in this repository: the API route, the service method, the validation it performs, and the tests that cover it. Use `src` and `tests` only. Do not edit files or consult `solutions`.

3. **Check the answer** against the code. It should mention `POST /orders` in `src/OrderFlow.Api/Program.cs`, `OrderService.CreateOrder`, the private `Validate` method, and that the existing `OrderServiceTests` cover only valid orders. Note whether it notices that quantity is not checked.

## 3. See the gap with REST Client (3 minutes)

1. Open **Run and Debug**, select **OrderFlow API**, and select **Start Debugging** (F5). Wait for `Now listening on: http://localhost:5050` in the Debug Console.
2. Open `src/OrderFlow.Api/OrderFlow.Api.http`.
3. In request **4. Create an order**, change `"quantity": 2` to `"quantity": 0`, then select **Send Request** above request 4.
   - **Expected now:** `201 Created` with `"subtotal": 0.00` and `"total": 0.00`. That is the bug.
4. Change it to `"quantity": -2` and send again.
   - **Expected now:** `201 Created` with `"total": -23.75`.
5. Change the quantity back to `2`.
6. Select **Stop** in the debug toolbar. Always stop the API before Copilot builds or runs tests: on Windows a running API locks its files and the build fails.

## 4. Plan the fix (4 minutes)

1. Start a new chat and choose **Plan** in the agent picker, or type `/plan` at the start of your message.
2. Send:

   > /plan Reject order lines whose quantity is less than 1 in `OrderService.CreateOrder`. Report the error through the existing `OrderValidationException` with the field path `lines[N].quantity`, so the API returns its existing 400 validation problem. Do not change other validation rules, `DiscountCalculator`, or the API's error handling. Add focused xUnit tests in `OrderServiceTests` for 0, a negative number, an invalid quantity on a second line, and the boundary value 1, plus one test in `OrdersApiTests` for the 400 response. Do not consult `solutions`. Verify with `dotnet build ./OrderFlow.sln` and `dotnet test ./OrderFlow.sln --no-build`.

3. When the **Review Plan** card appears, select **Open Full Plan** if offered and check:
   - **Scope:** only the quantity rule. No new packages, no API redesign, no changes to discount logic.
   - **Files:** the three files listed above.
   - **Tests:** the cases you asked for, in the existing Arrange-Act-Assert style.
4. If the plan is broader, add feedback such as "Limit the change to the quantity rule and the listed tests" and select **Submit Feedback**.
5. When the plan is right, select **Implement Plan**. Read each approval prompt before you allow it.

## 5. Verify (3 minutes)

1. Confirm the API is stopped. Choose **Terminal > Run Task... > Test OrderFlow**.
   - **Expected:** the build succeeds and every test passes, including the new quantity tests. The test count is higher than before.
2. Open **Source Control** and review the diff. It should be limited to `OrderService.cs` and the two test files. A typical guard is:

   ```csharp
   if (line.Quantity <= 0)
   {
       AddError($"{path}.quantity", "Quantity must be at least 1.");
   }
   ```

3. Start **OrderFlow API** again, set request 4's quantity to `0`, and send it.
   - **Expected:** `400 Bad Request`. The `errors` section contains `lines[0].quantity`.
4. Set the quantity back to `2` and send request 4 again.
   - **Expected:** `201 Created`. Then stop debugging.

**Evidence to keep:** the plan, the focused diff, the passing test run, and the `400` response.

## If something goes wrong

- **The plan or diff touches unrelated code:** ask Copilot to undo the unrelated parts, or review and discard those files individually in Source Control. Do not reset the whole repository.
- **Build fails with a file-in-use or "cannot copy" error on Windows:** stop the debugger, then run **Test OrderFlow** again.
- **You run out of time:** save your attempt without losing it, then apply the reference change. These commands are the same in PowerShell and Bash:

  ```text
  git stash push --include-untracked -m "lab 1 attempt"
  git apply --check solutions/lab-1-reference/lab-1-quantity-validation.patch
  git apply solutions/lab-1-reference/lab-1-quantity-validation.patch
  ```

  `git stash list` shows your saved attempt, and `git stash apply` brings it back later. See [the Lab 1 reference](../solutions/lab-1-reference/README.md).

## Command-line fallback

Use these only if the REST Client or debugger is unavailable. Run commands from the repository root.

**Build and test (PowerShell or Bash):**

```text
dotnet build ./OrderFlow.sln
dotnet test ./OrderFlow.sln --no-build --filter "FullyQualifiedName~OrderServiceTests"
dotnet test ./OrderFlow.sln --no-build
```

**Start the API** in its own terminal, and stop it with `Ctrl+C` before you build again:

```text
dotnet run --project ./src/OrderFlow.Api/OrderFlow.Api.csproj --no-launch-profile --urls http://localhost:5050
```

**Send a zero-quantity order** from a second terminal.

Windows - PowerShell 7:

```powershell
$body = '{"customerEmail":"learner@example.test","customerTier":"Silver","lines":[{"productName":"Notebook","quantity":0,"unitPrice":12.50}]}'
$response = Invoke-WebRequest -Method Post -Uri http://localhost:5050/orders `
    -ContentType 'application/json' -Body $body -SkipHttpErrorCheck
$response.StatusCode
[Text.Encoding]::UTF8.GetString($response.RawContentStream.ToArray())
```

Linux - Bash:

```bash
curl --silent --show-error --write-out '\nHTTP %{http_code}\n' \
  --request POST http://localhost:5050/orders \
  --header 'Content-Type: application/json' \
  --data '{"customerEmail":"learner@example.test","customerTier":"Silver","lines":[{"productName":"Notebook","quantity":0,"unitPrice":12.50}]}'
```

Before the fix both print `201`. After the fix both print `400` with a `lines[0].quantity` error.

Next: [Lab 2: Prompting and test-first development](lab-2-prompting-tdd.md).
