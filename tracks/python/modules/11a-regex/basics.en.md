---
title: "Regular expressions: basics"
lang: en
track: python
kind: module
doc: basics
slug: 11a-regex
part: 1
tags: [python, regex, text-processing]
versions: "Python 3.13"
status: draft
updated: 2026-12-29
---

# Regular expressions: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** strings from [data types](../02-types-and-data-structures/basics.en.md) · **Time:** ~1.5 h

## What this module is about

The store's log has lines like `ORDER A-1042 total=7.50 EUR`. The numbers and totals must be pulled out. String methods cope while the format is rigid; beyond that a pattern is needed. By the end you can search, extract, replace and split text with the `re` module.

## Preparation

The standard library only. The examples run as ordinary files: `python app.py`.

## The model: a stencil

A pattern is a stencil that the engine applies to the string position by position. Where all the holes match, it is found.

```mermaid
flowchart LR
  P["pattern"] --> C["compiled object"]
  C --> S["scan the string left to right"]
  S -->|match| M["Match: text, groups, span"]
  S -->|nothing| N["None"]
```

## The alphabet

| Notation | Meaning |
|---|---|
| `.` | any character except a newline |
| `\d`, `\w`, `\s` | digit, letter-digit-`_`, whitespace |
| `[A-Z]`, `[^,]` | one of the set, any except |
| `+`, `*`, `?`, `{2,4}` | how many times to repeat the previous |
| `^`, `$`, `\b` | start, end, word boundary |
| `( )`, `(?: )`, `a\|b` | group, non-capturing group, "or" |

## Extraction

```python
import re

line = "2026-12-29 ORDER A-1042 total=7.50 EUR; ORDER B-7 total=12 EUR"
pattern = re.compile(r"ORDER (?P<id>[A-Z]-\d+) total=(?P<total>\d+(?:\.\d+)?)")
for m in pattern.finditer(line):
    print(m["id"], m["total"], m.span())
print(pattern.findall(line))
```

```text
A-1042 7.50 (11, 34)
B-7 12 (40, 58)
[('A-1042', '7.50'), ('B-7', '12')]
```

Walkthrough: `(?P<id>…)` names a group; `(?:\.\d+)?` is an optional fraction without a separate group. `finditer` returns `Match` objects with positions, `findall` only strings or tuples of groups.

## Three ways to check

```python
print(re.match(r"\d+", "id 42"), re.search(r"\d+", "id 42").group(), re.fullmatch(r"\d+", "42a"))
```

```text
None 42 None
```

`match` looks only from the start, `search` the whole string, `fullmatch` requires a complete match. Check the result for `None` before calling `.group()`.

## Replacing and splitting

```python
print(re.sub(r"(\d{4})-(\d{2})-(\d{2})", r"\3.\2.\1", "2026-12-29"))
print(re.split(r"[;,]\s*", "tea, coffee;cocoa"))
print(re.split(r"([;,])", "a,b;c"))
```

```text
29.12.2026
['tea', 'coffee', 'cocoa']
['a', ',', 'b', ';', 'c']
```

`\1` in a replacement refers to a group. A group in a `split` pattern keeps the separators in the result.

## When to use

| Task | Better |
|---|---|
| a string starts with a prefix | `str.startswith` |
| split on a single comma | `str.split` |
| find numbers in free text | `re` |
| read CSV, JSON, HTML | `csv`, `json`, an HTML parser |

## Try it yourself

<details>
<summary>Remove the <code>r</code> before a pattern with <code>\b</code>.</summary>

In an ordinary string `"\b"` is the backspace character, not a word boundary: there will be no matches.

</details>

<details>
<summary>Replace <code>(?:\.\d+)?</code> with <code>(\.\d+)?</code>.</summary>

`findall` starts returning triples: one more capturing group appeared.

</details>

## Beginner mistakes

- ❌ `re.match` instead of `search` → ✅ remember `match` is from the start only.
- ❌ `.` instead of `\.` → ✅ escape it.
- ❌ `m.group()` without a `None` check.

## Summary

- Raw string, compilation, groups.
- Choose `search`, `match` or `fullmatch` deliberately.
- Parsers beat regexes for nested formats.

**Next:** greediness, flags and catastrophic backtracking — in [advanced theory](advanced.en.md).

## Related materials

- [Files and I/O](../11-files-and-io/basics.en.md)

## Sources

- [re — Regular expression operations](https://docs.python.org/3/library/re.html)
- [Regular Expression HOWTO](https://docs.python.org/3/howto/regex.html)
