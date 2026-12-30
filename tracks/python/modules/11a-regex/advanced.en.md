---
title: "Regular expressions: advanced"
lang: en
track: python
kind: module
doc: advanced
slug: 11a-regex
part: 1
tags: [python, regex, text-processing]
versions: "Python 3.13"
status: draft
updated: 2026-12-29
---

# Regular expressions: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Greediness

```python
print(re.findall(r"<.+>", "<a><b>"))
print(re.findall(r"<.+?>", "<a><b>"))
```

```text
['<a><b>']
['<a>', '<b>']
```

`+` takes as much as possible, `+?` as little as possible. Narrowing the set is often more reliable: `<[^>]+>`.

## Flags

| Flag | What it changes |
|---|---|
| `re.IGNORECASE` | case does not matter |
| `re.MULTILINE` | `^` and `$` are the bounds of every line |
| `re.DOTALL` | `.` matches a newline too |
| `re.VERBOSE` | spaces and comments inside the pattern |
| `re.ASCII` | `\d`, `\w`, `\s` are ASCII only |

```python
pattern = re.compile(r"""
    (?P<user>[\w.+-]+)   # local part
    @ (?P<host>[\w-]+(?:\.[\w-]+)+)
""", re.VERBOSE)
print(pattern.search("write to ann.lee@tea.example.com!").groupdict())
```

```text
{'user': 'ann.lee', 'host': 'tea.example.com'}
```

## Replacement with a function

```python
print(re.sub(r"\d+", lambda m: str(int(m.group()) * 2), "2 teas, 10 cups"))
```

```text
4 teas, 20 cups
```

## Catastrophic backtracking

```python
import re, time

for n in (18, 20, 22):
    text = "a" * n + "!"
    start = time.perf_counter()
    re.match(r"(a+)+$", text)
    print(n, f"{time.perf_counter() - start:.3f}s")
```

```text
18 0.036s
20 0.147s
22 0.608s
```

Every two characters quadruple the time: the engine tries every way to split the `a`s between the inner and outer `+`. The time depends on the machine, the growth does not. On user input this is a denial of service (ReDoS).

Protection: do not nest quantifiers and do not make alternatives overlap; limit input length; use possessive quantifiers and atomic groups (Python 3.11+):

```python
print(re.search(r"(?>a+)a", "aaaa"), re.search(r"a++a", "aaaa"), re.search(r"a+a", "aaaa").group())
```

```text
None None aaaa
```

They never give back what they took: this speeds up failure but changes the meaning of the pattern.

## Best practices

- Compile a pattern used repeatedly and give it a name.
- Write complex patterns with `VERBOSE`.
- Validate input with `fullmatch`.
- Insert foreign text into a pattern only through `re.escape`.

## Common mistakes

- ❌ `^\d+$` for validation → ✅ `fullmatch`: `$` also matches before a final `\n`.
- ❌ `\d` for "digits 0–9" → ✅ `[0-9]` or `re.ASCII`.
- ❌ A regex for "any email" → ✅ a simple check and a confirmation letter.

## Comparison with other tracks

The syntax is close to [JavaScript](../../../javascript/modules/08-strings-numbers-dates-regex/overview.en.md), but named groups there are written `(?<name>…)`.

## Related materials

- [Finite automata](../../../theory-of-computation/modules/06-finite-automata/overview.en.md)

## Sources

- [re: syntax](https://docs.python.org/3/library/re.html#regular-expression-syntax)
- [OWASP: ReDoS](https://owasp.org/www-community/attacks/Regular_expression_Denial_of_Service_-_ReDoS)
