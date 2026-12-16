---
title: "Test design: expert theory"
lang: en
track: testing
kind: module
doc: expert
slug: 05-test-design
part: 1
tags: [test-design, boundary-value-analysis, equivalence-partitioning, decision-table]
versions: "Python 3.15, pytest 9"
status: draft
updated: 2026-12-16
---

# Test design: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## Combinatorial explosion

Three flags give 8 combinations, ten give 1024. **Pairwise** covers all pairs of values with few cases: in practice many defects show up in the interaction of one or two parameters (tools: PICT, `allpairspy`). It is a heuristic, not a guarantee.

## State transitions

For objects with a status a "state × event" table is drawn and both allowed and forbidden transitions are checked.

## Structural coverage

Lines, branches, conditions, paths — each more expensive. Coverage shows untested code, not the quality of checks: that is what [mutation testing](../09-mutation-testing/overview.en.md) does.

## Reference

| Technique | When | Example |
|---|---|---|
| equivalence classes | ranges and categories | weight, role |
| boundary values | thresholds | 1 and 1.001 |
| decision table | combinations of conditions | express × total |
| state transitions | statuses | an order |
| pairwise | many independent parameters | browser × OS × language |
| error guessing | experience | an empty string |

A test name: `test_<what>_<condition>_<expectation>` or in C# `Method_Condition_Expected`.

## Gotchas

### Gotcha 1. Only the "middle" of a class

`<=` instead of `<` passes such tests. Take values on both sides of a threshold.

### Gotcha 2. Fractional boundaries

`0.1 + 0.2` is slightly more than `0.3`: check `float` thresholds explicitly or use `Decimal`.

### Gotcha 3. Two invalid inputs at once

The first check fires, the second stays untested. Break one rule at a time.

## Code review checklist

- [ ] There is a case for every class
- [ ] Values on both sides of thresholds are checked
- [ ] One test — one violation
- [ ] Expected values are explicit
- [ ] Names and `id`s describe the case
- [ ] Forbidden transitions are checked

## Interview questions

**1. What is an equivalence class?**

<details><summary>Answer</summary>

A set of inputs with the same behaviour.

</details>

**2. Why boundary values?**

<details><summary>Answer</summary>

Comparison bugs show up at the edges.

</details>

**3. What is a decision table?**

<details><summary>Answer</summary>

A list of condition combinations and expected actions.

</details>

**4. Why is logic in a test bad?**

<details><summary>Answer</summary>

It repeats the bug of the code and needs tests itself.

</details>

**5. Trick: is 100% branch coverage enough?**

<details><summary>Answer</summary>

No: branches are passed while boundaries may be unchecked.

</details>

**6. What is pairwise?**

<details><summary>Answer</summary>

Covering all pairs of parameter values.

</details>

**7. How to test statuses?**

<details><summary>Answer</summary>

A transition table, including forbidden ones.

</details>

**8. What is a negative test?**

<details><summary>Answer</summary>

A check of the reaction to invalid input.

</details>

**9. What is a test data builder?**

<details><summary>Answer</summary>

An object with sensible defaults where the test sets only what matters.

</details>

**10. How many checks in a test?**

<details><summary>Answer</summary>

As many as one behaviour needs.

</details>

## Cheat sheet

```text
partition inputs -> one case per class
boundaries -> below, on, above
decision table -> combinations of conditions
explicit expected values, one rule broken at a time
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [pytest: Parametrizing tests](https://docs.pytest.org/en/stable/how-to/parametrize.html)
- [ISTQB Glossary](https://glossary.istqb.org/)
