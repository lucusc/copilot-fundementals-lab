# Reference material

These folders hold reference answers for the four labs. Use them when the facilitator suggests it, when you are short of time, or after you have tried a lab yourself.

| Folder | Contents | How to use it |
| --- | --- | --- |
| [lab-1-reference](lab-1-reference/README.md) | Quantity validation and its tests, as a patch | `git apply` |
| [lab-2-reference](lab-2-reference/README.md) | Bulk discount and its tests, as a patch | `git apply` |
| [lab-3-reference](lab-3-reference/README.md) | The four customization files | Copy each file to its destination under `.github/` |
| [lab-4-reference](lab-4-reference/README.md) | Summary endpoint (issue scope), then the status filter (steering message), as two patches | `git apply`, in order |

## Why they live here

- **Not compiled.** No project file includes this folder, and the reference code is stored as patches, so the starter build never sees it.
- **Not loaded automatically.** Copilot loads customizations from locations such as `.github/copilot-instructions.md`, `.github/instructions/`, `.github/skills/`, and `.github/agents/`. The Lab 3 files here have the right content but are not in those locations, and the skill file is named `code-review-SKILL.md` rather than `SKILL.md`.
- **Still readable.** These are ordinary repository files. Copilot can read them if you attach them or ask it to search broadly, so leave `solutions` out of your prompts during the exercises.

## Applying a patch safely

Every patch applies to the **original starter**. The labs do not depend on each other, so each patch also applies after the others, except that the second Lab 4 patch needs the first.

The commands are the same in PowerShell and Bash. Save your own attempt first; nothing here deletes work:

```text
git status
git stash push --include-untracked -m "my attempt"
git apply --check solutions/lab-1-reference/lab-1-quantity-validation.patch
git apply solutions/lab-1-reference/lab-1-quantity-validation.patch
```

`git apply --check` reports a conflict and changes nothing if your files differ from the starter. `git stash list` shows saved attempts and `git stash apply` restores one. After applying, run **Test OrderFlow** (or `dotnet build ./OrderFlow.sln` then `dotnet test ./OrderFlow.sln --no-build`).

Facilitators: rehearse with these patches in a separate clone, not in the branch participants start from. See the [facilitator guide](../labs/facilitator.md).
