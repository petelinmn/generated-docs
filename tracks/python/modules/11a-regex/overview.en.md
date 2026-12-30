---
title: "Regular expressions"
lang: en
track: python
kind: module
doc: overview
slug: 11a-regex
part: 1
levels: [1, 2, 3, 4]
tags: [python, regex, text-processing]
versions: "Python 3.13"
status: draft
updated: 2026-12-29
---

# Regular expressions

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A regular expression is a text template: "two letters, a hyphen, digits". The standard library module `re` finds such fragments, extracts their parts, replaces and splits strings. It is handy for a simple format inside free text and poorly suited to nested structures like HTML or JSON.

## Key ideas

- Patterns are written as raw strings: `r"\d+"`.
- `search` looks anywhere, `match` from the start, `fullmatch` the whole string.
- Groups extract parts of a match; named ones are read by name.
- Quantifiers are greedy by default.
- Nested quantifiers can slow a search exponentially.
- Structured formats have parsers.

## Minimal example

```python
import re

m = re.search(r"ORDER (?P<id>[A-Z]-\d+)", "new ORDER A-1042 received")
print(m["id"])  # A-1042
```

## When to use and when not

- ✅ Logs, numbers, codes, a simple format check.
- ❌ HTML, XML, JSON, CSV — use `html.parser`, `json`, `csv`.
- ❌ Where `str.split`, `startswith`, `in` are enough.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | the `re` module, groups, search and replace |
| [2. Advanced](advanced.en.md) | greediness, flags, debugging, performance |
| [3. Expert](expert.en.md) | syntax reference and gotchas |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn python 11a-regex level 5` |
| 6. Tests | not generated yet — `/learn python 11a-regex level 6` |

## Related materials

- Prerequisites: [02 · Types and data structures](../02-types-and-data-structures/overview.en.md), [11 · Files and I/O](../11-files-and-io/overview.en.md)
- In other tracks: [JavaScript: strings, numbers, dates, regex](../../../javascript/modules/08-strings-numbers-dates-regex/overview.en.md), [finite automata](../../../theory-of-computation/modules/06-finite-automata/overview.en.md)
