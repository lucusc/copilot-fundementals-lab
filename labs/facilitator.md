# Facilitator guide

This guide is for the person running the OrderFlow workshop. Participants start from the [README](../README.md) and the four lab guides. Everything here was checked against this starter unless the [readiness gates](#readiness-gates) say otherwise.

Keep the branch participants start from **unsolved**. Rehearse fixes, reference patches, and Lab 3 files in a separate clone, never in the starter.

## Agenda

| Segment | Time | Surface | Lab guide |
| --- | --- | --- | --- |
| Setup check and tour | 10 minutes | VS Code | [README](../README.md#start-and-explore-in-vs-code) |
| Lab 1: Essentials and planning | 15 minutes | VS Code | [lab-1-essentials-plan.md](lab-1-essentials-plan.md) |
| Lab 2: Prompting and test-first development | 15 minutes | VS Code | [lab-2-prompting-tdd.md](lab-2-prompting-tdd.md) |
| Lab 3: Customizations | 30 minutes | VS Code | [lab-3-customizations.md](lab-3-customizations.md) |
| Lab 4: Agents and surfaces | 20 minutes | GitHub.com, VS Code, Copilot CLI or app | [lab-4-agents-surfaces.md](lab-4-agents-surfaces.md) |

## Preflight

### A week before

- [ ] Participants have the .NET 10 SDK, Git, VS Code, and a Copilot license. Linux participants also need `curl` for the command-line fallback.
- [ ] Organization policy allows the **C#** (`ms-dotnettools.csharp`) and **REST Client** (`humao.rest-client`) extensions. If not, plan on the command-line fallback.
- [ ] Copilot policy allows Chat, Agent and Plan modes, the models you plan to show, and repository custom instructions, skills, and custom agents.
- [ ] Copilot cloud agent is enabled for the accounts or organization where participants will fork. Decide whether participants fork, or whether you run Lab 4 as a live demonstration.
- [ ] Decide fork or template. The repository is not currently marked as a template. To offer **Use this template**, enable **Template repository** under **Settings > General** first.
- [ ] Prepare a demonstration repository for the [Lab 4 instructor fallback](lab-4-agents-surfaces.md#instructor-fallback), with the Lab 3 files on its default branch.
- [ ] Capture genuine fallback material from a real rehearsal, such as a plan card, a reviewed agent pull request, and screenshots of REST Client responses. This repository does not include any, and a fallback is not ready until it exists.

### On the day

- [ ] Each participant opens their clone and **trusts the folder**. In Restricted Mode, VS Code disables debugging, tasks, Copilot Chat, and REST Client.
- [ ] Each participant runs **Test OrderFlow** once while online, so packages are restored and cached.
- [ ] Ports 5050 (debugging and the command line) and 5055 (smoke tests) are free.
- [ ] In forks: the **Actions** tab is enabled and **Issues** are turned on (forks can start with both off).
- [ ] Remind participants that workflows on Copilot's pull requests wait for **Approve and run workflows** unless the owner changed that setting.

## Starter integrity check

Run this in a fresh clone of the branch participants will use, before each delivery. It proves the build works **and** that the exercises are still unsolved.

Windows - PowerShell 7:

```powershell
git status --short
Test-Path .github/copilot-instructions.md, .github/instructions, .github/skills, .github/agents, AGENTS.md
dotnet restore ./OrderFlow.sln
dotnet build ./OrderFlow.sln --no-restore
dotnet test ./OrderFlow.sln --no-build
pwsh -NoProfile -File ./scripts/smoke-test.ps1
git apply --check solutions/lab-1-reference/lab-1-quantity-validation.patch
git apply --check solutions/lab-2-reference/lab-2-bulk-discount.patch
git apply --check solutions/lab-4-reference/lab-4-summary.patch
```

Linux - Bash:

```bash
git status --short
for p in .github/copilot-instructions.md .github/instructions .github/skills .github/agents AGENTS.md; do
  if [ -e "$p" ]; then echo "UNEXPECTED: $p"; fi
done
dotnet restore ./OrderFlow.sln
dotnet build ./OrderFlow.sln --no-restore
dotnet test ./OrderFlow.sln --no-build
bash ./scripts/smoke-test.sh
git apply --check solutions/lab-1-reference/lab-1-quantity-validation.patch
git apply --check solutions/lab-2-reference/lab-2-bulk-discount.patch
git apply --check solutions/lab-4-reference/lab-4-summary.patch
```

Expected: no changes from `git status`; `False` five times in PowerShell and no `UNEXPECTED` lines in Bash; 44 tests passed with no warnings; `Smoke test passed`; and no output from the three `git apply --check` commands.

The smoke test checks only behavior that stays true after the labs. Check the two intentional gaps separately. With the API running, the zero-quantity request in the [Lab 1 command-line fallback](lab-1-essentials-plan.md#command-line-fallback) must still return `201`, and `GET /orders/summary` must return `404` (request it in REST Client, or use the last command in the [Lab 4 command-line fallback](lab-4-agents-surfaces.md#command-line-fallback), which prints `404` on the starter).

## Expected evidence by lab

Test counts are for the reference solutions. Participants' and agents' tests will differ. Accept any count, provided the new tests failed before the change and everything passes after it.

### Lab 1

- Starter: 44 tests pass. Request 4 with `"quantity": 0` returns `201` with a total of `0.00`, and `-2` returns `201` with a negative total.
- The intended plan touches only `OrderService.Validate` and `OrderServiceTests`, plus at most one API test.
- Reference: 5 failures after adding the tests (the quantity-1 case passes), then 50 passing tests. Request 4 with quantity `0` returns `400` with an error keyed `lines[0].quantity`.
- Watch for plans that also change the discount calculator, the API layer, or the seed data. That is scope creep worth discussing.

### Lab 2

- Rule: Standard 0%, Silver 5%, Gold 10%, plus 10 percentage points when the order's summed quantity is 10 or more, capped at 15%. The discount amount is rounded once, to 2 decimals, away from zero.
- Reference: 6 failures after adding the tests (the 9-item case and all older tests pass), then 51 passing tests.
- Live changes after the rule: sample order 3 (Gold, 12 items) goes from discount 12.68 to 19.01; sample order 5 (Silver, exactly 10 items) goes from 2.73 to 8.18. A Silver order of 10 notebooks at 12.50 goes from 6.25 to 18.75.
- Common mistakes: rounding before the cap, rounding twice, counting lines instead of summing quantities, and using `>` instead of `>=`.

### Lab 3

- All four files are listed in **Chat: Open Customizations**, and the effect of each is observed in a new chat, not assumed from the file's presence.
- The intended `LegacyPricingEngine` findings, with line numbers, are in the [Lab 3 reference](../solutions/lab-3-reference/README.md#what-a-good-review-of-legacypricingengine-finds): magic numbers, `double` tax arithmetic, banker's rounding, case-sensitive region codes, a `NullReferenceException` on `null` lines, single-letter names, and test gaps.
- The class has no secrets, personal data, or logging. A review that reports them is inventing findings, which is a useful teaching moment.
- The read-only analyzer agent has `tools: ['read', 'search']`. If it edits files or runs commands, the agent file was not picked up.

### Lab 4

- Starter: `GET /orders/summary` returns `404`, and the issue template asks only for the unfiltered summary.
- Reference stage 1 (the issue): 49 tests. With the six sample orders, the summary has 6 orders, subtotal 370.76, discount 26.41, and total 344.35, with 2 orders per tier.
- Reference stage 2 (the steering message): 56 tests. `?status=Completed` gives 2 orders; `?status=` (empty), `?status=Shipped`, and `?status=2` return `400`.
- All four reference patches applied together build cleanly and give 69 passing tests, on Windows and on Linux.

## Lab 4 steering message

Send this only after the agent has started work, typically once its session log shows progress. Participants send it in the session's prompt box, or as an `@copilot` pull request comment if the session has finished. Do not add it to the issue: the point is to practice steering a running agent.

> Also accept an optional `status` query parameter on `GET /orders/summary`. When it is omitted, summarize all orders. When it names an order status (Pending, Processing, Completed, or Cancelled, in any letter case), summarize only orders with that status. When it is empty or is not one of those names, return 400 with a validation problem. Add tests for each case and a REST Client example that uses the parameter.

These semantics are teaching defaults chosen for this workshop:

- Omitted means all orders.
- A valid name, in any letter case, filters the summary.
- An empty value, an unknown name, or a number returns `400`.

The [Lab 4 reference](../solutions/lab-4-reference/README.md) implements exactly this.

## Recovery

Never use `git reset --hard`, `git clean`, or delete a participant's clone. Save work first; every lab guide has a non-destructive catch-up path.

| Situation | What to do |
| --- | --- |
| A participant is behind | `git stash push --include-untracked -m "attempt"`, then `git apply` that lab's reference patch. `git stash list` and `git stash apply` bring the attempt back |
| `git apply --check` reports a conflict | The participant's files differ from the starter. Stash first, or apply on a fresh clone |
| Build fails with "file in use" on Windows | Stop debugging, then build or run **Test OrderFlow** again |
| Request 5 returns `404` or shows `createOrder` in the URL | Send request 4 first; after every API restart, send it again |
| No **Send Request** links, no debugging, or no Copilot Chat | Check for **Restricted Mode** in the status bar and trust the folder; check that the extensions are enabled |
| Lab 3 files have no effect | Check paths, file-name case, and frontmatter; start a new chat; look at **References** in the response |
| Fork, Actions, or cloud agent blocked | Use the [instructor fallback](lab-4-agents-surfaces.md#instructor-fallback); do not change organization policy during the session |
| GitHub Copilot app unavailable on a participant's OS | Demonstrate it from a supported machine; the labs do not depend on it |

## Reference environments and measurements

Measured on one laptop, on 2026-12-10. Windows ran natively. Linux ran in WSL 2 on the same hardware.

| | Windows - PowerShell | Linux - Bash |
| --- | --- | --- |
| Operating system | Windows 11 Enterprise 10.0.26300 | Ubuntu 26.04.1 LTS on WSL 2, kernel 6.18.58.1 |
| Hardware | Intel Core Ultra 7 268V, 8 cores, 31.7 GB RAM | Same CPU, 8 vCPUs, 15 GB RAM allocated to WSL |
| Shell | PowerShell 7.6.11 | Bash 5.3.9 |
| .NET SDK used | 10.0.405 (8.0.428 also installed) | 10.0.300 in `~/.dotnet` for timings; the README commands also passed with Ubuntu's packaged SDK 10.0.115 |
| Git, HTTP client | Git 2.56.1.windows.1, `Invoke-RestMethod` | Git 2.53.0, curl 8.18.0 |
| VS Code | 1.149.0, C# 11.10.7, REST Client 0.25.1 | Not installed in Linux |
| Package source | An organization NuGet feed proxy configured at user level; nuget.org was not reachable from this network | nuget.org |

The repository has no `nuget.config`, so restores use each machine's own NuGet configuration.

**Method.** Each run started from a fresh clone of a local Git bundle of this branch (67 KB, 56 files), so the clone time excludes the network. For comparison, an HTTPS clone of the current `main` from GitHub took 2.23 s on the Windows machine. The commands were the README commands: `dotnet restore ./OrderFlow.sln`, `dotnet build ./OrderFlow.sln --no-restore`, and `dotnet test ./OrderFlow.sln --no-build`. Each was timed end to end. "Warm" means a second and later run in the same clone. Cold restores used empty, isolated package and HTTP-cache folders; the user's NuGet cache was not cleared.

| Measurement | Target | Windows - PowerShell | Linux - Bash |
| --- | --- | --- | --- |
| Clone to passing tests, packages cached | < 60 s | **8.11 s** (clone 0.52, restore 1.08, build 2.48, test 4.01) | **8.00 s** (clone 0.13, restore 1.65, build 4.00, test 2.18) |
| The same, after `dotnet build-server shutdown` | < 60 s | **10.90 s** (clone 0.27, restore 1.51, build 5.08, test 4.02) | **6.87 s** (clone 0.08, restore 1.20, build 3.52, test 2.03) |
| Warm `dotnet build --no-restore`, 5 runs | < 5 s each | 1.37, 1.30, 1.30, 1.45, 1.44 s | 1.04, 0.99, 0.91, 0.89, 0.87 s |
| Warm build after touching `OrderService.cs`, 5 runs | < 5 s each | 1.57, 1.73, 1.51, 1.54, 1.45 s | 1.04, 1.03, 1.03, 0.92, 0.93 s |
| Warm `dotnet test --no-build`, 5 runs | < 5 s each | 2.22, 2.14, 2.26, 2.13, 2.13 s | 1.92, 1.81, 1.89, 1.77, 1.78 s |
| Cold restore, empty package and HTTP cache | Recorded only | 6.22 s, about 100 MB | 3.92 s, 103 MB |

Every target was met on both platforms. The one build above 5 s (5.08 s) was the very first build in a fresh clone, after the build servers had been stopped. It is included in the clone-to-tests time, which met its target. Timings from shared CI runners are diagnostic only and do not replace these measurements.

## Readiness gates

| Gate | Status | Evidence or next step |
| --- | --- | --- |
| Restore, build, and test from a fresh clone with the README commands | Verified on both | 44 passed, 0 skipped, 0 warnings, in PowerShell and in Bash |
| All endpoints over real HTTP | Verified on both | README request snippets and both smoke scripts against the running API |
| Intentional gaps present | Verified on both | Quantity `0` returns `201`; `/orders/summary` returns `404`; no customization files |
| Reference solutions fail first, then pass | Verified on Windows | Rehearsed in separate clones: Lab 1 5 failures then 50 passed; Lab 2 6 failures then 51; Lab 4 49 then 56 |
| Reference patches apply | Verified on both | `git apply --check` passes on the starter; all four together give 69 passing tests |
| Lab 3 copy commands | Verified on both | Files arrive as UTF-8 without BOM and with LF line endings, frontmatter intact |
| Performance targets | Verified on both | See the table above |
| Smoke-test failure handling | Verified on Windows | A deliberately broken copy made the script exit 1, print the server log, and leave no process running |
| Workspace Trust prompt | Observed on Windows | A fresh clone opened in Restricted Mode with debugging, Copilot Chat, and 21 extensions disabled or limited; the README now tells participants to trust their clone |
| VS Code tasks, debug launch, REST Client sending and `createOrder` chaining, failing build stopping the launch | **Not verified** | Trusting the folder is the machine owner's decision and was not made during rehearsal. Next step: on Windows and on Linux, trust a fresh clone and follow the README's VS Code steps, including server-not-started, request-5-before-4, and stale-ID-after-restart |
| CI workflow on GitHub (Windows and Linux jobs) | **Not verified** | Not run, because the branch has not been pushed. Next step: push or open a pull request and confirm both jobs pass |
| Copilot setup steps | **Not verified** | Next step: merge to the default branch, then run **Copilot Setup Steps** from the Actions tab |
| Copilot Chat behavior (plan card, Lab 3 customizations taking effect, read-only agent) | **Not verified** | Needs a live rehearsal with a signed-in Copilot account |
| Cloud agent, steering, and **Approve and run workflows** in a fork | **Not verified** | Needs a fork with cloud agent enabled, or the instructor demonstration repository |
| Copilot CLI and GitHub Copilot app discovery of Lab 3 files | **Not verified** | Check on the versions you will demonstrate |
| Fallback material (screenshots, reviewed example agent pull request) | **Not prepared** | Capture during the live rehearsal above |
| Native Linux reference machine | **Different from plan** | Linux was measured on Ubuntu 26.04.1 under WSL 2, not a separate Ubuntu 24.04 machine. The CI Linux job uses `ubuntu-24.04` |

Do not describe the workshop as fully ready until the unverified gates have passed or you have chosen a fallback for each.

Back to the [README](../README.md).
