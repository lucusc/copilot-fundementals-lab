# Lab 3 reference: customization files

These four files are complete examples. They are stored here, under different names or locations, so Copilot does not load them until you copy them into place.

| Reference file | Copy to | Notes |
| --- | --- | --- |
| [`copilot-instructions.md`](copilot-instructions.md) | `.github/copilot-instructions.md` | Under 40 lines; applies to every request in the repository |
| [`tests.instructions.md`](tests.instructions.md) | `.github/instructions/tests.instructions.md` | `applyTo: "**/*Tests*.cs"` limits it to test files |
| [`code-review-SKILL.md`](code-review-SKILL.md) | `.github/skills/code-review/SKILL.md` | Rename to `SKILL.md`; `name: code-review` must match the folder |
| [`legacy-analyzer.agent.md`](legacy-analyzer.agent.md) | `.github/agents/legacy-analyzer.agent.md` | `tools: ['read', 'search']` gives it no editing or terminal tools |

Paths and names are case-sensitive on Linux.

## Copy them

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

Then follow the verification steps in [Lab 3](../../labs/lab-3-customizations.md): confirm each file is listed in **Chat: Open Customizations**, and observe its effect in a new chat.

## What a good review of LegacyPricingEngine finds

These issues are deliberate, harmless, and isolated: `LegacyPricingEngine` is not called by the API. Line numbers refer to `src/OrderFlow.Core/Services/LegacyPricingEngine.cs` in the starter.

| Area | Finding | Where |
| --- | --- | --- |
| Clarity | Unexplained values such as `0.12m`, `9.95m`, `0.065`, `0.0725`, `75`, `500` | Throughout, for example lines 25, 63, 92, 100 |
| Clarity | Express shipping `9.95m` repeated in three branches; the `0.0725` rate appears twice in different types | Lines 63, 69, 73; 100 and 110 |
| Correctness | Tax calculated with `double` and cast back to `decimal` | Lines 89 and 107 |
| Correctness | Final `Math.Round(..., 2)` uses banker's rounding, unlike the API's `AwayFromZero`; 79.065 becomes 79.06 | Line 113 |
| Edge cases | Region codes compared case-sensitively; `"north"` silently gets the 5% default | Lines 90 to 105 |
| Edge cases | A `null` `lines` argument throws `NullReferenceException` instead of `ArgumentNullException` | Line 14 |
| Tests | Characterization tests exist, but none cover express shipping for non-Gold tiers or the Standard over-1000 discount | `tests/OrderFlow.Tests/LegacyPricingEngineTests.cs` |
| Clarity | Single-letter names `t`, `c`, `d`, `s`, `r`, `l` | Lines 12 onward |

The characterization tests in `LegacyPricingEngineTests.cs` pin several of these behaviors, so findings can be checked against real results rather than speculation. There are no secrets, real personal data, or logging in this class; a review that reports them is wrong.
