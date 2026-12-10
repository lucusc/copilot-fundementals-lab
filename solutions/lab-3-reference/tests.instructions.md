---
applyTo: "**/*Tests*.cs"
---
# OrderFlow test conventions

- Use xUnit `[Fact]` for a single case and `[Theory]` with `[InlineData]` for boundaries, for example 9, 10, and 11 items.
- Structure each test as Arrange, Act, Assert. Add those comments when a test is longer than a few lines.
- Name tests `Method_Condition_ExpectedResult`.
- Create a fresh `InMemoryOrderRepository` or `WebApplicationFactory<Program>` in each test. Do not share mutable state between tests.
- Assert exact `decimal` money values with the `m` suffix, and include a rounding case when money changes.
- In API tests, assert the status code first, then only the JSON fields that matter.
- Do not add skipped tests, sleeps, or tests that depend on run order.
- Use synthetic data with `@example.test` addresses.
