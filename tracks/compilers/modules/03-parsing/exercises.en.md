---
title: "Parsing: Exercises"
lang: en
track: compilers
kind: module
doc: exercises
slug: 03-parsing
part: 4
tags: [parser, grammar, recursive-descent, pratt-parser, ast, ll1, error-recovery, ebnf, precedence]
versions: "Python 3.12+ (examples run on 3.10)"
status: draft
updated: 2026-12-09
---

# Parsing: Exercises

🌐 [Русский](exercises.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basic](basics.en.md) · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [quiz](quiz.en.md) · **4. Exercises**

## Exercise 1 🟢. A calculator without a tree

Write a function `calc(source)` that evaluates an expression with `+ - * /`, parentheses and unary minus while parsing, with no AST.

<details>
<summary>Hint</summary>

Three functions by grammar level: `expr` (addition), `term` (multiplication), `factor` (number, parentheses, unary minus). Repetitions are `while` loops.

</details>

<details>
<summary>Solution</summary>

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

</details>

## Exercise 2 🟡. The ternary operator

Add the operator `a ? b : c` to the Pratt parser, with the lowest precedence and right associativity.

<details>
<summary>Hint</summary>

Give `?` the powers `(2, 1)`. The middle part `b` is parsed with a zero threshold up to `:`.

</details>

<details>
<summary>Solution</summary>

```python
INFIX = {"+": (3, 4), "*": (5, 6), "?": (2, 1)}        # '?' is right-associative and has the lowest power


def parse_expr(tokens, min_bp=0):
    left = tokens.pop(0)
    while tokens and tokens[0] in INFIX:
        left_bp, right_bp = INFIX[tokens[0]]
        if left_bp < min_bp:
            break
        op = tokens.pop(0)
        if op == "?":
            then = parse_expr(tokens, 0)                # everything up to the matching ':'
            assert tokens.pop(0) == ":"
            left = ("?:", left, then, parse_expr(tokens, right_bp))
        else:
            left = (op, left, parse_expr(tokens, right_bp))
    return left


print(parse_expr("a ? b : c ? d : e".split()))
print(parse_expr("a + b * c ? x : y + 1".split()))
```

```text
('?:', 'a', 'b', ('?:', 'c', 'd', 'e'))
('?:', ('+', 'a', ('*', 'b', 'c')), 'x', ('+', 'y', '1'))
```

</details>

## Exercise 3 🟡. An AST node counter

Count how many nodes of each type the AST of a real Python program has, using `ast.NodeVisitor`.

<details>
<summary>Hint</summary>

Override `generic_visit`, increment a counter and call `super().generic_visit(node)` to reach the children.

</details>

<details>
<summary>Solution</summary>

```python
import ast
from collections import Counter


class NodeCounter(ast.NodeVisitor):
    """A visitor over Python's own AST: count nodes by type name."""

    def __init__(self):
        self.counts = Counter()

    def generic_visit(self, node):
        self.counts[type(node).__name__] += 1
        super().generic_visit(node)                       # keep walking into the children


source = "n = 3\nwhile n > 0:\n    print(n * 2)\n    n = n - 1\n"
visitor = NodeCounter()
visitor.visit(ast.parse(source))
print(sorted(visitor.counts.items()))
```

```text
[('Assign', 2), ('BinOp', 2), ('Call', 1), ('Compare', 1), ('Constant', 4), ('Expr', 1), ('Gt', 1), ('Load', 4), ('Module', 1), ('Mult', 1), ('Name', 6), ('Store', 2), ('Sub', 1), ('While', 1)]
```

</details>

## Related materials

- [Basics](basics.en.md), [advanced theory](advanced.en.md), [quiz](quiz.en.md)
