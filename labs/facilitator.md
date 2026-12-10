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

- [ ] Each participant reviews the repository and their policy before deciding whether to **trust the folder**. Cloning does not establish trust. In Restricted Mode, VS Code disables debugging, tasks, Copilot Chat, and REST Client; use a facilitator-reviewed copy if trust cannot be granted.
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
| No **Send Request** links, no debugging, or no Copilot Chat | Check for **Restricted Mode** and extension availability; the participant must review the contents and policy before making the trust decision |
| Lab 3 files have no effect | Check paths, file-name case, and frontmatter; start a new chat; look at **References** in the response |
| Fork, Actions, or cloud agent blocked | Use the [instructor fallback](lab-4-agents-surfaces.md#instructor-fallback); do not change organization policy during the session |
| GitHub Copilot app unavailable on a participant's OS | Demonstrate it from a supported machine; the labs do not depend on it |

## Workflow verification

Both workflow files were inspected directly and passed **actionlint 1.7.12** on 2026-12-10. ShellCheck was not installed; Bash syntax (`bash -n`) and actual script execution were checked separately. This is syntax and configuration evidence, not a hosted Actions run.

| File | Verified configuration |
| --- | --- |
| [CI](../.github/workflows/ci.yml) | `push`, `pull_request`, and manual triggers; `contents: read`; two matrix entries, `windows-latest` / `pwsh` and `ubuntu-24.04` / `bash`; `fail-fast: false`; 15-minute timeout. Both entries restore, build with `--no-restore`, test with `--no-build`, then invoke their native real-process smoke script. All commands use the default Debug configuration. |
| [Copilot setup](../.github/workflows/copilot-setup-steps.yml) | A single job named exactly `copilot-setup-steps`, on Linux (`ubuntu-latest`), with `contents: read` and a 15-minute timeout; checkout, SDK setup from the same `global.json`, and Bash `dotnet restore`. No secrets or extra runtime services. |

The referenced `actions/checkout@v7` and `actions/setup-dotnet@v6` tags were resolved successfully through GitHub's API. Setup uses only the supported job settings from [GitHub's environment setup documentation](https://docs.github.com/en/copilot/how-tos/copilot-on-github/customize-copilot/customize-cloud-agent/customize-the-agent-environment). The setup file must be on the default branch and applies only to agents running on GitHub Actions, not cloud sandboxes. A failing setup step stops later setup steps but does not prevent the agent from starting, so review the setup logs as well as CI.

The CI command sequence and both smoke scripts passed locally on Windows and Linux with **44 discovered tests, none skipped**. Deliberately changing the health response in disposable copies made each smoke script exit `1`, print the API log, and stop its owned server. A checkout path containing spaces also passed on both platforms after fixing PowerShell's DLL argument quoting.

**Hosted execution remains unverified.** No run exists for this local implementation branch, and it has not been pushed. Once publication is authorized, push the branch and inspect both named CI jobs. After the setup file reaches the default branch, run **Copilot Setup Steps** and inspect a real agent's setup log. Enabling Actions or cloud agent in a fork remains the owner's policy decision.

## Reference environments and measurements

Measured on one laptop, on 2026-12-10. Windows ran natively. Linux ran in WSL 2 on the same hardware.

| | Windows - PowerShell | Linux - Bash |
| --- | --- | --- |
| Operating system | Windows 11 Enterprise 10.0.26300 | Ubuntu 26.04.1 LTS on WSL 2, kernel 6.18.58.1 |
| Hardware | Intel Core Ultra 7 268V, 8 cores, 31.7 GB RAM | Same CPU, 8 vCPUs, 15 GB RAM allocated to WSL |
| Shell | PowerShell 7.6.11 | Bash 5.3.9 |
| .NET SDK used | 10.0.405 | 10.0.300 |
| Git, HTTP client | Git 2.56.1.windows.1, `Invoke-RestMethod` | Git 2.53.0, curl 8.18.0 |
| VS Code | 1.150.0; fresh rehearsal clone observed in Restricted Mode | No Linux extension/debugger session executed |

The repository has no `nuget.config`, so restores use each machine's own NuGet configuration.

**Method.** These are the latest recheck measurements, on 2026-12-10, in fresh disposable clones whose paths contained spaces. Windows cloned the local worktree's committed repository; Linux cloned a local repository imported from a Git bundle. The small pending repair diff was applied in each copy before the build and is included in elapsed clone-to-tests time. No network clone transfer is included. The stopwatch started immediately before clone and stopped after successful tests. The commands were `dotnet restore OrderFlow.sln`, `dotnet build OrderFlow.sln --no-restore`, and `dotnet test OrderFlow.sln --no-build`, in Debug. Individual timings surround the complete processes, not test-framework duration alone. "Warm" means a second and later run in the same clone. Cold restores used empty, isolated `NUGET_PACKAGES` and `NUGET_HTTP_CACHE_PATH` folders plus `--no-http-cache`; the user's NuGet cache was not cleared.

| Measurement | Target | Windows - PowerShell | Linux - Bash |
| --- | --- | --- | --- |
| Local clone to passing tests, packages cached | Diagnostic only; HTTPS gate open | **5.813 s** (clone 0.398, restore 1.083, build 1.994, test 2.224, plus patch/process overhead) | **8.490 s** (clone 0.014, restore 2.060, build 3.948, test 2.460, plus patch/process overhead) |
| Warm `dotnet build --no-restore`, 3 runs | < 5 s each | 1.282, 1.294, 1.394 s | 1.162, 0.982, 0.975 s |
| Warm `dotnet test --no-build`, 3 runs | < 5 s each | 2.294, 2.185, 2.081 s | 2.106, 1.904, 1.894 s |
| Cold restore, empty package and HTTP cache | Recorded only | 6.426 s | 2.362 s |

Every measured warm build and test met the 5-second target on both environments. Local clone-to-tests was under 60 seconds, but **the network-inclusive HTTPS clone-to-tests gate is still open**; measuring a different branch or adding an unrelated clone timing would not establish it. Once the implementation is published, measure its actual HTTPS clone through passing tests on both target machines. Shared CI runner timings are diagnostic only and do not replace developer-machine measurements.

## Readiness gates

| Gate | Status | Evidence or next step |
| --- | --- | --- |
| Restore, build, and test from a fresh clone with the README commands | Verified on both | 44 passed, 0 skipped, 0 warnings, in PowerShell and in Bash |
| All endpoints over real HTTP | Verified on both | README request snippets and both smoke scripts against the running API |
| Intentional gaps present | Verified on both | Quantity `0` returns `201`; `/orders/summary` returns `404`; no customization files |
| Lab 1 and Lab 2 references fail first, then pass | Verified on both | Separate clones and TRX counters: Lab 1 5 failures then 50 passed; Lab 2 6 failures then 51 passed |
| Lab 4 reference stages | Verified on both | Unfiltered summary: 49 passed; after status steering: 56 passed |
| Reference patches apply | Verified on both | `git apply --check` passes on the starter; all four together give 69 passing tests |
| Lab 3 copy commands | Verified on both | Files arrive as UTF-8 without BOM and with LF line endings, frontmatter intact |
| Warm performance | Verified on both | Every recorded warm command is below 5 seconds; see individual measurements above |
| HTTPS clone to passing tests, cached packages | **Not verified** | Local clone measured only. Publish the implementation when authorized, then measure the actual HTTPS clone and commands end to end against the 60-second target |
| Smoke-test failure handling and spaced paths | Verified on both | Broken health response caused exit 1, useful logs and cleanup; native scripts also passed from paths containing spaces |
| Task arguments and launch environment | Verified on both, outside the UI | Executed both process-task argument arrays; launched the DLL using the launch configuration's working directory and environment; checked prepared JSON, returned-ID lookup, and stale ID after restart. This does not exercise the debugger or REST Client extension |
| Workspace Trust | Observed on Windows | The fresh clone opened in Restricted Mode and reported Copilot disabled; the README explains that participants must review contents and policy before deciding trust |
| VS Code tasks, debug launch, REST Client sending and `createOrder` chaining, failing build stopping the launch | **Not verified** | Rechecked in VS Code 1.150.0: the fresh clone remains in Restricted Mode. The machine owner must review and decide trust, then rehearse on Windows and Linux: all seven requests, server-not-started, request-5-before-4, stale-ID-after-restart, Stop before Test, and visible build/test failures. Do not select Debug Anyway after a failed build |
| CI configuration | Verified statically and locally | Direct inspection, resolved action tags, actionlint, and native command sequences; see [workflow verification](#workflow-verification) |
| CI workflow on GitHub (Windows and Linux jobs) | **Not verified** | No hosted run exists for the unpushed branch. Publish only when authorized, then confirm both named jobs pass |
| Copilot setup steps | Structure and local Linux restore verified; **hosted run unverified** | Exact supported job and shared SDK selection inspected. After the file reaches the default branch, run **Copilot Setup Steps** from Actions and inspect an agent session's setup logs |
| Copilot Chat behavior (plan card, Lab 3 customizations taking effect, read-only agent) | **Not verified** | Needs a live rehearsal with a signed-in Copilot account |
| Cloud agent, steering, and **Approve and run workflows** in a fork | **Not verified** | Needs a fork with cloud agent enabled, or the instructor demonstration repository |
| Copilot CLI and GitHub Copilot app discovery of Lab 3 files | **Not verified** | Check on the versions you will demonstrate |
| Fallback material (screenshots, reviewed example agent pull request) | **Not prepared** | Capture during the live rehearsal above |
| Native Linux reference machine | **Different from plan** | Linux was measured on Ubuntu 26.04.1 under WSL 2, not a separate Ubuntu 24.04 machine. The CI Linux job uses `ubuntu-24.04` |

Do not describe the workshop as fully ready until the unverified gates have passed or you have chosen a fallback for each.

Back to the [README](../README.md).
