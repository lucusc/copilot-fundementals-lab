# Lab 4: Agents and surfaces

**Time:** about 20 minutes. **Surfaces:** GitHub.com with Copilot cloud agent, then VS Code, and the Copilot CLI or GitHub Copilot app where available.

## Starting state

- You work in **your own copy** of the repository on GitHub (a fork, or a repository created from the template), with the Lab 3 customization files committed and pushed to its default branch.
- The `GET /orders/summary` endpoint does **not** exist yet. Request it in the running starter and you get `404 Not Found`.

## Goal

Delegate a well-scoped issue to Copilot cloud agent, add a requirement while it works, and review the pull request it produces like any other contribution.

## 1. Preflight (3 minutes)

Check these in your copy before starting. If any fails, use the [instructor fallback](#instructor-fallback) instead of changing organization settings.

1. **Actions are enabled:** open the **Actions** tab. Forks often start with workflows disabled; if you see an enable button and you are allowed to use Actions, enable them.
2. **Copilot cloud agent is available:** open any issue and check that **Copilot** can be selected under **Assignees**.
3. **Issues are enabled:** forks can have issues turned off. Check **Settings > General > Features > Issues** if the **Issues** tab is missing.

## 2. Create and delegate the issue (3 minutes)

1. Go to **Issues > New issue** and choose **Lab 4: Order summary endpoint**. The template is in `.github/ISSUE_TEMPLATE/lab4-cloud-agent.md`.
2. Read the acceptance criteria: totals overall and per tier, all three tiers listed even with zero orders, sums of stored values, tests, a REST Client request, and a README update. Leave them unchanged and create the issue.
3. Under **Assignees**, choose **Copilot**. If you are offered an agent or model, keep the default.
4. Follow the link to the agent session. You can watch the agent's progress and the files it reads.

## 3. Steer while it works (3 minutes)

The facilitator gives you a new requirement after the agent has started. Send it as a separate message, not by editing the issue:

> Also accept an optional `status` query parameter on `GET /orders/summary`. When it is omitted, summarize all orders. When it names an order status (Pending, Processing, Completed, or Cancelled, in any letter case), summarize only orders with that status. When it is empty or is not one of those names, return 400 with a validation problem. Add tests for each case and a REST Client example that uses the parameter.

- **While the session is running:** type the message in the prompt box below the session log.
- **If the session has already finished:** add a comment on its pull request that starts with `@copilot` followed by the message.

## 4. Review the pull request (8 minutes)

1. Open the pull request. By default, workflows do not run automatically on Copilot's pushes. Review the changes first, especially any change under `.github/workflows/`, then select **Approve and run workflows** if you are comfortable.
2. Check the **CI** results. Both jobs, **Windows (PowerShell)** and **Linux (Bash)**, build, test, and start the API.
3. Review the diff against the issue and the steering message:
   - [ ] `GET /orders/summary` is registered without breaking `GET /orders/{id}`.
   - [ ] Amounts are sums of stored order values, not recalculated discounts.
   - [ ] All three tiers appear, with zeros where there are no orders.
   - [ ] `status` filtering follows the steering message, including the `400` cases.
   - [ ] Tests cover the empty case, a tier with no orders, filtering, and invalid status values.
   - [ ] `OrderFlow.Api.http` has a numbered summary request, and the README endpoint table lists the route.
   - [ ] Nothing outside the scope changed, such as discount rules, validation, or `LegacyPricingEngine`.
4. Ask for changes with an `@copilot` comment if something is missing. Do not merge unless your facilitator asks you to.

To try the branch locally, check it out in VS Code (**Source Control > ... > Checkout to...**), start **OrderFlow API**, and send the new summary request in the `.http` file. With the six sample orders and no other changes, the summary reports 6 orders; `?status=Completed` reports 2.

## 5. Compare surfaces (3 minutes)

Your Lab 3 files are ordinary repository files, so the same guidance can follow you to other Copilot surfaces. Check what your installed versions actually do rather than assuming they match:

1. **Cloud agent:** open the session log or pull request. Did it follow `copilot-instructions.md`, for example by running the documented test command or updating the `.http` file?
2. **Copilot CLI** (if installed): from the repository root, start `copilot` and ask "Which repository instructions, skills, and custom agents are available here?". Try the legacy analyzer with the CLI's agent selection command if it lists one.
3. **GitHub Copilot app** (if available on your operating system): open the repository, start a session, and ask the same question.

Note any differences in which files are picked up, how the agent is selected, and how its tools are restricted. The GitHub Copilot app is not available on every operating system; Linux participants can follow the facilitator's demonstration.

## Instructor fallback

Use this when forks, Actions, cloud agent, or policy prevent the participant path. Do not work around organization controls.

- The facilitator runs steps 2 to 4 live in a prepared demonstration repository while you follow the review checklist.
- If no live session is possible, the facilitator walks through [the Lab 4 reference](../solutions/lab-4-reference/README.md): the expected diff for the issue, then for the steering message. A static walkthrough is not evidence that a live agent ran.
- You can still apply the reference change in your local copy to review and test it. These commands are the same in PowerShell and Bash:

  ```text
  git stash push --include-untracked -m "before lab 4 reference"
  git apply --check solutions/lab-4-reference/lab-4-summary.patch
  git apply solutions/lab-4-reference/lab-4-summary.patch
  git apply solutions/lab-4-reference/lab-4-status-filter.patch
  ```

  The patches expect the original README, `.http` file, `Program.cs`, `OrderService.cs`, and tests; `git apply --check` reports a conflict without changing anything if your copy differs.

## Command-line fallback

With the API running from the command line (see [Lab 1](lab-1-essentials-plan.md#command-line-fallback)), after the feature exists:

Windows - PowerShell 7:

```powershell
Invoke-RestMethod http://localhost:5050/orders/summary | ConvertTo-Json -Depth 4
Invoke-RestMethod 'http://localhost:5050/orders/summary?status=Completed' | ConvertTo-Json -Depth 4
(Invoke-WebRequest 'http://localhost:5050/orders/summary?status=Shipped' -SkipHttpErrorCheck).StatusCode
```

Linux - Bash:

```bash
curl --silent --show-error --fail http://localhost:5050/orders/summary
curl --silent --show-error --fail 'http://localhost:5050/orders/summary?status=Completed'
curl --silent --output /dev/null --write-out '%{http_code}\n' 'http://localhost:5050/orders/summary?status=Shipped'
```

The last command in each block prints `400`.

Back to the [README](../README.md).
