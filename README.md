# GitHub Copilot fundamentals lab

Learn GitHub Copilot fundamentals by working on **OrderFlow**, a small .NET 10 order and discount application. You use VS Code for the hands-on labs, and the facilitator demonstrates the GitHub Copilot app and CLI so you can compare surfaces.

The starter targets **Windows and Linux**. The main path uses VS Code's **REST Client** extension: open a prepared `.http` file and select **Send Request**, without typing API commands. PowerShell (Windows) and Bash (Linux) commands are documented as a fallback. Build, tests, and real HTTP checks have passed locally on both platforms; hosted CI and the complete VS Code walkthrough still have [readiness gates](labs/facilitator.md#readiness-gates).

The starter builds and its tests pass, while leaving four bounded tasks for you. It uses synthetic data and an in-memory store: no Docker, database, Azure subscription, or application secrets.

**This is training software, not a production order system.** It deliberately accepts invalid quantities for Lab 1 and contains an isolated legacy-style class for Lab 3. Run it locally only, and never enter real customer data.

## What you will practice

| Lab | Focus | Evidence to collect |
| --- | --- | --- |
| [1. Essentials and planning](labs/lab-1-essentials-plan.md) | Explore read-only, check model and permissions, review a plan, make a small validation fix | A focused diff, passing validation tests, and a `400` response |
| [2. Prompting and test-first development](labs/lab-2-prompting-tdd.md) | Pin file context, specify a discount rule, write failing tests, implement the minimum change | A red-then-green test sequence |
| [3. Customizations](labs/lab-3-customizations.md) | Write repository instructions, test instructions, a review skill, and a read-only agent | Four files and observed changes in Copilot's behavior |
| [4. Agents and surfaces](labs/lab-4-agents-surfaces.md) | Delegate a scoped issue, add a requirement mid-session, review the pull request | A pull request that meets the issue and the added requirement |

Facilitators: see the [facilitator guide](labs/facilitator.md).

## Prerequisites

- Git and a GitHub account.
- The **.NET 10 SDK** (not only the runtime). `global.json` accepts any stable .NET 10 SDK from 10.0.100 upward.
- Windows, or a Linux distribution supported by .NET 10. The command-line fallback uses PowerShell 7 on Windows and Bash on Linux.
- VS Code with GitHub Copilot, signed in with an account that has Copilot access.
- These VS Code extensions, which the repository recommends when you open it:
  - [C#](https://marketplace.visualstudio.com/items?itemName=ms-dotnettools.csharp) (`ms-dotnettools.csharp`) for building and debugging.
  - [REST Client](https://marketplace.visualstudio.com/items?itemName=humao.rest-client) (`humao.rest-client`) for sending API requests.

  If your organization does not allow an extension, use the command-line fallback instead of working around the policy.
- For the Linux command-line fallback only: `curl`. Nothing else is required: no `jq`, Python, Docker, or WSL.
- For the AI exercises: network access and permission to use the Copilot features shown in the workshop.
- For Lab 4: permission to fork or create a repository, create issues, run GitHub Actions, and use Copilot cloud agent there.
- Optional: the GitHub Copilot app and Copilot CLI for the cross-surface comparison. Not every operating system has the app; the facilitator demonstrates it if yours does not.

The application needs no external services at run time. Cloning and the first NuGet restore need network access unless the packages are already cached. Copilot itself always needs network access.

## Get your own working copy

Fork [lucusc/copilot-fundementals-lab](https://github.com/lucusc/copilot-fundementals-lab) to an account or organization where you can complete Lab 4. If your facilitator has enabled the repository as a template, you can create a repository from the template instead.

**Recommended: clone from VS Code**

1. On GitHub, open your copy and copy its HTTPS URL from the **Code** button.
2. In VS Code, open the Command Palette (`Ctrl+Shift+P`) and run **Git: Clone**.
3. Paste the URL, choose a folder, and open the cloned repository when prompted.

<details>
<summary>Optional: clone with PowerShell or Bash</summary>

Replace `YOUR-ACCOUNT` with the owner of your copy.

Windows - PowerShell:

```powershell
git clone https://github.com/YOUR-ACCOUNT/copilot-fundementals-lab.git
Set-Location ./copilot-fundementals-lab
code .
```

Linux - Bash:

```bash
git clone https://github.com/YOUR-ACCOUNT/copilot-fundementals-lab.git
cd ./copilot-fundementals-lab
code .
```

If `code` is not on your PATH, open the folder from VS Code with **File > Open Folder**.

</details>

If policy blocks forks or Copilot cloud agent, use the copy your facilitator provides and the [Lab 4 instructor fallback](labs/lab-4-agents-surfaces.md#instructor-fallback). Do not bypass organization controls.

## Start and explore in VS Code

These steps are the same on Windows and Linux, and need no terminal commands.

1. **Review Workspace Trust.** Inspect the repository and decide whether you trust its authors and contents before enabling execution. Cloning a repository does not make it safe. If you trust this copy and your policy allows it, accept VS Code's trust prompt, or select **Restricted Mode** in the status bar to manage trust. Otherwise keep Restricted Mode and ask your facilitator for a reviewed copy; do not bypass the restriction. Restricted Mode disables debugging, tasks, Copilot Chat, and extensions such as REST Client.
2. **Install the recommended extensions.** Open the Extensions view, type `@recommended`, and install **C#** and **REST Client** under **Workspace Recommendations**, subject to your organization's policy.
3. **Start the API.** Open **Run and Debug**, select **OrderFlow API**, and select **Start Debugging** (or press `F5`). VS Code first runs the **Build OrderFlow** task, then starts the API. Wait until the Debug Console shows `Now listening on: http://localhost:5050`. If the build fails, read and resolve the error in the Terminal panel; do not choose **Debug Anyway** and run stale output.
4. **Open the requests.** In the Explorer, open `src/OrderFlow.Api/OrderFlow.Api.http`. Each request has a numbered heading and a **Send Request** link above it.
5. **Send requests 1, 2, and 3.** Select **Send Request** above **1. Health check**, then **2. List all orders**, then **3. Get one sample order**. The response opens in a pane beside the file, showing the status line, headers, and formatted JSON.
6. **Create, then read back.** Send **4. Create an order**, then **5. Get the order you just created**. Request 5 uses the `id` from request 4's response automatically, so there is nothing to copy.
7. **Stop, then test.** Select **Stop** (red square) in the debug toolbar. Then choose **Terminal > Run Task... > Test OrderFlow**. The task builds the solution, runs the tests, and reports the result in the Terminal panel.
8. **After changing code,** start **OrderFlow API** again before sending more requests. Restarting restores the six sample orders and forgets the orders you created, so send request 4 again before request 5.

Always stop the API before building or running tests. On Windows, a running API locks its files and the build fails with a "file in use" or "could not copy" error. The labs do not use hot reload.

### Reading the request file

The file starts with two variables and then the numbered requests. Request 4 is named so request 5 can read its response:

```http
@baseUrl = http://localhost:5050
@seedOrderId = 10000000-0000-0000-0000-000000000003

### 4. Create an order - send this before request 5
# @name createOrder
POST {{baseUrl}}/orders
Content-Type: application/json

{
  "customerEmail": "learner@example.test",
  "customerTier": "Silver",
  "lines": [
    { "productName": "Notebook", "quantity": 2, "unitPrice": 12.50 }
  ]
}

### 5. Get the order you just created
GET {{baseUrl}}/orders/{{createOrder.response.body.$.id}}
```

Each request in the file has an **Expected** comment. The status codes mean:

| Status | Meaning in this lab |
| --- | --- |
| `200 OK` | The request worked and the body has the data. |
| `201 Created` | A new order was stored. The `Location` header gives its address, for example `/orders/<id>`. |
| `400 Bad Request` | The input was rejected. The body is a problem description; its `errors` section names each field, such as `lines`. Request 7 shows one on purpose. |
| `404 Not Found` | No order has that id. Request 6 asks for a missing order on purpose, so `404` is the correct answer there. |

Send request 4 before request 5. REST Client does not send request 4 for you. If request 5's URL still shows `createOrder`, or you get `404` after restarting the API, send request 4 again. Request 3 uses a fixed sample id, so it works on its own at any time.

The order in request 4 has a subtotal of 25.00, a 5% Silver discount of 1.25, and a total of 23.75. You can edit the quantity, unit price, or tier directly in the JSON and send it again; the labs tell you which values to try.

## Optional command-line fallback

Use this path if the C# or REST Client extension is unavailable, or if you prefer a terminal. Run only one API instance at a time: stop the debugger before starting the API from a terminal, and the other way round.

<details>
<summary>Show PowerShell and Bash commands</summary>

### Build and test

From the repository root:

Windows - PowerShell:

```powershell
dotnet --version
dotnet restore ./OrderFlow.sln
dotnet build ./OrderFlow.sln --no-restore
dotnet test ./OrderFlow.sln --no-build
```

Linux - Bash:

```bash
dotnet --version
dotnet restore ./OrderFlow.sln
dotnet build ./OrderFlow.sln --no-restore
dotnet test ./OrderFlow.sln --no-build
```

The commands are identical; forward slashes work in both shells. The starter result is a successful build with no warnings and a passing test run of 44 tests, with none skipped. A run that reports zero tests is a setup problem.

### Run the API

Windows - PowerShell:

```powershell
dotnet run --project ./src/OrderFlow.Api/OrderFlow.Api.csproj --no-build --no-launch-profile --urls http://localhost:5050
```

Linux - Bash:

```bash
dotnet run --project ./src/OrderFlow.Api/OrderFlow.Api.csproj --no-build --no-launch-profile --urls http://localhost:5050
```

Leave that terminal running and use a second terminal for requests. Stop the API with `Ctrl+C`.

### Send requests

Health and list:

Windows - PowerShell:

```powershell
Invoke-RestMethod http://localhost:5050/health
Invoke-RestMethod http://localhost:5050/orders | Format-Table id, customerTier, status, total
```

Linux - Bash:

```bash
curl --fail --silent --show-error http://localhost:5050/health
curl --fail --silent --show-error http://localhost:5050/orders
```

The health response is `{"status":"ok"}`.

Create an order and read it back:

Windows - PowerShell:

```powershell
$body = @{
    customerEmail = 'learner@example.test'
    customerTier  = 'Silver'
    lines         = @(
        @{ productName = 'Notebook'; quantity = 2; unitPrice = 12.50 }
    )
} | ConvertTo-Json -Depth 4

$order = Invoke-RestMethod -Method Post -Uri http://localhost:5050/orders `
    -ContentType 'application/json' -Body $body

Invoke-RestMethod "http://localhost:5050/orders/$($order.id)"
```

Linux - Bash:

```bash
curl --fail --silent --show-error --include \
  --request POST http://localhost:5050/orders \
  --header 'Content-Type: application/json' \
  --data '{"customerEmail":"learner@example.test","customerTier":"Silver","lines":[{"productName":"Notebook","quantity":2,"unitPrice":12.50}]}'
```

The Bash command prints the headers, including `Location`, and the JSON body. Copy the `id` into the next command:

```bash
ORDER_ID='REPLACE-WITH-ID-FROM-RESPONSE'
curl --fail --silent --show-error "http://localhost:5050/orders/$ORDER_ID"
```

PowerShell continues a line with a backtick and Bash with a backslash; do not mix them. Linux paths are case-sensitive, so type project and file names exactly.

Restarting the API discards created orders and restores the six sample orders. There is no database and no reset endpoint.

### Check every endpoint at once

The smoke-test scripts start the built API on port 5055, check every endpoint over HTTP, and stop it again. CI runs the same scripts.

Windows - PowerShell:

```powershell
pwsh -NoProfile -File ./scripts/smoke-test.ps1
```

Linux - Bash:

```bash
bash ./scripts/smoke-test.sh
```

</details>

## Endpoint contract

| Endpoint | Starter behavior |
| --- | --- |
| `GET /health` | `200` with `{"status":"ok"}` |
| `GET /orders` | `200` with all orders: the six sample orders first, then created orders in creation order |
| `GET /orders/{id}` | `200` with the order; `404` if no order has that id or the id is not a GUID |
| `POST /orders` | `201` with the created order and a `Location` header; `400` with a problem description for invalid or unreadable input |
| `GET /orders/summary` | **Not in the starter.** You add it in Lab 4 |

A create request has `customerEmail`, `customerTier`, and `lines`; each line has `productName`, `quantity`, and `unitPrice`. The server assigns the `id`, sets `status` to `Pending`, and calculates `subtotal`, `discountAmount`, and `total`; values for those fields in a request are ignored.

Tiers are `Standard`, `Silver`, and `Gold`. Statuses are `Pending`, `Processing`, `Completed`, and `Cancelled`. Both are JSON strings; numbers are rejected. There is no endpoint to change status.

## Business rules and intentional gaps

Money uses `decimal`. The discount amount is `subtotal * rate`, rounded once to two decimal places with midpoints rounded away from zero, and the total is the subtotal minus the discount.

| Customer tier | Starter discount |
| --- | --- |
| Standard | 0% |
| Silver | 5% |
| Gold | 10% |

The starter already rejects a missing email, a missing or unknown tier, a missing or empty `lines` list, a missing product name, a negative unit price, and a unit price with more than two decimal places. These gaps are left for the labs:

- **Lab 1:** a line quantity of zero or less is accepted. You add the rule and its tests.
- **Lab 2:** there is no bulk discount. You add 10 percentage points when the order has 10 or more items in total, capped at 15%.
- **Lab 3:** `src/OrderFlow.Core/Services/LegacyPricingEngine.cs` is deliberately dense and has harmless maintainability issues. It is not used by the API. Leave it as it is until the lab.
- **Lab 4:** there is no order summary endpoint. A separate requirement to filter it by status arrives during the lab.

## Repository map

```text
README.md
OrderFlow.sln
global.json                    .NET SDK selection
.gitattributes                 consistent line endings on Windows and Linux
.vscode/
  extensions.json              recommended extensions
  tasks.json                   Build OrderFlow and Test OrderFlow tasks
  launch.json                  OrderFlow API debug configuration
.github/
  workflows/
    ci.yml                     Windows and Linux build, test, and API smoke test
    copilot-setup-steps.yml    prepares Copilot cloud agent's environment
  ISSUE_TEMPLATE/
    lab4-cloud-agent.md        Lab 4 issue
scripts/
  smoke-test.ps1               real-HTTP endpoint check (PowerShell)
  smoke-test.sh                real-HTTP endpoint check (Bash)
src/
  OrderFlow.Core/
    Models/                    Order, OrderLine, tiers, statuses, request and summary records
    Repositories/
      InMemoryOrderRepository.cs
      SeedData.cs              six synthetic sample orders
    Services/
      OrderService.cs          Lab 1 target
      DiscountCalculator.cs    Lab 2 target
      LegacyPricingEngine.cs   Lab 3 target
  OrderFlow.Api/
    Program.cs                 routes and error responses
    OrderFlow.Api.http         REST Client requests
tests/
  OrderFlow.Tests/
    OrderServiceTests.cs
    DiscountCalculatorTests.cs
    InMemoryOrderRepositoryTests.cs
    LegacyPricingEngineTests.cs
    OrdersApiTests.cs          in-process HTTP tests
labs/
  lab-1-essentials-plan.md
  lab-2-prompting-tdd.md
  lab-3-customizations.md
  lab-4-agents-surfaces.md
  facilitator.md
solutions/                     reference material; not compiled
  README.md
  lab-1-reference/
  lab-2-reference/
  lab-3-reference/
  lab-4-reference/
```

`OrderFlow.Core` holds the business rules and storage, `OrderFlow.Api` maps HTTP requests to them, and `OrderFlow.Tests` holds xUnit tests, including in-process API tests.

## Start the labs

Do the labs in order, review each diff, and run the tests before moving on. Start a fresh Copilot chat when a lab says so, attach only the files it names, keep the workshop's permission level, and treat every suggestion as a proposal to check.

The starter deliberately has **no** Copilot customization files:

- `.github/copilot-instructions.md`
- `.github/instructions/`
- `.github/skills/`
- `.github/agents/`
- `AGENTS.md`

You create the first four in Lab 3.

Reference answers live in [`solutions/`](solutions/README.md), outside the locations Copilot loads automatically and outside every project, so they are never compiled. Copilot can still read them if asked, so avoid opening or attaching them during an exercise. Use them only when the facilitator suggests it or after you have tried the lab.

A good first prompt for Lab 1, in **Ask**:

> Explain the API entry point, domain services, and test structure using `src` and `tests`. Identify the build and test commands. Do not edit files or consult `solutions`.

## CI, delegation, and fallbacks

The [CI workflow](.github/workflows/ci.yml) is configured to run on every push and pull request in two jobs: **Windows (PowerShell)** and **Linux (Bash)**. Each restores, builds, and tests the solution with the SDK selected by `global.json`, then starts the real API and checks every endpoint over HTTP with that platform's smoke-test script.

The [Copilot setup steps](.github/workflows/copilot-setup-steps.yml) install the same SDK and restore packages before Copilot cloud agent starts work. They apply only after the file is on the default branch and only to agent sessions that run on GitHub Actions. They do not grant access or change policy. In a fork, the owner may need to enable Actions first.

Lab 4 uses the [issue template](.github/ISSUE_TEMPLATE/lab4-cloud-agent.md) and a separate steering message. Review the code, tests, and CI results before deciding whether to merge. Workflows on Copilot's pull requests need someone to select **Approve and run workflows** unless the repository owner changed that setting.

Without Copilot access or network access, you can still read the code, make the changes by hand, run the tests with cached packages, and compare your work with `solutions/`.

## Troubleshooting

| Symptom | What to do |
| --- | --- |
| Status bar shows **Restricted Mode**; no debugging, tasks, or Copilot Chat | Review the repository and your policy before deciding to trust it; otherwise use a facilitator-reviewed copy |
| No **Send Request** links | Check that the folder is trusted, that REST Client is installed and enabled, and that the editor's language mode (bottom right) is **HTTP**; otherwise use the command-line fallback |
| "Connection refused" or no response | Start **OrderFlow API** and wait for `Now listening on: http://localhost:5050`; the `@baseUrl` in the `.http` file must match |
| Request 5 shows `createOrder` in the URL, or returns `404` | Send request 4 first. After a restart, send request 4 again |
| **OrderFlow API** is missing or fails before starting | Open the repository root folder, not a subfolder; check that the C# extension and .NET 10 SDK are installed; read the build output in the Terminal panel |
| Build fails with "file in use" or "could not copy" on Windows | Stop debugging, then build or test again |
| `dotnet` is missing or picks the wrong SDK | Install the .NET 10 SDK; run `dotnet --list-sdks` and compare with `global.json` |
| NuGet restore fails | Check network, proxy, and package-feed access; restore once before an offline session |
| A command works on Windows but not Linux | Use the Bash version, check file-name case, and check quoting and line continuations |
| `curl` is missing on Linux | Use REST Client, or install `curl` with your distribution's package manager if you are allowed to |
| Port 5050 is in use | Change `ASPNETCORE_URLS` in `.vscode/launch.json` (or `--urls` on the command line) to another `localhost` port and update `@baseUrl` |
| The test run reports zero tests | Treat it as a setup failure; rebuild and check the test output for runner errors |
| Copilot controls are missing | Check that you are signed in with an entitled account, your VS Code and extension versions, and organization policy; ask the facilitator |
| Lab 3 files have no effect | Check paths, file-name case, and frontmatter; start a new chat; look at **References** |
| Created orders disappear | Expected: data lives in memory and resets when the API restarts |

Never use destructive reset commands to recover from a lab. Commit or stash your work first; each lab describes a non-destructive way to catch up.

## Facilitator readiness

The [facilitator guide](labs/facilitator.md) has the preflight checklist, the environments and measurements recorded for this starter, expected evidence for each lab, the Lab 4 steering message, and the readiness gates that are still open. Keep the starter branch unsolved: rehearse fixes in a separate copy.

**Measured performance.** These figures come from one reference laptop (Intel Core Ultra 7 268V), with NuGet packages already cached:

| | Windows 11, PowerShell 7.6 | Ubuntu 26.04 on WSL 2, Bash 5.3 |
| --- | --- | --- |
| Local clone to passing tests (no network transfer) | 5.81 s | 8.49 s |
| Each warm build, 3 runs | 1.28 to 1.39 s | 0.98 to 1.16 s |
| Each warm test run, 3 runs | 2.08 to 2.29 s | 1.89 to 2.11 s |

The workshop targets are under 60 seconds from clone to passing tests and under 5 seconds for each warm build or test run. The local-clone measurements exclude network transfer: the full HTTPS clone-to-tests gate remains unverified until this implementation is published and measured. Isolated cold restores took 6.43 seconds on Windows and 2.36 seconds on Linux; download times vary with the network. The [facilitator guide](labs/facilitator.md#reference-environments-and-measurements) records the exact conditions and every individual run.

Spec Kit is a possible follow-on session, not a prerequisite or part of this lab.
