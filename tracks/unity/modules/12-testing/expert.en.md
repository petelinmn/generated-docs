---
title: "Testing: expert theory"
lang: en
track: unity
kind: module
doc: expert
slug: 12-testing
part: 2
tags: [unity, testing, test-framework, editmode, playmode, nunit]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Testing: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## Filters and reports

`-testFilter` and `-testCategory` select tests; the result is XML in NUnit format, which CI systems read.

## Flakiness

PlayMode tests with waits on time and physics are flaky: wait for a condition with a timeout, fix the seed, isolate scenes.

## What else is checked

Asset checks (no `Missing`, import settings) are convenient as EditMode tests; performance with the Performance Testing package.

## Reference

| Attribute | Purpose |
|---|---|
| `[Test]` | an ordinary test |
| `[UnityTest]` | a coroutine test |
| `[SetUp]`, `[TearDown]` | preparation and cleanup |
| `[TestCase]` | parameters |
| `LogAssert.Expect` | an expected console message |

## Gotchas

### Gotcha 1. `-quit` together with `-runTests`

The tests have no time to run.

### Gotcha 2. Objects are not destroyed between tests

One test affects another.

### Gotcha 3. An unexpected `LogError`

The test fails if the message was not expected.

## Code review checklist

- [ ] Rules are covered by EditMode
- [ ] PlayMode only where the loop is needed
- [ ] Objects are removed
- [ ] No "by eye" waits
- [ ] Randomness and time are controllable
- [ ] Tests run in CI

## Interview questions

**1. EditMode against PlayMode?**

<details><summary>Answer</summary>

Without the game loop against inside it.

</details>

**2. What is the framework based on?**

<details><summary>Answer</summary>

NUnit.

</details>

**3. Trick: what does `-quit` do with tests?**

<details><summary>Answer</summary>

Closes the editor earlier.

</details>

**4. When `[UnityTest]`?**

<details><summary>Answer</summary>

When frames must be awaited.

</details>

**5. How to test a timer?**

<details><summary>Answer</summary>

Pass time as a parameter.

</details>

**6. Why are tests flaky?**

<details><summary>Answer</summary>

Time, physics, shared state.

</details>

**7. Where are the results?**

<details><summary>Answer</summary>

XML by `-testResults`.

</details>

**8. What about `Debug.LogError`?**

<details><summary>Answer</summary>

Fails the test without `LogAssert.Expect`.

</details>

**9. How to test a `MonoBehaviour`?**

<details><summary>Answer</summary>

Move the logic out or create an object in the test.

</details>

**10. What to test in assets?**

<details><summary>Answer</summary>

References and settings.

</details>

## Cheat sheet

```text
EditMode: rules; PlayMode: loop behaviour
Unity -batchmode -runTests -testPlatform EditMode -testResults r.xml  (no -quit)
inject time and randomness
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [Unity: Test Framework command line reference](https://docs.unity.com/en-us/engine/6000.7/manual/programming-environment/test-framework-introduction/reference-command-line)
- [Unity: Test Framework](https://docs.unity3d.com/Packages/com.unity.test-framework@latest)
- [NUnit](https://docs.nunit.org/)
