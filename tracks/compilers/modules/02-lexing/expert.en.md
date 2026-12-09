---
title: "Lexical analysis: expert theory"
lang: en
track: compilers
kind: module
doc: expert
slug: 02-lexing
part: 3
tags: [lexer, tokens, regex, finite-automata, maximal-munch, source-position, scanner]
versions: "Python 3.12+ (examples run on 3.10)"
status: draft
updated: 2026-12-09
---

# Lexical analysis: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basic](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Setup

The gotcha examples use the lexer from the [basics](basics.en.md):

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

## Reference

### Python tokens (the `tokenize` module)

| Type | What it denotes |
|---|---|
| `NAME` | an identifier or keyword (the parser tells them apart) |
| `NUMBER` | a numeric literal |
| `STRING` | a whole string literal, with quotes |
| `OP` | an operator or punctuation |
| `NEWLINE` | the end of a logical line |
| `NL` | a newline that does not end a logical line (a blank line, inside brackets) |
| `COMMENT` | a comment |
| `INDENT`, `DEDENT` | an increase and decrease of indentation |
| `ENDMARKER` | the end of input |

### Regular expressions for tokens

| Token | Pattern | Note |
|---|---|---|
| Integer | `\d+` | unsigned: minus is an operator |
| Number with a fraction | `\d+(?:\.\d+)?` | `1.` and `.5` do not match |
| Exponent | `\d+(?:\.\d+)?(?:[eE][-+]?\d+)?` | see the [exercise](exercises.en.md) |
| Identifier | `[A-Za-z_]\w*` | in Python `\w` is Unicode |
| String | `"(?:[^"\\\n]\|\\.)*"` | escaping and no newline allowed |
| Unterminated string | `"[^"\n]*` | after the ordinary string, for a clear error |
| Single-line comment | `#[^\n]*` | |
| Block comment | nesting is not described by a regular expression | needs a depth counter |

### Ways to build a lexer

| Approach | Description | Pros / cons |
|---|---|---|
| A hand-written loop with `peek` | reading characters and branching | full control, more code |
| A combined regular expression | a rule table, as in the [basics](basics.en.md) | short, but order matters |
| A generator (flex, Ragel, ANTLR) | the automaton is built from a description | fast and strict, a separate tool |
| No lexer (PEG, scannerless) | characters are parsed by the parser | no stage boundary, harder errors |

## Internals

**From expressions to an automaton.** Each rule is a regular expression, matched by a nondeterministic automaton (NFA). Joining the rules gives one common NFA; it is turned into a deterministic one (DFA) by the subset construction and then minimised. A DFA reads each character exactly once, so the lexer runs in time linear in the text length ([finite automata](../../../theory-of-computation/modules/06-finite-automata/overview.en.md)).

**Longest match.** The automaton keeps reading while there is a transition, remembering the last accepting state; when there are no transitions, the lexer "backs up" to it. So `<=` is read as one token, and `<` when the next character is not `=`. If several rules end at the same position, the one written earlier wins.

**Python's `re` engine** is not a DFA but backtracking search: in an alternation `a|b` the first one that matches is taken, so the order decides, and some patterns can be very slow. For a lexer the patterns are kept simple and without nested repetitions.

**Positions.** The lexer keeps the line and column of a token's start; the end is computed from the lexeme length. For multi-line tokens (strings, block comments) newlines inside the lexeme must be accounted for.

## Gotchas

### 1. Rule order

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

A short operator before a long one makes the long one unreachable. A simple rule: two-character operators before one-character ones.

### 2. A comment inside a string and an escaped quote

```python
for source in [r'print("a # not a comment")', r'print("quote: \" inside")', '# only a comment "x"']:
    print([(t.kind, t.text) for t in tokenize(source)][:-1])
```

```text
[('KEYWORD', 'print'), ('OP', '('), ('STRING', '"a # not a comment"'), ('OP', ')')]
[('KEYWORD', 'print'), ('OP', '('), ('STRING', '"quote: \\" inside"'), ('OP', ')')]
[]
```

The string swallows the `#` inside it, and `\"` does not close the literal. If comments were searched for before strings, false "comments" would cut off the rest of a line of code.

### 3. Indentation as tokens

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

In languages with significant whitespace the lexer keeps a stack of indentations; a wrong indentation is also a lexical error.

### 4. Unicode in identifiers

```python
for name in ["naïve", "变量", "1abc", "snake_case", "kebab-case"]:
    print(f"{name!r:14} is an identifier: {name.isidentifier()}")
```

```text
'naïve'        is an identifier: True
'变量'           is an identifier: True
'1abc'         is an identifier: False
'snake_case'   is an identifier: True
'kebab-case'   is an identifier: False
```

In Python identifiers may be Unicode letters, but must not start with a digit or contain `-`. In addition identifiers are normalised (NFKC):

```python
import unicodedata

namespace = {}
exec("ﬁ = 42", namespace)                     # the identifier is the ligature "ﬁ" (U+FB01)
print(sorted(k for k in namespace if not k.startswith("__")))
print(namespace["fi"], unicodedata.normalize("NFKC", "ﬁ") == "fi")
```

```text
['fi']
42 True
```

The ligature `ﬁ` becomes the ordinary `fi`, so two names that look different can turn out to be one. For languages with Unicode you must decide which characters are allowed in names and whether they are normalised.

### 5. Line endings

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

The `\r` in `\r\n` must be treated as whitespace (or the pair `\r\n` as one newline), otherwise positions in Windows files will be wrong.

### 6. An unterminated string and the error position

```python
try:
    list(tokenize('let s = "oops\nprint(s)'))
except LexError as error:
    print(error)
```

```text
1:9: unterminated string
```

The error points to the **start** of the string (column 9), not to the place where the lexer realised the string was not closed. This is more convenient for the programmer: this is the quote to start looking from.

## Trade-offs and alternatives

- **One pattern for everything** is compact, but becomes hard to read as rules grow; a hand-written loop is longer but allows special cases (nested comments, significant indentation).
- **A lexer that computes values itself** (a number, a string with escapes) is convenient for the parser but mixes responsibilities; more often the lexeme stays text and the value is computed later.
- **Context-dependent tokens** (for example, `>>` as a shift or as two closings of the generic type `List<List<int>>`) force the parser to drive the lexer; in such languages tokens are produced on the parser's request.
- **Error tokens** (`ERROR`) allow parsing to continue and show several errors instead of stopping at the first.

## Interview questions

<details>
<summary>1. What is a token and how does it differ from a lexeme?</summary>

A lexeme is a concrete string from the text (`3.5`), a token is its category together with attributes (type `NUMBER`, text, position).
</details>

<details>
<summary>2. Why a separate lexical analysis instead of parsing by characters?</summary>

It is easier for the parser to work with words; rules for numbers, names, whitespace and comments are moved out of the grammar; positions are computed in one place; the lexer runs in linear time.
</details>

<details>
<summary>3. What is maximal munch?</summary>

Out of several possible tokens the longest is chosen: `<=` rather than `<`, `iffy` rather than the keyword `if`.
</details>

<details>
<summary>4. (Trick) Why is there no `<=` in `re.findall(r"<|=|<=", "a <= b")`?</summary>

Python regular expressions take the first alternative that matches, not the longest. The short `<` fires first and `<=` is unreachable. Long alternatives are written first.
</details>

<details>
<summary>5. How do you tell a keyword from an identifier?</summary>

Read the identifier whole and check it against the set of keywords. So `iffy` stays a name.
</details>

<details>
<summary>6. How does a lexer determine the line and column number?</summary>

It keeps the current line number and the offset of its start; at each newline the number grows and the offset is updated. A token's column is the token's offset minus the line-start offset plus 1.
</details>

<details>
<summary>7. Which regular expressions describe an integer and a number with a fractional part?</summary>

`\d+` and `\d+(?:\.\d+)?`. The sign `-` is a separate operator that the parser turns into a unary minus.
</details>

<details>
<summary>8. What role does an automaton play in a lexer?</summary>

A regular expression is turned into a finite automaton that reads characters one at a time and accepts a token in an accepting state; the lexer chooses the longest match.
</details>

<details>
<summary>9. (Trick) Can nested comments `/* /* */ */` be described by one regular expression?</summary>

No: nesting requires counting depth, which goes beyond regular languages. The lexer keeps a counter.
</details>

<details>
<summary>10. How are blocks implemented in Python and what does it mean for the lexer?</summary>

Indentation is significant: the lexer generates `INDENT` and `DEDENT` tokens using a stack of indentation levels.
</details>

<details>
<summary>11. How does a lexer report errors?</summary>

It raises an exception or emits an `ERROR` token with a line, a column and a description ("unknown character", "unterminated string"); for clarity separate rules are added for typical mistakes.
</details>

<details>
<summary>12. Why are lexers made lazy (a generator)?</summary>

The parser takes tokens as needed; there is no need to keep the whole list, errors are reported at once, and memory stays constant for large files.
</details>

<details>
<summary>13. Why is `>>` in `List<List<int>>` a problem for a lexer?</summary>

By the maximal munch rule `>>` is read as one shift token, although here it is two closing angle brackets. Languages solve this with a parser rule (splitting the token) or a context-dependent lexer.
</details>

<details>
<summary>14. Why is an EOF token needed?</summary>

It spares the parser end-of-stream checks and allows reporting an "unexpected end" error with a position.
</details>

## Cheat sheet

- A token = type + lexeme + position; whitespace and comments are discarded.
- Rules are regular expressions; the longest match wins, with equal length the earlier rule.
- In `re` the order of alternatives matters: long operators before short ones.
- A keyword = an identifier from a table.
- An unterminated string is a separate rule with the start position.
- Significant indentation → `INDENT`/`DEDENT`; nested comments → a counter.
- The lexer is lazy and ends with an `EOF` token.

## Related materials

- [Basics](basics.en.md), [advanced theory](advanced.en.md), [quiz](quiz.en.md), [exercises](exercises.en.md)
- [Finite automata](../../../theory-of-computation/modules/06-finite-automata/overview.en.md), [the compiler pipeline](../01-pipeline-and-interpreters/expert.en.md)

## Sources

- [Python: Lexical analysis](https://docs.python.org/3/reference/lexical_analysis.html)
- [Python: tokenize](https://docs.python.org/3/library/tokenize.html)
- [Python: re — order of alternatives](https://docs.python.org/3/library/re.html)
- [Python: PEP 3131 — Unicode identifiers](https://peps.python.org/pep-3131/)
- [Crafting Interpreters: Scanning](https://craftinginterpreters.com/scanning.html)
