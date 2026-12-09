---
title: "Lexical analysis: exercises"
lang: en
track: compilers
kind: module
doc: exercises
slug: 02-lexing
part: 4
tags: [lexer, tokens, regex, finite-automata, maximal-munch, source-position, scanner]
versions: "Python 3.12+ (examples run on 3.10)"
status: draft
updated: 2026-12-09
---

# Lexical analysis: exercises

🌐 [Русский](exercises.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basic](basics.en.md) · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Exercise 1 (🟢). Numbers with an exponent

Extend the number rule: support an exponent (`3e10`, `4.5E-3`). The expression `6e` without digits after `e` does not count as an exponent, and `7.` is the number `7` without the dot.

<details>
<summary>Hint</summary>

Add an optional group `(?:[eE][-+]?\d+)?` after the fractional part of the number pattern.
</details>

<details>
<summary>Solution</summary>

```python
import re

NUMBER = re.compile(r"\d+(?:\.\d+)?(?:[eE][-+]?\d+)?")


def numbers(text):
    return [m.group() for m in NUMBER.finditer(text)]


print(numbers("1 2.5 3e10 4.5E-3 6e 7."))
```

```text
['1', '2.5', '3e10', '4.5E-3', '6', '7']
```

From `6e` the number `6` was taken and the `e` was left "extra" (in a real lexer it would become a name); `7.` gave `7` because a dot without digits after it is not part of the number.
</details>

## Exercise 2 (🟡). Escaping in strings

Write `unescape(body)`: turns the content of a string literal (between the quotes) into a value. Support `\n`, `\t`, `\"` and `\\`; an unknown escape raises an error with a position.

<details>
<summary>Hint</summary>

Walk the characters; on seeing `\`, take the next character and look it up in the table.
</details>

<details>
<summary>Solution</summary>

```python
ESCAPES = {"n": "\n", "t": "\t", '"': '"', "\\": "\\"}


def unescape(body):
    """Turn the characters between the quotes of a string literal into its value."""
    out, i = [], 0
    while i < len(body):
        if body[i] == "\\":
            i += 1
            if i >= len(body) or body[i] not in ESCAPES:
                raise ValueError(f"bad escape at {i}")
            out.append(ESCAPES[body[i]])
        else:
            out.append(body[i])
        i += 1
    return "".join(out)


print(repr(unescape(r'a\tb\n\"c\"\\')))
try:
    unescape(r"bad \q")
except ValueError as error:
    print(error)
```

```text
'a\tb\n"c"\\'
bad escape at 5
```

The lexer keeps the token text as is, and the string value is computed in a separate step: this makes it easier to report escape errors with a position.
</details>

## Exercise 3 (🔴). Nested comments

Write `strip_block_comments(text)`: removes block comments `/* ... */` that may be nested. An unclosed comment is an error.

<details>
<summary>Hint</summary>

You need a depth counter. `/*` increases it, `*/` decreases it; characters are copied to the result only when the depth is zero.
</details>

<details>
<summary>Solution</summary>

```python
def strip_block_comments(text):
    """Remove /* ... */ comments, which may be nested. Returns the text or raises on an unclosed comment."""
    out, depth, i = [], 0, 0
    while i < len(text):
        if text.startswith("/*", i):
            depth, i = depth + 1, i + 2
        elif text.startswith("*/", i) and depth:
            depth, i = depth - 1, i + 2
        else:
            if depth == 0:
                out.append(text[i])
            i += 1
    if depth:
        raise ValueError("unclosed comment")
    return "".join(out)


print(repr(strip_block_comments("a /* x /* y */ z */ b")))
try:
    strip_block_comments("a /* never closed")
except ValueError as error:
    print(error)
```

```text
'a  b'
unclosed comment
```

The result `'a  b'` (two spaces): the comment is removed entirely together with the nested one. A regular expression could not do this: counting nesting goes beyond regular languages.
</details>

## Related materials

- [Basics](basics.en.md), [advanced theory](advanced.en.md), [expert theory](expert.en.md), [quiz](quiz.en.md)
