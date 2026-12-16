---
title: "Mutation testing: advanced theory"
lang: en
track: testing
kind: module
doc: advanced
slug: 09-mutation-testing
part: 2
tags: [mutation-testing, stryker, mutmut, code-coverage, test-quality]
versions: "Python 3.15, pytest 9, Stryker.NET 5.2, mutmut 3"
status: draft
updated: 2026-12-16
---

# Mutation testing: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Stryker.NET

The same function in C#: `total >= 100 ? total * 0.9m : total` with tests for 200 and 50.

```bash
dotnet tool install dotnet-stryker
cd Tests
dotnet stryker
```

```text
[19:20:04 INF] 5 mutants created
[19:20:05 INF] 5     total mutants will be tested

Killed:   4
Survived: 1
Timeout:  0
Errors:  0

[19:20:17 INF] The final mutation score is 80.00 %
```

The same mutant survived: `total > 100`. The HTML report shows every mutant right in the code.

## mutmut

```bash
pip install mutmut
mutmut run
mutmut browse
```

> ⚠️ Verify: mutmut needs `fork`, so on Windows it runs under WSL; it was not run here.

## Where to apply

A mutation run is slow. It is run on changed files (`--since` in Stryker) and on important business logic, not on the whole repository in every commit.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [Stryker.NET: Introduction](https://stryker-mutator.io/docs/stryker-net/introduction/)
- [Stryker: Mutant states and metrics](https://stryker-mutator.io/docs/mutation-testing-elements/mutant-states-and-metrics/)
- [mutmut documentation](https://mutmut.readthedocs.io/en/latest/)
