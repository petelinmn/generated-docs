---
title: "Property-based testing: basics"
lang: en
track: testing
kind: module
doc: basics
slug: 08-property-based-testing
part: 2
tags: [property-based-testing, hypothesis, fscheck, shrinking]
versions: "Hypothesis 6, FsCheck 3, Python 3.15, .NET 11"
status: draft
updated: 2026-12-16
---

# Property-based testing: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Test design](../05-test-design/overview.en.md) · **Time:** ~3 h

The module is about properties, generators and counterexample shrinking in Hypothesis and FsCheck. The output is copied from a run: Hypothesis 6 on Python 3.15, FsCheck 3 on .NET 11. For repeatability the randomness is fixed (`derandomize=True`).

## A property instead of an example

`rle.py` — run-length encoding:

```python
def encode(text: str) -> list[tuple[str, int]]:
    result: list[tuple[str, int]] = []
    for char in text:
        if result and result[-1][0] == char:
            result[-1] = (char, result[-1][1] + 1)
        else:
            result.append((char, 1))
    return result


def decode(pairs: list[tuple[str, int]]) -> str:
    return "".join(char * count for char, count in pairs)
```

```python
from hypothesis import given, settings, strategies as st

from rle import decode, encode


@settings(derandomize=True, database=None)  # repeatable runs for the docs
@given(st.text())
def test_decode_reverses_encode(text):
    assert decode(encode(text)) == text


@settings(derandomize=True, database=None)
@given(st.text(alphabet="ab"))
def test_neighbours_differ(text):
    pairs = encode(text)
    assert all(a[0] != b[0] for a, b in zip(pairs, pairs[1:]))
```

```text
..                                                                       [100%]
2 passed in 1.80s
```

By default Hypothesis tries 100 cases per test, including the empty string and unusual characters.

## A counterexample and shrinking

```python
from hypothesis import given, settings, strategies as st


def total(numbers):
    return sum(n for n in numbers if n > -100)  # bug: drops large negatives


@settings(derandomize=True, database=None)
@given(st.lists(st.integers()))
def test_total_matches_sum(numbers):
    assert total(numbers) == sum(numbers)
```

```text
F                                                                        [100%]
================================== FAILURES ===================================
___________________________ test_total_matches_sum ____________________________
test_shrink.py:9: in test_total_matches_sum
    @given(st.lists(st.integers()))
                   ^^^
test_shrink.py:11: in test_total_matches_sum
    assert total(numbers) == sum(numbers)
E   assert 0 == -100
E    +  where 0 = total([-100])
E    +  and   -100 = sum([-100])
E   Failing test case: test_total_matches_sum(
E       numbers=[-100],
E   )
=========================== short test summary info ===========================
FAILED test_shrink.py::test_total_matches_sum - assert 0 == -100
1 failed in 0.76s
```

Of all failing lists the simplest is shown: one element at the edge of the bug.

## What to remember

- Describe properties, not examples
- Shrinking gives a minimal counterexample
- Round trips and invariants
- A model for state
- Failures must be reproducible

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [Hypothesis documentation](https://hypothesis.readthedocs.io/en/latest/)
- [FsCheck documentation](https://fscheck.github.io/FsCheck/)
