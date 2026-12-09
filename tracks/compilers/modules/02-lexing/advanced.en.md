---
title: "Lexical analysis: advanced theory"
lang: en
track: compilers
kind: module
doc: advanced
slug: 02-lexing
part: 2
tags: [lexer, tokens, regex, finite-automata, maximal-munch, source-position, scanner]
versions: "Python 3.12+ (examples run on 3.10)"
status: draft
updated: 2026-12-09
---

# Lexical analysis: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basic](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Setup

The examples use `tokenize` and `LexError` from the [basics](basics.en.md):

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

## Longest match

If several rules fit at a position, the lexer picks the **longest** (maximal munch): in `a <= b` the operator is `<=`, not `<` and `=`. In a regular expression with `|` alternation Python's engine takes the **first alternative that matches**, not the longest, so the order of writing matters:

```python
import re

text = "a <= b"
good = re.findall(r"<=|<|=|\w+", text)          # the longest operator first
bad = re.findall(r"<|=|<=|\w+", text)           # a shorter alternative first: "<=" can never match
print(good)
print(bad)
```

```text
['a', '<=', 'b']
['a', '<', '=', 'b']
```

If the short alternative `<` comes before `<=`, the long one never fires, and `a <= b` is split into `<` and `=`. That is why two-character operators are written first. Automaton-based lexers (flex and others) choose the longest match themselves, and there the order matters only for equal length.

The sequence `a>=b==c` is parsed correctly thanks to this order:

```python
print([t.text for t in tokenize("a>=b==c")][:-1])
```

```text
['a', '>=', 'b', '==', 'c']
```

## Automata

A regular expression for a token corresponds to a **finite automaton**: it reads characters one at a time, moves between states and "accepts" a string if it stops in an accepting state. A number with an optional fractional part is an automaton of four states:

```python
# A hand-written DFA for numbers: digits, optionally '.' followed by at least one digit
TRANSITIONS = {
    ("start", "digit"): "int",
    ("int", "digit"): "int",
    ("int", "dot"): "dot",
    ("dot", "digit"): "frac",
    ("frac", "digit"): "frac",
}
ACCEPTING = {"int", "frac"}


def classify(ch):
    return "digit" if ch.isdigit() else "dot" if ch == "." else "other"


def accepts(text):
    state = "start"
    for ch in text:
        state = TRANSITIONS.get((state, classify(ch)))
        if state is None:                          # no transition: the automaton rejects
            return False
    return state in ACCEPTING


for sample in ["123", "12.5", "1.", ".5", "1.2.3", ""]:
    print(repr(sample), accepts(sample))
```

```text
'123' True
'12.5' True
'1.' False
'.5' False
'1.2.3' False
'' False
```

`1.` and `.5` are not accepted: at least one digit is needed after the dot, and a number cannot start with a dot. The transition table can be generated from regular expressions automatically (this is how flex and similar generators work); the link between regular expressions and automata is covered in [finite automata](../../../theory-of-computation/modules/06-finite-automata/overview.en.md).

## Strings and comments

A string literal cannot be parsed "head on": inside a string the character `#` does not start a comment, and `\"` does not close the string:

```python
for source in [r'print("a # not a comment")', r'print("quote: \" inside")', '# only a comment "x"']:
    print([(t.kind, t.text) for t in tokenize(source)][:-1])
```

```text
[('KEYWORD', 'print'), ('OP', '('), ('STRING', '"a # not a comment"'), ('OP', ')')]
[('KEYWORD', 'print'), ('OP', '('), ('STRING', '"quote: \\" inside"'), ('OP', ')')]
[]
```

The `STRING` rule reads a quote, then any characters except a quote, a backslash and a newline, or a pair "backslash + any character". The lexer keeps the string content as is, and the value (with `\n`, `\t` converted) is computed later (the [exercise](exercises.en.md)).

## Significant whitespace

In Python indentation is part of the syntax: the lexer inserts `INDENT` and `DEDENT` tokens when the indentation level changes. The `tokenize` module shows this:

```python
import io
import tokenize as py_tokenize

source = "if x:\n    y = 1\nz = 2\n"
names = [py_tokenize.tok_name[t.type] for t in py_tokenize.generate_tokens(io.StringIO(source).readline)]
print(names)
```

```text
['NAME', 'NAME', 'OP', 'NEWLINE', 'INDENT', 'NAME', 'OP', 'NUMBER', 'NEWLINE', 'DEDENT', 'NAME', 'OP', 'NUMBER', 'NEWLINE', 'ENDMARKER']
```

The nested block is surrounded by a pair `INDENT`/`DEDENT`, and the parser uses them as block brackets. To implement it, the lexer keeps a stack of indentation levels.

## Positions and newlines

The position is computed as an offset from the start of the current line; at `\n` the line number grows and the line start moves. The character `\r` (in Windows `\r\n` endings) is treated as whitespace, so the numbers do not go astray:

```python
unix = 'let a = 1\nlet b = @'
windows = 'let a = 1\r\nlet b = @'
for source in (unix, windows):
    try:
        list(tokenize(source))
    except LexError as error:
        print(error)
```

```text
2:9: unexpected character '@'
2:9: unexpected character '@'
```

Columns are better counted in characters (or code points) rather than bytes; the decision about tabs (one column or up to the next tab stop) should be fixed.

## Best practices

- Describe tokens with a table "name → regular expression" and join them into one expression.
- Put long alternatives before short ones and cover special cases with separate rules (`BADSTRING`).
- Produce tokens lazily (as a generator) and end the stream with an `EOF` token.
- Keep the start position of a token (and often its end).
- Do not compute values too early: the lexer returns the lexeme, and conversion to a number or string is done later.
- Test with a table "input string → list of tokens" and errors separately.

## Common mistakes

- ❌ Random rule order → ✅ long operators and special cases first.
- ❌ The lexer fails on the first unclear character without a position → ✅ a message with line and column.
- ❌ Comments inside strings are treated as comments → ✅ string and comment are different rules with a clear order.
- ❌ Assuming whitespace is always insignificant → ✅ account for languages with indentation.

## Comparison with other technologies

- **Lexer generators** (flex, ANTLR, Ragel) build an automaton from a description; a hand-written lexer is easier to debug and more flexible for special cases.
- **Lexer and parser in one** (PEG and "scannerless" parsers) do without a separate stage but lose the simplicity of tokens.
- **Ready-made libraries**: Python has `tokenize` for Python itself, `shlex` for shells, `re.Scanner` (undocumented).

## Related materials

- [Basics](basics.en.md), [expert theory](expert.en.md)
- [The compiler pipeline](../01-pipeline-and-interpreters/advanced.en.md), [finite automata](../../../theory-of-computation/modules/06-finite-automata/overview.en.md)

## Sources

- [Python: tokenize](https://docs.python.org/3/library/tokenize.html)
- [Python: Lexical analysis (indentation)](https://docs.python.org/3/reference/lexical_analysis.html#indentation)
- [Python re: order of alternatives](https://docs.python.org/3/library/re.html#regular-expression-syntax)
- [Crafting Interpreters: Scanning](https://craftinginterpreters.com/scanning.html)
- [flex manual](https://westes.github.io/flex/manual/)
