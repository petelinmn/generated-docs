---
title: "Testing fundamentals: expert theory"
lang: en
track: testing
kind: module
doc: expert
slug: 01-testing-basics
part: 1
tags: [testing, unit-testing, test-pyramid, arrange-act-assert, first-principles]
versions: "pytest 9, xUnit v3, .NET 11, Python 3.15"
status: draft
updated: 2026-12-16
---

# Testing fundamentals: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## FIRST

| Letter | Property | Violation |
|---|---|---|
| F | fast | a test waits for seconds |
| I | isolated | shared state, as above |
| R | repeatable | current time, randomness |
| S | self-validating | the output has to be read by eye |
| T | timely | tests "later" never get written |

## How a test runner works

pytest finds `test_*.py` files and `test_*` functions, rewrites `assert` to show values and runs every test separately; a failed `assert` is an `AssertionError`. xUnit v3 finds methods with `[Fact]` and creates **a new class instance for every test**, so class fields do not carry state.

## What tests do not do

A test shows the presence of a bug, not its absence: only the cases you thought of are checked. For the rest there are property-based tests, review, static analysis and observation in production.

## Reference

| pytest | xUnit v3 | Meaning |
|---|---|---|
| `def test_x()` | `[Fact]` | a test |
| `@pytest.mark.parametrize` | `[Theory]`, `[InlineData]` | parameters |
| `assert a == b` | `Assert.Equal(expected, actual)` | equality |
| `pytest.raises` | `Assert.Throws<T>` | an expected error |
| `pytest.approx` | `Assert.Equal(a, b, precision)` | fractional numbers |
| fixture | constructor, `IClassFixture<T>` | setup |
| `pytest -k name` | `--filter-method` | selective run |

| What to check | Example cases |
|---|---|
| usual | two items with a discount |
| boundaries | empty, discount 0 and 1 |
| errors | discount 1.5 |

## Gotchas

### Gotcha 1. Argument order in `Assert.Equal`

The **expected** value goes first: swapped, the failure message misleads.

### Gotcha 2. `float` for money

`0.1 + 0.2 != 0.3`. Use `Decimal`/`decimal` for money, `pytest.approx` for fractional calculations.

### Gotcha 3. A green test that never ran

A function without the `test_` prefix is skipped silently. Make sure a new test has failed at least once.

## Code review checklist

- [ ] The test name describes behaviour
- [ ] Arrange, Act, Assert are visible
- [ ] There is a check able to fail
- [ ] Boundaries and errors are tested
- [ ] No dependence on order, time and network
- [ ] The expected value is written out

## Code review example 1: a test without a check

Bad code:

```python
def total(prices):
    return sum(prices[1:])  # bug: skips the first item


def test_total_runs():
    total([10, 20])  # no assertion: passes with any result


def test_total_is_positive():
    assert total([10, 20]) > 0  # too weak to notice the bug
```

Reviewer remarks: the first test asserts nothing; the second checks a condition that holds with the bug too; the names do not say what is expected.

The fix is an exact value:

```python
def total(prices):
    result = 0
    for price in prices[1:]:  # bug: skips the first item
        result += price
    return result


def test_total_of_two_items():
    assert total([10, 20]) == 30
```

This test fails until the bug is fixed, as it should.

## Interview questions

**1. Why are tests needed?**

<details><summary>Answer</summary>

To find errors quickly and to change code safely.

</details>

**2. What is AAA?**

<details><summary>Answer</summary>

Arrange, Act, Assert: setup, action, check.

</details>

**3. What is the test pyramid?**

<details><summary>Answer</summary>

Many fast unit tests, fewer integration ones, few E2E.

</details>

**4. What is FIRST?**

<details><summary>Answer</summary>

Fast, Isolated, Repeatable, Self-validating, Timely.

</details>

**5. Trick: does 100% coverage mean no bugs?**

<details><summary>Answer</summary>

No: lines can be executed without the result being checked.

</details>

**6. Why must tests be independent?**

<details><summary>Answer</summary>

Otherwise the result depends on order and failures are hard to analyse.

</details>

**7. What does "a test must be able to fail" mean?**

<details><summary>Answer</summary>

It has to turn red when the behaviour breaks.

</details>

**8. How does a unit test differ from an integration one?**

<details><summary>Answer</summary>

It does not touch external systems.

</details>

**9. What to do with a found bug?**

<details><summary>Answer</summary>

First write a failing test, then fix.

</details>

**10. When do tests not pay off?**

<details><summary>Answer</summary>

One-off scripts and throwaway prototypes.

</details>

## Cheat sheet

```text
Arrange - Act - Assert
one behaviour per test, expected value written out
test boundaries and errors
independent, fast, repeatable
a test must be able to fail
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [pytest: Get started](https://docs.pytest.org/en/stable/getting-started.html)
- [xUnit.net v3: Getting started](https://xunit.net/docs/getting-started/v3/getting-started)
- [Martin Fowler: The Practical Test Pyramid](https://martinfowler.com/articles/practical-test-pyramid.html)
