---
title: "Lexical analysis"
lang: en
track: compilers
kind: module
doc: overview
slug: 02-lexing
part: 1
levels: [1, 2, 3, 4]
tags: [lexer, tokens, regex, finite-automata, maximal-munch, source-position, scanner]
versions: "Python 3.12+ (examples run on 3.10)"
status: draft
updated: 2026-12-09
---

# Lexical analysis

🌐 [Русский](overview.ru.md) · **English**

## In short

**Lexical analysis** (lexing, scanning) is the first stage of the pipeline: it reads the source text as a sequence of characters and splits it into **tokens** — numbers, names, keywords, operators, strings. Whitespace and comments are discarded, and each token remembers its **position** (line and column) for error messages. Tokens are described with **regular expressions**, and the work of a lexer corresponds to a **finite automaton** (see [finite automata](../../../theory-of-computation/modules/06-finite-automata/overview.en.md)). The lexer gives the parser a flat stream of tokens, and the parser no longer has to think about whitespace, comments and how numbers are written.

## Key ideas

- A token is a type, a text and a position; whitespace and comments do not enter the stream.
- Rules are described with regular expressions; when several rules match, the **longest match** (maximal munch) wins, and with equal length the earlier rule.
- Keywords are identifiers from a fixed set: the name is read first and then the keyword table is consulted.
- Positions (line, column) are computed in the lexer itself: they are needed for precise error messages.
- The lexer produces tokens lazily (as a generator), and the parser takes them one by one.
- Lexical errors — an unknown character, an unterminated string — are reported with a position.
- Whitespace is not always insignificant: in Python indentation produces `INDENT` and `DEDENT` tokens.

## Minimal example

A minimal lexer: one regular expression of named groups, and the group name determines the token type:

```python
import re

spec = [("NUM", r"\d+"), ("ID", r"[A-Za-z_]\w*"), ("OP", r"[-+*/=()]"), ("SKIP", r"\s+")]
pattern = re.compile("|".join(f"(?P<{name}>{regex})" for name, regex in spec))
print([(m.lastgroup, m.group()) for m in pattern.finditer("total = price * 3 + x1") if m.lastgroup != "SKIP"])
```

```text
[('ID', 'total'), ('OP', '='), ('ID', 'price'), ('OP', '*'), ('NUM', '3'), ('OP', '+'), ('ID', 'x1')]
```

Whitespace is dropped and each piece of text got a type. A full lexer with positions, keywords and errors is covered in the [basics](basics.en.md).

## When to use and when not

- ✅ Any language, format or DSL with a textual syntax: a lexer simplifies the parser and the errors.
- ✅ Syntax highlighting, formatters, linters — they need tokens and positions.
- ❌ For ready-made formats (JSON, CSV, XML) use an existing parser.
- ❌ Regular expressions fit tokens but not nested structures: parentheses are handled by the parser.

## Levels of this material

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | tokens, a rule table of regular expressions, positions, keywords, errors |
| [2. Advanced theory](advanced.en.md) | longest match, the link with automata, significant whitespace, strings and escaping, a lazy lexer |
| [3. Expert theory](expert.en.md) | reference, gotchas (rule order, Unicode, comments in strings), interview questions |
| 4. Self-check | [quiz](quiz.en.md), [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn compilers 02-lexing level 5` |
| 6. Tests | not generated yet — `/learn compilers 02-lexing level 6` |

## Related materials

- Prerequisites: [the compiler pipeline and interpreters](../01-pipeline-and-interpreters/overview.en.md)
- Next: syntactic analysis (module `03-parsing`)
- In other tracks: [finite automata and regular languages](../../../theory-of-computation/modules/06-finite-automata/overview.en.md), [text processing in Linux](../../../linux/modules/05-text-processing/overview.en.md)
