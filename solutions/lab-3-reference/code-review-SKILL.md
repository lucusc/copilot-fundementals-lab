---
name: code-review
description: Review OrderFlow C# code or a diff against a five-point checklist covering correctness, edge cases, security and secrets, tests, and clarity. Use when asked to review code, a diff, or a pull request in this repository.
---
# OrderFlow code review

Review only the code or diff you are given. Read related code and tests when you need them to confirm a finding. Do not edit files.

## Checklist

1. **Correctness**: The code does what its name, comments, and callers expect. Money uses `decimal` and is rounded once with `MidpointRounding.AwayFromZero`.
2. **Edge cases**: Null or empty input, zero and negative numbers, boundaries such as exactly 10 items, unknown enum values, and case-sensitive string comparisons.
3. **Security and secrets**: No secrets, tokens, or real personal data in code, tests, or logs. No logging of customer emails or request bodies. Input is validated before use.
4. **Tests**: Each behavior change has a focused xUnit test, including failure paths and boundaries. Tests are independent and assert exact values.
5. **Clarity**: Named constants instead of magic numbers, no duplicated branches, short methods, and names that explain intent.

## Output

For each finding, give the checklist area, `file:line`, the problem, why it matters, and a concrete fix or test.
Order findings by impact. If a checklist area has no findings, say so.
State anything you could not verify, such as behavior you did not run.
