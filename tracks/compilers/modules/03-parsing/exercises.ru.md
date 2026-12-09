---
title: "Синтаксический анализ: упражнения"
lang: ru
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

# Синтаксический анализ: упражнения

🌐 **Русский** · [English](exercises.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [квиз](quiz.ru.md) · **4. Упражнения**

## Упражнение 1 🟢. Калькулятор без дерева

Напишите функцию `calc(source)`, которая вычисляет значение выражения с `+ - * /`, скобками и унарным минусом прямо во время разбора, без AST.

<details>
<summary>Подсказка</summary>

Три функции по уровням грамматики: `expr` (сложение), `term` (умножение), `factor` (число, скобки, унарный минус). Повторения — циклы `while`.

</details>

<details>
<summary>Решение</summary>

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

## Упражнение 2 🟡. Тернарный оператор

Добавьте в парсер Пратта оператор `a ? b : c` с самым низким приоритетом и правой ассоциативностью.

<details>
<summary>Подсказка</summary>

Для `?` задайте силы `(2, 1)`. Средняя часть `b` разбирается с нулевым порогом до `:`.

</details>

<details>
<summary>Решение</summary>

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

## Упражнение 3 🟡. Счётчик узлов AST

Посчитайте, сколько узлов каждого типа в AST настоящей программы Python, с помощью `ast.NodeVisitor`.

<details>
<summary>Подсказка</summary>

Переопределите `generic_visit`, увеличьте счётчик и вызовите `super().generic_visit(node)`, чтобы дойти до потомков.

</details>

<details>
<summary>Решение</summary>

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

## Связанные материалы

- [Основы](basics.ru.md), [продвинутая теория](advanced.ru.md), [квиз](quiz.ru.md)
