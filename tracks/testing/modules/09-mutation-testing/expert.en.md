---
title: "Mutation testing: expert theory"
lang: en
track: testing
kind: module
doc: expert
slug: 09-mutation-testing
part: 2
tags: [mutation-testing, stryker, mutmut, code-coverage, test-quality]
versions: "Python 3.15, pytest 9, Stryker.NET 5.2, mutmut 3"
status: draft
updated: 2026-12-16
---

# Mutation testing: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## What a mutant is

The tool changes the syntax tree: swaps operators, conditions, literals, removes calls. Stryker compiles all mutations into one assembly and switches them on one at a time, so as not to rebuild the project each time, and uses coverage to run only the tests that execute the mutant.

## Equivalent mutants

Some changes do not change behaviour (`i < n` → `i != n` in a simple loop). They cannot be killed, so 100% is not the goal. The score: `killed + timeouts` / all checked mutants (without compile errors and ignored ones).

## Reference

| Status (Stryker) | Meaning |
|---|---|
| Killed | a test failed |
| Survived | the tests passed |
| NoCoverage | the mutant was not executed |
| Timeout | an infinite loop and the like |
| CompileError | the mutant did not build |
| Ignored | excluded by configuration |

| Stryker setting | Purpose |
|---|---|
| `--mutate` | which files to mutate |
| `--since` | only what changed against a branch |
| `--break-at N` | fail the build below score N |
| `stryker-config.json` | settings in a file |

## Gotchas

### Gotcha 1. Taking mutants for coverage

100% coverage with a 60% mutation score is a usual thing.

### Gotcha 2. Chasing 100%

Equivalent mutants and logging are not worth the effort.

### Gotcha 3. Flaky tests

A random failure "kills" a mutant and inflates the score. Make the tests stable first.

## Code review checklist

- [ ] Tests are stable and fast
- [ ] Important logic is mutated
- [ ] Surviving mutants are analysed
- [ ] Boundaries are covered by tests
- [ ] The CI threshold is not invented and grows gradually
- [ ] Equivalent mutants are marked

## Interview questions

**1. What is mutation testing?**

<details><summary>Answer</summary>

Checking tests by deliberate changes to the code.

</details>

**2. What does "a mutant survived" mean?**

<details><summary>Answer</summary>

The tests did not notice the change.

</details>

**3. Why is it better than coverage?**

<details><summary>Answer</summary>

It checks that the result is really verified.

</details>

**4. What is an equivalent mutant?**

<details><summary>Answer</summary>

A change without a change of behaviour.

</details>

**5. Trick: is 100% needed?**

<details><summary>Answer</summary>

No, some mutants are equivalent or unimportant.

</details>

**6. Why is it slow?**

<details><summary>Answer</summary>

Tests run for every mutant.

</details>

**7. How to speed up?**

<details><summary>Answer</summary>

Only changed files, coverage analysis, fast unit tests.

</details>

**8. What to do with a surviving boundary mutant?**

<details><summary>Answer</summary>

Add a test for the boundary value.

</details>

**9. Tools?**

<details><summary>Answer</summary>

Stryker (.NET, JS), mutmut and cosmic-ray (Python), PIT (Java).

</details>

**10. Where in CI?**

<details><summary>Answer</summary>

On the changes of a PR or on a schedule.

</details>

## Cheat sheet

```text
mutant survived -> missing or weak assertion
dotnet stryker [--since] [--break-at N] | mutmut run
score is a signal, not a goal
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [Stryker.NET: Introduction](https://stryker-mutator.io/docs/stryker-net/introduction/)
- [Stryker: Mutant states and metrics](https://stryker-mutator.io/docs/mutation-testing-elements/mutant-states-and-metrics/)
- [mutmut documentation](https://mutmut.readthedocs.io/en/latest/)
