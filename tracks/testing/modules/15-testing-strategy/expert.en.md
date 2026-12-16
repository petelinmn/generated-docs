---
title: "Testing strategy: expert theory"
lang: en
track: testing
kind: module
doc: expert
slug: 15-testing-strategy
part: 3
tags: [testing-strategy, code-coverage, risk-based-testing, test-pyramid, ci-cd]
versions: "Python 3.15, pytest 9, pytest-cov 7"
status: draft
updated: 2026-12-16
---

# Testing strategy: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## Shapes of the pyramid

The classic pyramid has more unit tests. The "trophy" (for front end) and the "honeycomb" (for microservices) move the centre to integration. The choice depends on where bugs live: in complex logic unit tests, in service glue integration and contract ones.

## What not to test

Generated code, trivial properties, third-party libraries. Time is better spent on risky places and on what changes often.

## Responsibility

Quality is the business of the whole team: developers write tests with the code, review checks them too, incidents turn into tests.

## Reference

| Strategy question | Default answer |
|---|---|
| What is critical? | money, data, permissions, main scenarios |
| Where unit? | rules and calculations |
| Where integration? | database, API, queues |
| Where E2E? | a few key paths |
| When to block a merge? | red tests and new uncovered critical logic |
| What about flaky? | an owner and a deadline |
| How to learn? | a test for every incident |

## Gotchas

### Gotcha 1. 100% at any price

Tests for the number give false confidence and slow changes.

### Gotcha 2. An inverted pyramid

Hundreds of E2E and few unit tests: long runs and instability.

### Gotcha 3. A strategy on paper

Without CI stages and owners it does not work.

## Code review checklist

- [ ] Risks are named and ranked
- [ ] Test types match the risks
- [ ] Feedback time is limited
- [ ] Coverage of changed code is controlled
- [ ] There is a rule for flaky tests
- [ ] Incidents become tests

## Interview questions

**1. What is a testing strategy?**

<details><summary>Answer</summary>

A plan: what to check, with what and when.

</details>

**2. What is risk-based testing?**

<details><summary>Answer</summary>

Effort proportional to the likelihood and severity of a bug.

</details>

**3. What does branch coverage show?**

<details><summary>Answer</summary>

Whether both sides of conditions were executed.

</details>

**4. Trick: which coverage threshold is right?**

<details><summary>Answer</summary>

There is no universal one; it depends on risk, the trend and changed code matter more.

</details>

**5. What is shift left?**

<details><summary>Answer</summary>

Checks as early in development as possible.

</details>

**6. What is the trophy?**

<details><summary>Answer</summary>

A shape with the stress on integration tests.

</details>

**7. How to speed up a PR?**

<details><summary>Answer</summary>

Split stages, parallelise, remove duplicates.

</details>

**8. How to measure suite quality?**

<details><summary>Answer</summary>

Escaped bugs, mutation score, flakiness.

</details>

**9. Who is responsible for quality?**

<details><summary>Answer</summary>

The whole team.

</details>

**10. What blocks a release?**

<details><summary>Answer</summary>

Criteria agreed in advance.

</details>

## Cheat sheet

```text
prioritise by likelihood x impact
fast tests per commit, slow ones on schedule
coverage finds gaps; gate the changed code
every incident becomes a test
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [coverage.py: Branch coverage](https://coverage.readthedocs.io/en/latest/branch.html)
- [Martin Fowler: Test Coverage](https://martinfowler.com/bliki/TestCoverage.html)
- [Martin Fowler: The Practical Test Pyramid](https://martinfowler.com/articles/practical-test-pyramid.html)
- [DORA: Test automation](https://dora.dev/capabilities/test-automation/)
