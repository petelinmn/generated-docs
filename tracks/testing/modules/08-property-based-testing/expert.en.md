---
title: "Property-based testing: expert theory"
lang: en
track: testing
kind: module
doc: expert
slug: 08-property-based-testing
part: 2
tags: [property-based-testing, hypothesis, fscheck, shrinking]
versions: "Hypothesis 6, FsCheck 3, Python 3.15, .NET 11"
status: draft
updated: 2026-12-16
---

# Property-based testing: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## How generation works

A strategy describes a set of values and how to build them. Hypothesis records the "choices" an example was built from; shrinking simplifies this record, so shrunk values stay valid for the strategy. Found failures are saved in the `.hypothesis/` folder and tried first on the next run.

FsCheck generates values from parameter types and grows the "size" from test to test; a custom generator is set through `Arbitrary`.

## Filters

`assume(condition)` discards unsuitable examples. If too many are discarded, Hypothesis reports a health check error: better build the needed values with a strategy (`st.integers(min_value=1)`, `.map`).

## Reference

| Hypothesis | Purpose |
|---|---|
| `st.integers`, `st.text`, `st.lists`, `st.dictionaries` | basic strategies |
| `st.builds(Class, …)` | objects |
| `.map`, `.filter`, `st.one_of` | transformation and choice |
| `@composite` | composite dependent values |
| `@example(…)` | a mandatory case |
| `@settings(max_examples=…, deadline=…)` | settings |
| `assume` | discard a case |

| FsCheck | Purpose |
|---|---|
| `[Property]` | a property in xUnit |
| `Prop.ForAll` | a property in code |
| `Arb`, `Gen` | generators |
| `.When(…)`, `==>` | a precondition |

## Gotchas

### Gotcha 1. The property repeats the implementation

An expected value computed with the same algorithm checks nothing. Look for an inverse operation or an invariant.

### Gotcha 2. `float` and `NaN`

`st.floats()` yields `NaN` and infinities; `NaN != NaN`. Set `allow_nan=False` if they are not needed.

### Gotcha 3. A slow example

By default a case has a `deadline` of 200 ms; slow tests fail because of time.

## Code review checklist

- [ ] The property does not copy the implementation
- [ ] The generator covers empty and boundary values
- [ ] Few examples are discarded
- [ ] A found counterexample is added as `@example`
- [ ] Failures are reproducible
- [ ] The property has no external effects

## Interview questions

**1. What is a property-based test?**

<details><summary>Answer</summary>

A check of a property on generated inputs.

</details>

**2. What is shrinking?**

<details><summary>Answer</summary>

Simplifying a found counterexample.

</details>

**3. Name a typical property.**

<details><summary>Answer</summary>

Reversibility of encoding.

</details>

**4. How does it differ from fuzzing?**

<details><summary>Answer</summary>

Fuzzing usually looks for crashes; property tests check stated properties.

</details>

**5. Trick: do they replace examples?**

<details><summary>Answer</summary>

No, examples document concrete cases.

</details>

**6. What is stateful testing?**

<details><summary>Answer</summary>

Generating sequences of actions and comparing with a model.

</details>

**7. How to reproduce a failure?**

<details><summary>Answer</summary>

The Hypothesis example database, `@example`, a seed in FsCheck.

</details>

**8. What does `assume` do?**

<details><summary>Answer</summary>

Discards an unsuitable example.

</details>

**9. How many examples by default?**

<details><summary>Answer</summary>

100 in Hypothesis (`max_examples`); 100 in FsCheck too (`MaxTest`).

</details>

**10. When are they especially useful?**

<details><summary>Answer</summary>

Parsers, serialization, algorithms, data structures.

</details>

## Cheat sheet

```text
properties: round-trip, invariant, idempotence, model comparison, never crashes
@given(strategy) | @example | assume | @settings(max_examples=...)
C#: [Property] from FsCheck.Xunit.v3
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [Hypothesis documentation](https://hypothesis.readthedocs.io/en/latest/)
- [FsCheck documentation](https://fscheck.github.io/FsCheck/)
