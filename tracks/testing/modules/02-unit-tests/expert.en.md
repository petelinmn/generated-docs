---
title: "Unit tests: expert theory"
lang: en
track: testing
kind: module
doc: expert
slug: 02-unit-tests
part: 1
tags: [unit-testing, pytest, xunit, parametrized-tests, fixtures]
versions: "pytest 9, xUnit v3, .NET 11, Python 3.15"
status: draft
updated: 2026-12-16
---

# Unit tests: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## How pytest finds fixtures

The name of a test parameter is the name of a fixture. pytest builds a dependency graph (`session` depends on `server`), creates objects in dependency order, caches them for the `scope` and runs teardown in reverse order. A fixture with a wide `scope` cannot depend on one with a narrow scope.

## Parallelism in xUnit

Tests of **one class** run one after another, classes of different collections run in parallel. A class without `[Collection]` forms its own collection. That is why shared static state gives unstable failures. `TestContext.Current.CancellationToken` helps cancel long operations.

pytest runs tests one by one by default; the `pytest-xdist` plugin (`-n auto`) adds parallelism, with its own `session` fixtures in every process.

## Reference

| Task | pytest | xUnit v3 |
|---|---|---|
| parameters | `@pytest.mark.parametrize` | `[Theory]` + `[InlineData]`, `[MemberData]`, `[ClassData]` |
| skip | `@pytest.mark.skip`, `skipif` | `[Fact(Skip = "…")]`, `Assert.Skip(…)` |
| marks | `@pytest.mark.slow`, `-m` | `[Trait("Category", "Slow")]` |
| expected failure | `@pytest.mark.xfail` | — |
| timeout | the `pytest-timeout` plugin | `[Fact(Timeout = 5000)]` for async tests |
| output from a test | `print`, `-s` | `ITestOutputHelper` |
| collections | `assert a == b` | `Assert.Equal`, `Assert.Contains`, `Assert.Single`, `Assert.Empty` |
| all checks at once | plugins | `Assert.Multiple(…)` |

Running: `pytest -k withdraw`, `pytest -x` (stop at the first), `pytest --lf` (only failed), `dotnet test`.

## Gotchas

### Gotcha 1. A mutable object in a `module` fixture

Tests start to affect each other. A wide `scope` is only for immutable or expensive and resettable things.

### Gotcha 2. `pytest.raises` around several lines

An exception from the setup also "passes" the test. Keep one line inside the block.

### Gotcha 3. `async void` in xUnit v3

Not supported: the test fails at once. Return `Task` or `ValueTask`.

## Code review checklist

- [ ] One test — one behaviour
- [ ] Similar cases are parametrized
- [ ] Fixtures have the smallest `scope`
- [ ] Cleanup through `yield` / `Dispose`
- [ ] No `if` and loops in a test body
- [ ] No shared static state

## Interview questions

**1. What is a fixture?**

<details><summary>Answer</summary>

The prepared environment of a test and its cleanup.

</details>

**2. Why parametrization?**

<details><summary>Answer</summary>

One check on many inputs with a separate result for each.

</details>

**3. How does `[Fact]` differ from `[Theory]`?**

<details><summary>Answer</summary>

A `Theory` gets data and runs once per set.

</details>

**4. When does the code after `yield` run?**

<details><summary>Answer</summary>

After the fixture scope ends, also when the test fails.

</details>

**5. Trick: do tests of one xUnit class share fields?**

<details><summary>Answer</summary>

No, there is a new instance per test.

</details>

**6. What is `conftest.py` for?**

<details><summary>Answer</summary>

Shared fixtures and settings of a folder.

</details>

**7. How to check console output?**

<details><summary>Answer</summary>

`capsys` in pytest; in C# better inject a `TextWriter`.

</details>

**8. What is `IClassFixture<T>`?**

<details><summary>Answer</summary>

One instance of `T` for all tests of the class.

</details>

**9. Do tests run in parallel?**

<details><summary>Answer</summary>

xUnit: different collections in parallel; pytest: only with xdist.

</details>

**10. Should private methods be tested?**

<details><summary>Answer</summary>

Check them through the public API; a wish to test private ones speaks about the design.

</details>

## Cheat sheet

```text
pytest: fixture, yield, parametrize, tmp_path, monkeypatch, capsys, conftest.py
pytest -k name | -x | --lf | -m mark
xUnit v3: [Fact], [Theory]+[InlineData|MemberData], ctor/Dispose, IClassFixture<T>
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [pytest: How to use fixtures](https://docs.pytest.org/en/stable/how-to/fixtures.html)
- [pytest: Parametrizing tests](https://docs.pytest.org/en/stable/how-to/parametrize.html)
- [xUnit.net: Shared context between tests](https://xunit.net/docs/shared-context)
- [xUnit.net: What is new in v3](https://xunit.net/docs/getting-started/v3/whats-new)
