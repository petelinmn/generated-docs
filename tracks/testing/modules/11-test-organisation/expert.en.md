---
title: "Test organisation: expert theory"
lang: en
track: testing
kind: module
doc: expert
slug: 11-test-organisation
part: 2
tags: [test-organisation, test-data-builder, pytest-markers, parallel-testing]
versions: "Python 3.15, pytest 9, pytest-xdist 3.9"
status: draft
updated: 2026-12-16
---

# Test organisation: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## How xdist splits work

`-n 4` starts 4 worker processes; each collects the tests itself and the controller hands them out in chunks. `session` fixtures are created **in every process**, so shared resources (a port, a database) have to depend on `worker_id`.

## A speed budget

Feedback takes seconds locally and minutes in a PR. Spread over stages: fast tests on every commit, integration ones on a PR, E2E and load ones on a schedule or before a release. Sharding in CI is helped by `pytest --splits` (plugins) or a job matrix.

## Reference

| Task | pytest | dotnet |
|---|---|---|
| select by mark | `-m "not slow"` | `--filter-not-trait "Category=Slow"` (MTP) |
| by name | `-k` | `--filter-method` |
| in parallel | `-n auto` | by default per collection |
| slow ones | `--durations=10` | a TRX report |
| coverage | `--cov=shop` | `dotnet test --coverage` (an MTP extension) |
| shared settings | `pytest.ini`, `conftest.py` | `Directory.Build.props`, `xunit.runner.json` |

## Gotchas

### Gotcha 1. One Object Mother for everything

One huge factory with a dozen variants becomes what couples all tests. A builder with explicit overrides is more flexible.

### Gotcha 2. Parallelism and a shared file

Tests writing to one path fail only with `-n`.

### Gotcha 3. Helpers with hidden checks

A check inside a helper without a telling name makes analysis hard. Call it `assert_order_is_paid`.

## Code review checklist

- [ ] Data is created by builders
- [ ] Values that matter are visible in the test
- [ ] Slow tests are marked
- [ ] The suite passes in parallel
- [ ] The test structure mirrors the code
- [ ] Dead tests and unexplained skips are removed

## Interview questions

**1. What is a test data builder?**

<details><summary>Answer</summary>

Creating objects with sensible defaults.

</details>

**2. Where to keep shared fixtures?**

<details><summary>Answer</summary>

`conftest.py`; in .NET fixtures and a shared project.

</details>

**3. Why markers?**

<details><summary>Answer</summary>

To select subsets: fast, integration.

</details>

**4. How to speed up a suite?**

<details><summary>Answer</summary>

Parallelism, fewer slow tests, shared heavy resources.

</details>

**5. Trick: how many times does a `session` fixture run with `-n 4`?**

<details><summary>Answer</summary>

Four, once in each process.

</details>

**6. How to name tests?**

<details><summary>Answer</summary>

By behaviour and condition.

</details>

**7. What to do with skipped tests?**

<details><summary>Answer</summary>

State a reason and a deadline or delete them.

</details>

**8. Is DRY needed in tests?**

<details><summary>Answer</summary>

In moderation: readability matters more.

</details>

**9. Where to run E2E?**

<details><summary>Answer</summary>

As a separate stage.

</details>

**10. How to find the slowest?**

<details><summary>Answer</summary>

`--durations`.

</details>

## Cheat sheet

```text
builders: defaults + explicit overrides
pytest.ini: markers, --strict-markers
-m "not slow" | -k name | -n auto | --durations=10
session fixtures are per xdist worker
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [pytest: Good integration practices](https://docs.pytest.org/en/stable/explanation/goodpractices.html)
- [pytest: Marks](https://docs.pytest.org/en/stable/how-to/mark.html)
- [pytest-xdist](https://pytest-xdist.readthedocs.io/en/stable/)
- [.NET: Unit testing best practices](https://learn.microsoft.com/en-us/dotnet/core/testing/unit-testing-best-practices)
