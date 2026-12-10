# Lab 3: Customizations

**Time:** about 30 minutes. **Surface:** VS Code with GitHub Copilot.

## Starting state

- The **Test OrderFlow** task passes. Labs 1 and 2 are not required.
- The repository has **no** Copilot customization files. In the Explorer, `.github` contains only `workflows` and `ISSUE_TEMPLATE`. There is no `.github/copilot-instructions.md`, `.github/instructions/`, `.github/skills/`, `.github/agents/`, or `AGENTS.md`.

## Goal

Create four files that change how Copilot works in this repository, and observe each one taking effect:

| File | What it does |
| --- | --- |
| `.github/copilot-instructions.md` | Repository-wide guidance, under 40 lines |
| `.github/instructions/tests.instructions.md` | Extra guidance applied only to test files, using `applyTo: "**/*Tests*.cs"` |
| `.github/skills/code-review/SKILL.md` | A reusable review workflow with a five-point checklist |
| `.github/agents/legacy-analyzer.agent.md` | A read-only agent limited to `tools: ['read', 'search']` |

The target for the review skill and agent is `src/OrderFlow.Core/Services/LegacyPricingEngine.cs`: a dense, legacy-style quote calculator that is **not** used by the API. Do not tidy it up in this lab; it is the subject of the analysis.

**Paths and file names are case-sensitive on Linux.** Type them exactly as shown.

## How to create the files

Use either method; both create UTF-8 files in the right place.

- **Customizations editor:** open the Command Palette (`Ctrl+Shift+P`) and run **Chat: Open Customizations**. Use the **Instructions**, **Skills**, and **Agents** tabs and select **+** next to **Workspace**. Choose the location shown in the table if prompted.
- **Explorer:** right-click `.github`, choose **New File...**, and type the full relative path, for example `instructions/tests.instructions.md`. VS Code creates missing folders.

Use Copilot to draft content if you like, but review every line: you are responsible for what these files tell Copilot to do. Do not copy from `solutions/` unless you are using the time-saving fallback at the end.

## 1. Repository instructions (6 minutes)

1. Create `.github/copilot-instructions.md`. Keep it under 40 lines and specific to this repository. Cover:
   - where code lives (`src/OrderFlow.Core` for rules, `src/OrderFlow.Api/Program.cs` for routes, `tests/OrderFlow.Tests`)
   - money: `decimal`, rounded once with `MidpointRounding.AwayFromZero`
   - validation: throw `OrderValidationException` with field paths like `lines[0].quantity`
   - synthetic data only, no secrets, no logging of customer emails
   - how to build and test: `dotnet build ./OrderFlow.sln`, then `dotnet test ./OrderFlow.sln --no-build`
   - stop the API before building on Windows
2. **Verify discovery:** run **Chat: Open Customizations** and confirm the file is listed under **Instructions**.
3. **Verify the effect:** start a **new** chat in **Ask** and send:

   > How do I run this repository's tests, and how should discount amounts be rounded?

   **Expected:** the answer uses your commands and rounding rule, and the response's **References** (where shown) include `copilot-instructions.md`.

## 2. Test-specific instructions (6 minutes)

1. Create `.github/instructions/tests.instructions.md`. It must start with this frontmatter:

   ```markdown
   ---
   applyTo: "**/*Tests*.cs"
   ---
   ```

   Then add a few rules, for example: Arrange-Act-Assert, `[Theory]` with `[InlineData]` for boundaries, `Method_Condition_ExpectedResult` names, a fresh repository or `WebApplicationFactory<Program>` per test, exact `decimal` values with the `m` suffix, and no skipped or order-dependent tests.
2. **Verify discovery:** it appears under **Instructions** in the Customizations editor.
3. **Verify the effect:** start a new chat in **Agent**, attach `#DiscountCalculatorTests.cs`, and send:

   > Add one test showing that a Standard order with a single item at 0.01 has a total of 0.01.

   **Expected:** **References** include `tests.instructions.md`, and the new test follows your naming and structure rules. Run **Test OrderFlow**; it must pass. Keep or discard the new test; either is fine.

## 3. Code-review skill (9 minutes)

1. Create `.github/skills/code-review/SKILL.md`. The folder name and the `name` field must match:

   ```markdown
   ---
   name: code-review
   description: Review OrderFlow C# code or a diff against a five-point checklist covering correctness, edge cases, security and secrets, tests, and clarity. Use when asked to review code, a diff, or a pull request in this repository.
   ---
   ```

   Below the frontmatter, write the five checklist areas: **correctness**, **edge cases**, **security and secrets**, **tests**, and **clarity**. Add what a finding must contain: checklist area, `file:line`, problem, impact, and a suggested fix or test. Tell it not to edit files.
2. **Verify discovery:** it appears under **Skills** in the Customizations editor.
3. **Verify the effect:** start a new chat in **Agent** and send:

   > Use the code-review skill to review src/OrderFlow.Core/Services/LegacyPricingEngine.cs. Do not edit files.

   Depending on your VS Code version, you can also type `/code-review` to invoke the skill.

   **Expected:** findings grouped by your five areas, with line references. Check each one against the code. A good review finds several of these real, harmless issues:
   - unexplained numbers such as `0.12m`, `9.95m`, `0.065`, and `0.0725`
   - repeated shipping and tax values in several branches
   - tax calculated with `double` instead of `decimal`
   - the final `Math.Round(..., 2)` uses banker's rounding, unlike the API's `AwayFromZero`
   - region codes compared case-sensitively, so `"north"` silently gets the default tax rate
   - a `null` `lines` argument causes a `NullReferenceException` instead of a clear argument error
   - single-letter variable names

   The characterization tests in `tests/OrderFlow.Tests/LegacyPricingEngineTests.cs` confirm several of these behaviors. A finding that the code does not support is a hallucination; note it.

## 4. Read-only legacy analyzer agent (7 minutes)

1. Create `.github/agents/legacy-analyzer.agent.md`:

   ```markdown
   ---
   name: Legacy Analyzer
   description: Explain legacy C# code and its implicit business rules without changing any files.
   tools: ['read', 'search']
   ---
   ```

   In the body, tell it to read the code and its tests, list each business rule with `file:line`, name the magic numbers, list risks, separate facts from assumptions, and suggest characterization tests and a safe refactoring order. Tell it not to edit files or run commands.
2. **Verify discovery:** it appears under **Agents** in the Customizations editor, and **Legacy Analyzer** appears in the chat agent picker.
3. **Verify the effect:** start a new chat, choose **Legacy Analyzer**, and send:

   > Analyze LegacyPricingEngine.CalculateQuote and explain every business rule it applies.

   **Expected:** rules such as "Gold orders over 500 get 12% off" and "non-express orders of 75 or more after discount ship free", each with a line reference, plus the risks above. Tool activity shows only reading and searching.
4. **Check the restriction:** in the same chat, send:

   > Change the final rounding to MidpointRounding.AwayFromZero.

   **Expected:** the agent explains the change but does not edit the file, because it has no editing tool. Open **Source Control**: the only changes are your new customization files.

The tool list is a real boundary for this agent; a sentence like "do not edit" on its own is only guidance. Tool names and enforcement can differ between Copilot surfaces, which you compare in Lab 4.

## 5. Wrap up (2 minutes)

1. Run **Test OrderFlow**. Customization files do not affect the build; every test must still pass.
2. Commit the four files and push them to your copy's default branch (**Source Control > Commit**, then **Sync Changes**). Lab 4 uses them, and Copilot cloud agent reads customizations from the repository, not from your editor.

**Evidence to keep:** the four files, a response showing your instructions in **References**, the review findings you verified, and the agent's refusal to edit.

## If something goes wrong

| Symptom | Check |
| --- | --- |
| A file is not listed in the Customizations editor | Exact path and file name, including case; frontmatter starts on line 1 with `---`; the file is saved |
| The skill is not found | The folder is `.github/skills/code-review/` and the file is exactly `SKILL.md`; the `name` field is `code-review` |
| Instructions are not applied | Start a new chat; check **References**; check that `applyTo` matches the file you attached |
| The agent edited a file | Check that the `tools` line is in the frontmatter, not the body; discard the edit in Source Control |

**You run out of time:** copy the reference files. Read them first so you know what they tell Copilot to do.

Windows - PowerShell:

```powershell
New-Item -ItemType Directory -Force .github/instructions, .github/skills/code-review, .github/agents | Out-Null
Copy-Item solutions/lab-3-reference/copilot-instructions.md .github/copilot-instructions.md
Copy-Item solutions/lab-3-reference/tests.instructions.md .github/instructions/tests.instructions.md
Copy-Item solutions/lab-3-reference/code-review-SKILL.md .github/skills/code-review/SKILL.md
Copy-Item solutions/lab-3-reference/legacy-analyzer.agent.md .github/agents/legacy-analyzer.agent.md
```

Linux - Bash:

```bash
mkdir -p .github/instructions .github/skills/code-review .github/agents
cp solutions/lab-3-reference/copilot-instructions.md .github/copilot-instructions.md
cp solutions/lab-3-reference/tests.instructions.md .github/instructions/tests.instructions.md
cp solutions/lab-3-reference/code-review-SKILL.md .github/skills/code-review/SKILL.md
cp solutions/lab-3-reference/legacy-analyzer.agent.md .github/agents/legacy-analyzer.agent.md
```

Copying keeps the files' UTF-8 encoding. If you write these files from a shell instead of the editor, use PowerShell 7 or Bash; Windows PowerShell 5.1 redirection can produce UTF-16 files that Copilot may not read. See [the Lab 3 reference](../solutions/lab-3-reference/README.md).

Next: [Lab 4: Agents and surfaces](lab-4-agents-surfaces.md).
