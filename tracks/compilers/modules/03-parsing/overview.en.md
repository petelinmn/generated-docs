---
title: "Parsing"
lang: en
track: compilers
kind: module
doc: overview
slug: 03-parsing
part: 1
levels: [1, 2, 3, 4]
tags: [parser, grammar, recursive-descent, pratt-parser, ast, ll1, error-recovery, ebnf, precedence]
versions: "Python 3.12+ (examples run on 3.10)"
status: draft
updated: 2026-12-09
---

# Parsing

🌐 [Русский](overview.ru.md) · **English**

## In brief

**Parsing** turns a flat stream of tokens into a tree — the **AST**. The structure of a language is defined by a **grammar**: a set of rules such as "an expression is a term followed by `+` or `-` and more terms". The most readable implementation is **recursive descent**: each grammar rule becomes one function, so nesting in the text turns into nested function calls. For expressions with operator precedence and associativity, a **Pratt parser** (precedence climbing) is convenient. A parser reports syntax errors with a position and can recover from them to show several errors in one pass.

## Key ideas

- A grammar describes a language; a parser is a program that checks text against it and builds a tree.
- Recursive descent: one rule, one function; the alternative is chosen by the nearest token (lookahead).
- Operator precedence comes from grammar levels or from a table of "binding powers" in a Pratt parser.
- Left recursion (`expr → expr + term`) does not work for recursive descent: it is replaced by a loop.
- Left or right associativity follows from how the loop or the recursion is built.
- A syntax error should name the position and what was expected; recovery ("panic mode") skips tokens up to a statement boundary.
- The AST keeps the essence of the program without parentheses and separators and is the input of the later stages.

## Minimal example

An arithmetic parser that computes the value while parsing (no tree): three functions correspond to three grammar levels.

```python
import re


def calc(source):
    """Evaluate while parsing (no AST): expr -> term {+|- term}, term -> factor {*|/ factor}."""
    tokens = re.findall(r"\d+\.?\d*|[-+*/()]", source) + ["<end>"]
    pos = 0

    def take():
        nonlocal pos
        pos += 1
        return tokens[pos - 1]

    def expr():
        value = term()
        while tokens[pos] in ("+", "-"):
            value = value + term() if take() == "+" else value - term()
        return value

    def term():
        value = factor()
        while tokens[pos] in ("*", "/"):
            value = value * factor() if take() == "*" else value / factor()
        return value

    def factor():
        token = take()
        if token == "(":
            value = expr()
            take()                                      # the closing parenthesis
            return value
        if token == "-":
            return -factor()
        return float(token)

    return expr()


print(calc("2 + 3 * (4 - 1)"), calc("-(1 + 2) * 4 / 8"))
```

```text
11.0 -1.5
```

Multiplication is parsed deeper than addition, so `2 + 3 * (4 - 1)` equals 11, and parentheses call `expr` again. A full parser that builds a tree, with statements and errors, is covered in the [basics](basics.en.md).

## When to use and when not to

- ✅ Your own language, a DSL, configuration, templates, a query language.
- ✅ Hand-written recursive descent when you want clear errors and full control over parsing.
- ❌ For common formats (JSON, YAML, SQL) use existing parsers.
- ❌ For large grammars with ambiguities a parser generator (ANTLR, yacc/bison, PEG libraries) pays off.

## Levels of the material

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | grammar and EBNF, recursive descent, AST, statements, errors and recovery |
| [2. Advanced theory](advanced.en.md) | Pratt parser, left recursion, FIRST sets and LL(1), ambiguity |
| [3. Expert theory](expert.en.md) | reference of parser families, gotchas, interview questions |
| 4. Self-check | [quiz](quiz.en.md), [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn compilers 03-parsing level 5` |
| 6. Tests | not generated yet — `/learn compilers 03-parsing level 6` |

## Related materials

- Prerequisites: [lexing](../02-lexing/overview.en.md), [compiler pipeline](../01-pipeline-and-interpreters/overview.en.md)
- Next: a [tree-walking interpreter](../04-tree-walking-interpreter/overview.en.md)
- In other tracks: [context-free languages](../../../theory-of-computation/modules/07-context-free-languages/overview.en.md), [recursion](../../../algorithms/modules/04-recursion-and-binary-search/overview.en.md)
