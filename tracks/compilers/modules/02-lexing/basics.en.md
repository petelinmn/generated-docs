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
updated: 2026-12-24
---

# Lexical analysis: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basic** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [the compiler pipeline and interpreters](../01-pipeline-and-interpreters/overview.en.md), regular expressions · **Time:** ~1.5 h

## What this module is about

[Module 01](../01-pipeline-and-interpreters/basics.en.md) showed the pipeline whose first stage is the lexer. Here it is examined in detail: regular expressions are the prerequisite. By the end of the module the reader can:

- explain what a token is and which categories of tokens exist;
- write lexer rules as a table of regular expressions and understand the role of rule order;
- distinguish keywords from identifiers and skip comments;
- report lexical errors with a position.

## The model: splitting into words

A **lexer** (scanner) turns a stream of characters into a stream of **tokens**: words of the language with a type, a text (the **lexeme**) and a position. The analogy is reading a sentence by words, not by letters: “let total = price” is at once seen as “keyword, name, equals sign, name”. The lexer exists so that the parser works with ready-made words and does not care about whitespace, comments and number notation. The lexer rules are regular expressions for each kind of token: number, string, identifier, operator. Of several rules that fit at a given place, the **longest match** wins (maximal munch): `>=` is one token, not `>` and `=`. To keep the lexer from losing characters, a rule “any other character” that reports an error is added at the end of the list.

```mermaid
flowchart LR
  T["let total = price * 3.5  # sale"] --> L["lexer"]
  L --> K["KEYWORD let"]
  L --> I["IDENT total"]
  L --> O["OP ="]
  L --> N["NUMBER 3.5"]
```

## Preparation

Python 3.12 or newer is needed (before 3.12 `tokenize` reports an unterminated string differently); the example runs with `python app.py` and needs no libraries.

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

## A scenario: finding TODOs in comments and rule order

A practical task: find all `TODO` marks in a source file, but only in comments. A text search also finds a string literal. The lexer of the Python standard library (`tokenize`) tells comments from strings by token type. Then it is shown why, when writing rules by hand, the order of alternatives decides the outcome: “longest match” for `>=`.

`app.py`:

```python
import io
import re
import tokenize

SOURCE = '''\
def check(x):
    # TODO: validate x
    message = "TODO: this is text, not a comment"
    if x >= 10:  # TODO tune the limit
        return message
    return x <= 3
'''

# 1. A plain text search cannot tell comments from string contents
naive = [i for i, line in enumerate(SOURCE.splitlines(), 1) if "TODO" in line]
print("naive grep lines:", naive)

# 2. A lexer sees token kinds: only COMMENT tokens count
tokens = list(tokenize.generate_tokens(io.StringIO(SOURCE).readline))
todos = [(t.start[0], t.string) for t in tokens if t.type == tokenize.COMMENT and "TODO" in t.string]
print("comment TODOs:", todos)

# 3. Longest match: >= and <= are single tokens
ops = [t.string for t in tokens if t.type == tokenize.OP]
print("operators:", ops)

# 4. A tiny lexer by hand: the order of alternatives decides the result
SPEC = r"(?P<NUM>\d+)|(?P<OP>>=|<=|==|[<>=+*])|(?P<SKIP>\s+)"
def lex(text, spec):
    return [(m.lastgroup, m.group()) for m in re.finditer(spec, text) if m.lastgroup != "SKIP"]

print("longest first:", lex("a>=1".replace("a", "7"), SPEC))
WRONG = r"(?P<NUM>\d+)|(?P<OP>[<>=+*]|>=|<=|==)|(?P<SKIP>\s+)"
print("short first:  ", lex("7>=1", WRONG))

# 5. Errors carry a position: the lexer knows line and column
try:
    list(tokenize.generate_tokens(io.StringIO('x = "unterminated\n').readline))
except tokenize.TokenError as error:
    print("TokenError:", error.args[0])
except SyntaxError as error:
    print("SyntaxError:", error.msg, error.args[1][1:3])
```

```text
naive grep lines: [2, 3, 4]
comment TODOs: [(2, '# TODO: validate x'), (4, '# TODO tune the limit')]
operators: ['(', ')', ':', '=', '>=', ':', '<=']
longest first: [('NUM', '7'), ('OP', '>='), ('NUM', '1')]
short first:   [('NUM', '7'), ('OP', '>'), ('OP', '='), ('NUM', '1')]
TokenError: unterminated string literal (detected at line 1)
```

### Walkthrough

- The substring search for `TODO` found lines 2, 3 and 4, but line 3 is the value of the string `"TODO: this is text, not a comment"`, not a comment. Without knowing the structure of the text a comment cannot be told from a literal.
- The lexer produces tokens with types, so the condition `t.type == tokenize.COMMENT` selects exactly the two real comments: `(2, '# TODO: validate x')` and `(4, '# TODO tune the limit')`. The lexer knows that the string closed and ordinary text continued after it, not a comment. Syntax highlighting, linters and formatters rely on this.
- The operators `>=` and `<=` are produced as single tokens: the lexer takes the longest match (maximal munch).
- In your own rule table the order of alternatives determines the result: when `>=` comes before `>`, one token `('OP', '>=')` is obtained. If `[<>=+*]` is put first the regular expression takes `>` and then `=`: two tokens instead of one, and the parser will see a wrong program although the lexer reports no error.
- An unterminated string leads to a `TokenError` with a position: the lexer knows the line where the error was detected. A good message about a lexical error starts with a position.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| syntax highlighting, searching by code structure | a lexer (tokens with types) | substring search or `grep` |
| a language with whitespace blocks, complex strings | a hand-written lexer | one regular expression |
| a simple format (INI, logs) | regular expressions line by line | a full lexer: excessive |
| a language with nesting (brackets, tags) | a lexer + a parser | regular expressions: nesting is beyond them |
| error messages with a position | tokens with line and column | recomputing the position for every error |
| an industrial language | a lexer generator (flex, re2c) or the standard `tokenize` | your own lexer from scratch |

Comparison with analogues: A lexer is built on the same regular languages as [finite automata](../../../theory-of-computation/modules/06-finite-automata/overview.en.md): the rule table is compiled into an automaton that reads characters in one pass. In [JavaScript](../../../javascript/modules/08-strings-numbers-dates-regex/overview.en.md) and [Python](../../../python/overview.en.md) `re` is enough for small tasks, but industrial compilers write lexers by hand for speed and precise messages. Parsers without a separate lexer (PEG parsers, combinators) work directly on characters: simpler for small languages but harder for context-dependent tokens.

## Try it yourself

1. Put the line `x = "a" # not a TODO` into `SOURCE`. Will the lexer search find `TODO`?
2. Call `lex("7 @ 1", SPEC)`. What is returned and what does it mean for a lexer without a rule for “any character”?
3. Add the rule `(?P<MISMATCH>.)` to the end of `SPEC` and repeat. What changes?

<details>
<summary>Answers</summary>

1. Yes, but only in a real comment: the words `# not a TODO` lie after the closed string and form a `COMMENT` token, so the search returns this comment. The literal `"a"` is untouched. The lexer search catches all comments, not only those of the form `# TODO: …`.
2. `[('NUM', '7'), ('NUM', '1')]` is returned: the character `@` is skipped silently because `finditer` quietly jumps over unmatched characters. A lexer without a rule for “any other character” loses input and does not notice the error.
3. The result is `[('NUM', '7'), ('MISMATCH', '@'), ('NUM', '1')]`: the character turns into a `MISMATCH` token, and the lexer can report an error with a position. The “any character” rule is always put last.

</details>

## Summary

- A lexer turns characters into tokens with a type, a lexeme and a position; the parser works only with tokens.
- Lexer rules are regular expressions; when several match, the longest wins, and in a tie the first in the list.
- Keywords are recognised as identifiers and then checked against a table; whitespace and comments are skipped.
- The “any other character” rule is needed so as not to lose input and to report a lexical error with a position.
- A lexer tells a comment from a string, which a text search cannot.

**Next:** how a program tree is assembled from tokens is in [module 03](../03-parsing/basics.en.md).

## Related materials

- [Module overview](overview.en.md), [advanced theory](advanced.en.md)
- [The compiler pipeline](../01-pipeline-and-interpreters/basics.en.md), [finite automata](../../../theory-of-computation/modules/06-finite-automata/overview.en.md)

## Sources

- [Crafting Interpreters: Scanning](https://craftinginterpreters.com/scanning.html)
- [Python: re — regular expressions](https://docs.python.org/3/library/re.html)
- [Python: Lexical analysis](https://docs.python.org/3/reference/lexical_analysis.html)
