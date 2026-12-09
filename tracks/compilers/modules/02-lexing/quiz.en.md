---
title: "Lexical analysis: quiz"
lang: en
track: compilers
kind: module
doc: quiz
slug: 02-lexing
part: 4
tags: [lexer, tokens, regex, finite-automata, maximal-munch, source-position, scanner]
versions: "Python 3.12+ (examples run on 3.10)"
status: draft
updated: 2026-12-09
---

# Lexical analysis: quiz

🌐 [Русский](quiz.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basic](basics.en.md) · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · **4. Quiz**

## Setup

The code questions need the lexer from the [basics](basics.en.md):

```python
import re
from typing import NamedTuple


class Token(NamedTuple):
    kind: str
    text: str
    line: int
    col: int


class LexError(Exception):
    pass


KEYWORDS = {"let", "if", "else", "while", "print"}
TOKEN_SPEC = [                                   # the ORDER matters: the first alternative that matches wins
    ("NUMBER", r"\d+(?:\.\d+)?"),
    ("STRING", r'"(?:[^"\\\n]|\\.)*"'),
    ("BADSTRING", r'"[^"\n]*'),                  # an opening quote without a closing one
    ("IDENT", r"[A-Za-z_]\w*"),
    ("OP", r"==|!=|<=|>=|[-+*/%<>=!(){},;]"),    # two-character operators before one-character ones
    ("COMMENT", r"#[^\n]*"),
    ("NEWLINE", r"\n"),
    ("SKIP", r"[ \t\r]+"),
    ("MISMATCH", r"."),
]
MASTER = re.compile("|".join(f"(?P<{name}>{pattern})" for name, pattern in TOKEN_SPEC))


def tokenize(source):
    """Generate tokens lazily, tracking line and column (both start at 1)."""
    line, line_start = 1, 0
    for match in MASTER.finditer(source):
        kind, text = match.lastgroup, match.group()
        col = match.start() - line_start + 1
        if kind == "NEWLINE":
            line, line_start = line + 1, match.end()
            continue
        if kind in ("SKIP", "COMMENT"):
            continue                              # whitespace and comments never reach the parser
        if kind == "BADSTRING":
            raise LexError(f"{line}:{col}: unterminated string")
        if kind == "MISMATCH":
            raise LexError(f"{line}:{col}: unexpected character {text!r}")
        if kind == "IDENT" and text in KEYWORDS:
            kind = "KEYWORD"
        yield Token(kind, text, line, col)
    yield Token("EOF", "", line, len(source) - line_start + 1)
```

## 🟢 Basic

**1.** What does the parser get from the lexer?

- A. The whole source text
- B. A stream of tokens without whitespace and comments
- C. The ready value of the program
- D. Machine code

<details>
<summary>Answer</summary>

**B.** The lexer discards whitespace and comments and emits tokens with positions. See the [basics](basics.en.md).
</details>

**2.** How does the lexer decide that `iffy` is a name and not the keyword `if`?

- A. It looks for `if` as a prefix
- B. It reads the identifier whole and checks it against the keyword table
- C. It checks the length
- D. It checks nothing

<details>
<summary>Answer</summary>

**B.** A prefix search would get `iffy` wrong. See the [basics](basics.en.md).
</details>

**3.** What does the code print?

```python
tokens = list(tokenize("let x = 1\n  print(x)"))
print([(t.text, t.line, t.col) for t in tokens if t.text in ("let", "print", "x")])
```

```text
[('let', 1, 1), ('x', 1, 5), ('print', 2, 3), ('x', 2, 9)]
```

<details>
<summary>Answer</summary>

Lines and columns are counted from 1: `let` is line 1 column 1, `x` is 1:5; on the second line there are two spaces, so `print` is at column 3 and the `x` in parentheses at column 9. See the [basics](basics.en.md).
</details>

**4.** What does the code print?

```python
try:
    list(tokenize('let s = "oops\nprint(s)'))
except LexError as error:
    print(error)
```

```text
1:9: unterminated string
```

<details>
<summary>Answer</summary>

The unterminated string starts at column 9 of the first line (`let s = "oops`), and the message points to its start. See the [expert theory](expert.en.md).
</details>

**5.** Why can't `text.split()` be used instead of a lexer?

<details>
<summary>Answer</summary>

Tokens need not be separated by whitespace (`1+2`), and whitespace inside strings does not separate tokens. See the [basics](basics.en.md).
</details>

## 🟡 Advanced

**6.** What does the code print?

```python
print([t.text for t in tokenize("a>=b==c")][:-1])
```

```text
['a', '>=', 'b', '==', 'c']
```

<details>
<summary>Answer</summary>

Two-character operators are written before one-character ones, so they are read whole: `>=` and `==`. See the [advanced theory](advanced.en.md).
</details>

**7.** What happens if `<` comes before `<=` in the rule table?

- A. Nothing
- B. `<=` will never be recognised as one token
- C. The lexer crashes at startup
- D. `<` stops being recognised

<details>
<summary>Answer</summary>

**B.** A regular expression takes the first alternative that matches. See the [advanced theory](advanced.en.md).
</details>

**8.** Which statements about significant indentation are correct? (several correct)

- A. Python's lexer generates `INDENT` and `DEDENT`
- B. Indentation is always ignored
- C. For this the lexer keeps a stack of indentation levels
- D. The parser uses these tokens as block boundaries

<details>
<summary>Answer</summary>

**A, C and D.** See the [advanced theory](advanced.en.md).
</details>

**9.** Why does `#` inside a string literal not start a comment?

<details>
<summary>Answer</summary>

The `STRING` rule consumes everything between the quotes, so the `#` inside ends up in the string token. See the [advanced theory](advanced.en.md).
</details>

**10.** Which automaton accepts numbers with an optional fractional part? What does it do with `1.`?

<details>
<summary>Answer</summary>

States "start", "integer part", "after the dot", "fractional part"; the accepting ones are the integer and the fractional part. `1.` ends in the state "after the dot", which is not accepting, so the string is rejected. See the [advanced theory](advanced.en.md).
</details>

## 🔴 Expert

**11.** Can nested block comments be described by a regular expression? What is done instead?

<details>
<summary>Answer</summary>

No: nesting requires counting, which is beyond regular languages. The lexer keeps a depth counter. See the [expert theory](expert.en.md).
</details>

**12.** How are Python identifiers related to Unicode normalisation?

<details>
<summary>Answer</summary>

Identifiers are normalised (NFKC): the ligature `ﬁ` becomes `fi` and it is the same name. See the [expert theory](expert.en.md).
</details>

**13.** Why does Python's `re` engine not guarantee the longest match between alternatives?

<details>
<summary>Answer</summary>

It tries alternatives left to right and takes the first that matches, not the longest (unlike automaton-based lexers). So long operators are written first. See the [expert theory](expert.en.md).
</details>

## Related materials

- [Basics](basics.en.md), [advanced theory](advanced.en.md), [expert theory](expert.en.md), [exercises](exercises.en.md)

## Sources

- [Crafting Interpreters: Scanning](https://craftinginterpreters.com/scanning.html)
- [Python: Lexical analysis](https://docs.python.org/3/reference/lexical_analysis.html)
