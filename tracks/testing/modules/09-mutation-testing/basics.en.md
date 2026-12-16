---
title: "Mutation testing: basics"
lang: en
track: testing
kind: module
doc: basics
slug: 09-mutation-testing
part: 2
tags: [mutation-testing, stryker, mutmut, code-coverage, test-quality]
versions: "Python 3.15, pytest 9, Stryker.NET 5.2, mutmut 3"
status: draft
updated: 2026-12-16
---

# Mutation testing: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Test design](../05-test-design/overview.en.md) · **Time:** ~2 h

The module is about how to test the tests themselves. The output is copied from a run: the teaching mutator on Python 3.15 and Stryker.NET 5.2 on .NET SDK 11 (a `net10.0` project). mutmut was not run.

## Code and two tests

`price.py`:

```python
def price(total: int) -> int:
    if total >= 100:
        return total - total // 10
    return total
```

```python
from price import price


def test_big_order_gets_a_discount():
    assert price(200) == 180


def test_small_order_does_not():
    assert price(50) == 50
```

Line coverage is 100%. Let us see what the tests notice.

## A mutator in 20 lines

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

The mutant `>=` → `>` survived: the boundary 100 is not checked.

## Adding a boundary test

`test_boundary.py`:

```python
from price import price


def test_discount_starts_at_exactly_100():
    assert price(100) == 90
```

```python
import pathlib

text = pathlib.Path("mutate.py").read_text()
exec(compile(text.replace('"test_price.py"', '"test_price.py", "test_boundary.py"'), "mutate", "exec"))
```

```text
killed   '>= 100' -> '> 100'
killed   '>= 100' -> '< 100'
killed   'total -' -> 'total +'
killed   '// 10' -> '// 11'
killed   'return total' -> 'return 0'
score: 100%
```

## What to remember

- Test the tests too
- A surviving mutant is a weak spot
- Coverage is not checking
- Start with important logic
- 100% is not the goal

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [Stryker.NET: Introduction](https://stryker-mutator.io/docs/stryker-net/introduction/)
- [Stryker: Mutant states and metrics](https://stryker-mutator.io/docs/mutation-testing-elements/mutant-states-and-metrics/)
- [mutmut documentation](https://mutmut.readthedocs.io/en/latest/)
