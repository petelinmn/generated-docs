---
title: "Property-based testing"
lang: en
track: testing
kind: module
doc: overview
slug: 08-property-based-testing
part: 2
levels: [1, 2, 3, 4]
tags: [property-based-testing, hypothesis, fscheck, shrinking]
versions: "Hypothesis 6, FsCheck 3, Python 3.15, .NET 11"
status: draft
updated: 2026-12-16
---

# Property-based testing

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Instead of separate examples you describe a **property** that holds for any input, and the library generates hundreds of cases. Having found a counterexample, it **shrinks** it to a minimal one.

## Key ideas

- Describe properties, not examples
- Shrinking gives a minimal counterexample
- Round trips and invariants
- A model for state
- Failures must be reproducible

## Minimal example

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

## When you need this

- **Needed:** parsers, codecs, algorithms, structures.
- **Little use:** plain glue without properties.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | properties and shrinking |
| [2. Advanced](advanced.en.md) | property patterns, stateful, FsCheck |
| [3. Expert](expert.en.md) | generation and filters |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Next module: mutation testing](../09-mutation-testing/overview.en.md)
- [Algorithms](../../../algorithms/overview.en.md)
- [Testing distributed systems](../../../distributed-systems/modules/16-testing-distributed-systems/overview.en.md)
- [Track glossary](../../glossary.en.md)
