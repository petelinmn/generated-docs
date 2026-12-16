---
title: "Mutation testing"
lang: en
track: testing
kind: module
doc: overview
slug: 09-mutation-testing
part: 2
levels: [1, 2, 3, 4]
tags: [mutation-testing, stryker, mutmut, code-coverage, test-quality]
versions: "Python 3.15, pytest 9, Stryker.NET 5.2, mutmut 3"
status: draft
updated: 2026-12-16
---

# Mutation testing

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Coverage shows that code was executed. **Mutation testing** checks whether tests notice an error: the tool makes small changes (mutants) and runs the tests. If the tests stay green, the mutant **survived** — a weak check is there.

## Key ideas

- Test the tests too
- A surviving mutant is a weak spot
- Coverage is not checking
- Start with important logic
- 100% is not the goal

## Minimal example

```python
import pathlib
import subprocess
import sys

SOURCE = pathlib.Path("price.py")
MUTANTS = [(">= 100", "> 100"), (">= 100", "< 100"), ("total - ", "total + "),
           ("// 10", "// 11"), ("return total\n", "return 0\n")]

original = SOURCE.read_text()
survived = 0
try:
    for before, after in MUTANTS:
        SOURCE.write_text(original.replace(before, after, 1))
        run = subprocess.run([sys.executable, "-B", "-m", "pytest", "-q", "-x", "-p",
                              "no:cacheprovider", "test_price.py"], capture_output=True)
        status = "SURVIVED" if run.returncode == 0 else "killed"
        survived += run.returncode == 0
        print(f"{status:8} {before.strip()!r} -> {after.strip()!r}")
finally:
    SOURCE.write_text(original)  # always restore the code
print(f"score: {(len(MUTANTS) - survived) / len(MUTANTS):.0%}")
```

```text
SURVIVED '>= 100' -> '> 100'
killed   '>= 100' -> '< 100'
killed   'total -' -> 'total +'
killed   '// 10' -> '// 11'
killed   'return total' -> 'return 0'
score: 80%
```

## When you need this

- **Needed:** critical business logic, checking test quality.
- **Not worth it:** UI glue and slow integration tests.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | a mutator and a boundary |
| [2. Advanced](advanced.en.md) | Stryker.NET, mutmut, where to apply |
| [3. Expert](expert.en.md) | mutants and the score |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Next module: flaky tests](../10-flaky-and-deterministic-tests/overview.en.md)
- [CI/CD](../../../cicd/overview.en.md)
- [Property-based testing](../08-property-based-testing/overview.en.md)
- [Track glossary](../../glossary.en.md)
