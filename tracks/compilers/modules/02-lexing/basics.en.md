---
title: "Lexical analysis: basics"
lang: en
track: compilers
kind: module
doc: basics
slug: 02-lexing
part: 1
tags: [lexer, tokens, regex, finite-automata, maximal-munch, source-position, scanner]
versions: "Python 3.12+ (examples run on 3.10)"
status: draft
updated: 2026-12-09
---

# Lexical analysis: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basic** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [the compiler pipeline and interpreters](../01-pipeline-and-interpreters/overview.en.md), regular expressions · **Time:** ~1.5 h

## What a lexer does

The line `let total = price * 3.5` is a sentence to a human and a sequence of characters to a computer. The lexer groups characters into **tokens**: the keyword `let`, the name `total`, the operator `=`, the name `price`, the operator `*`, the number `3.5`. Each token is a type, the source text (the lexeme) and a position.

Why a separate stage: it is easier for the parser to work with ready-made words than with characters, and the rules for writing numbers, names and comments do not clutter the language grammar.

## Token categories

| Category | Examples | Rule |
|---|---|---|
| Number | `42`, `3.5` | digits, possibly with a dot and a fractional part |
| String | `"hello"` | quotes and everything up to the closing quote, honouring escaping |
| Identifier | `price`, `x1`, `_tmp` | a letter or `_`, then letters, digits, `_` |
| Keyword | `let`, `if`, `while` | an identifier from a fixed set |
| Operator and punctuation | `+`, `==`, `(`, `;` | one or two fixed characters |
| Not tokens | whitespace, comments | skipped |

## The rule table

The mini language's lexer is a list of pairs "token name → regular expression" joined into one expression. The matched group gives the token type. Whitespace and comments are skipped, an unknown character raises an error, and the position (line and column, both from 1) is computed on the way:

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

A run on two lines:

```python
source = 'let total = price * 3.5  # sale\nprint("done")'
for token in tokenize(source):
    print(f"{token.line}:{token.col:<3}{token.kind:8}{token.text!r}")
```

```text
1:1  KEYWORD 'let'
1:5  IDENT   'total'
1:11 OP      '='
1:13 IDENT   'price'
1:19 OP      '*'
1:21 NUMBER  '3.5'
2:1  KEYWORD 'print'
2:6  OP      '('
2:7  STRING  '"done"'
2:13 OP      ')'
2:14 EOF     ''
```

The order of the rules matters: number first, then string and so on; two-character operators (`==`, `<=`) are listed before one-character ones. The comment `# sale` and the whitespace did not end up in the result, and each token has a line and a column. Last, the lexer emits a special end-of-input token `EOF`: it spares the parser checks of the kind "are there more tokens".

## Keywords and identifiers

A keyword is lexically the same as an identifier. So there is one rule (`IDENT`), and after a match the text is checked against the set of keywords:

```python
print([(t.kind, t.text) for t in tokenize("if iffy else elsewhere while_ x1")][:-1])
```

```text
[('KEYWORD', 'if'), ('IDENT', 'iffy'), ('KEYWORD', 'else'), ('IDENT', 'elsewhere'), ('IDENT', 'while_'), ('IDENT', 'x1')]
```

`iffy` and `elsewhere` are ordinary names: the lexer reads the identifier whole (the longest match) and only then looks in the table. If it looked for the word `if` as a prefix, `iffy` would be parsed wrongly.

## Errors

A lexical error is a character or a sequence that fits no rule (an unknown character `@`, an unterminated string). A good lexer reports the position:

```python
for source in ['let x = 1 @ 2', 'print("abc', 'let y = 1\nlet z = $']:
    try:
        list(tokenize(source))
    except LexError as error:
        print(error)
```

```text
1:11: unexpected character '@'
1:7: unterminated string
2:9: unexpected character '$'
```

The message contains the line and the column, and for an unterminated string a meaningful text. For this the table has a separate rule `BADSTRING`: an opening quote without a closing one.

## Common beginner mistakes

- ❌ Splitting code on whitespace (`text.split()`) → ✅ `1+2` without spaces must also give three tokens.
- ❌ Looking for keywords as prefixes → ✅ read the name whole and check against the table.
- ❌ Not storing positions → ✅ the line and column are needed for all error messages.
- ❌ Putting short operators before long ones (`<` before `<=`) → ✅ long ones first (see the [advanced theory](advanced.en.md)).
- ❌ Trying to parse parentheses with a regular expression → ✅ nesting is the parser's job.

## Related materials

- [Module overview](overview.en.md), [advanced theory](advanced.en.md)
- [The compiler pipeline](../01-pipeline-and-interpreters/basics.en.md), [finite automata](../../../theory-of-computation/modules/06-finite-automata/overview.en.md)

## Sources

- [Crafting Interpreters: Scanning](https://craftinginterpreters.com/scanning.html)
- [Python: re — regular expressions](https://docs.python.org/3/library/re.html)
- [Python: Lexical analysis](https://docs.python.org/3/reference/lexical_analysis.html)
