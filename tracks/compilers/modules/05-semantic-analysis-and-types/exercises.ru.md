---
title: "Семантический анализ и типы: упражнения"
lang: ru
track: compilers
kind: module
doc: exercises
slug: 05-semantic-analysis-and-types
part: 4
tags: [semantic-analysis, symbol-table, type-checking, type-inference, unification, constant-folding, scope, static-typing]
versions: "Python 3.12+ (examples run on 3.10)"
status: draft
updated: 2026-12-09
---

# Семантический анализ и типы: упражнения

🌐 **Русский** · [English](exercises.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [квиз](quiz.ru.md) · **4. Упражнения**

## Упражнение 1 🟢. Разрешение имён

Для дерева из вложенных блоков (`("block", ...)`, `("let", имя)`, `("use", имя)`) определите, на сколько областей выше объявлена каждая используемая переменная (`None` — не объявлена).

<details>
<summary>Подсказка</summary>

Держите стек множеств имён: вход в блок добавляет множество, `let` добавляет имя в верхнее. Для `use` ищите с вершины стека и считайте шаги.

</details>

<details>
<summary>Решение</summary>

```python
def resolve(program):
    """For every ("use", name) report how many scopes up its declaration is (None if undeclared)."""
    scopes, result = [], []

    def walk(node):
        kind = node[0]
        if kind == "block":
            scopes.append(set())
            for child in node[1:]:
                walk(child)
            scopes.pop()
        elif kind == "let":
            scopes[-1].add(node[1])
        elif kind == "use":
            hops = next((i for i, scope in enumerate(reversed(scopes)) if node[1] in scope), None)
            result.append((node[1], hops))

    walk(program)
    return result


program = ("block", ("let", "a"), ("use", "a"),
           ("block", ("let", "b"), ("use", "a"), ("use", "b")),
           ("use", "c"))
print(resolve(program))
```

```text
[('a', 0), ('a', 1), ('b', 0), ('c', None)]
```

</details>

## Упражнение 2 🟡. Проверка типов `if`

Напишите проверщик типов для выражений с `int`, `bool`, `+`, `==` и условного выражения `if`, ветки которого должны иметь одинаковый тип.

<details>
<summary>Подсказка</summary>

Функция возвращает тип выражения или бросает `TypeError`; для `if` проверьте условие и сравните типы обеих веток.

</details>

<details>
<summary>Решение</summary>

```python
def check(node):
    """Mini type checker: ints, bools, +, ==, and if-expressions whose branches must agree."""
    kind = node[0]
    if kind in ("int", "bool"):
        return kind
    if kind == "add":
        if check(node[1]) != "int" or check(node[2]) != "int":
            raise TypeError("'+' needs two ints")
        return "int"
    if kind == "eq":
        if check(node[1]) != check(node[2]):
            raise TypeError("'==' needs operands of the same type")
        return "bool"
    if kind == "if":
        if check(node[1]) != "bool":
            raise TypeError("condition must be bool")
        then, otherwise = check(node[2]), check(node[3])
        if then != otherwise:
            raise TypeError(f"branches differ: {then} vs {otherwise}")
        return then
    raise ValueError(kind)


for term in [("if", ("eq", ("int", 1), ("int", 2)), ("int", 10), ("add", ("int", 1), ("int", 2))),
             ("if", ("bool", True), ("int", 1), ("bool", False)),
             ("if", ("int", 1), ("int", 1), ("int", 2))]:
    try:
        print(check(term))
    except TypeError as error:
        print("TypeError:", error)
```

```text
int
TypeError: branches differ: int vs bool
TypeError: condition must be bool
```

</details>

## Упражнение 3 🔴. Безопасная свёртка

Добавьте в свёртку констант правило `x * 0` → `0`, которое срабатывает только для подвыражений без вызовов функций.

<details>
<summary>Подсказка</summary>

Напишите функцию `is_pure`, которая рекурсивно ищет узлы `call`; применяйте правило только если она возвращает `True`.

</details>

<details>
<summary>Решение</summary>

```python
def is_pure(node):
    """No function calls anywhere: dropping this subtree cannot lose a side effect."""
    if node[0] == "call":
        return False
    return all(is_pure(child) for child in node[1:] if isinstance(child, tuple))


def fold(node):
    if node[0] in ("num", "var"):
        return node
    if node[0] == "call":
        return ("call", node[1])
    op, left, right = node[0], fold(node[1]), fold(node[2])
    if left[0] == "num" and right[0] == "num" and op in "+*":
        return ("num", left[1] + right[1] if op == "+" else left[1] * right[1])
    if op == "*" and right == ("num", 0) and is_pure(left):
        return ("num", 0)                                   # x * 0 -> 0, only when x has no side effects
    return (op, left, right)


print(fold(("*", ("+", ("var", "x"), ("num", 1)), ("num", 0))))
print(fold(("*", ("call", "read_input"), ("num", 0))))
print(fold(("+", ("*", ("num", 2), ("num", 3)), ("var", "y"))))
```

```text
('num', 0)
('*', ('call', 'read_input'), ('num', 0))
('+', ('num', 6), ('var', 'y'))
```

</details>

## Связанные материалы

- [Основы](basics.ru.md), [продвинутая теория](advanced.ru.md), [квиз](quiz.ru.md)
