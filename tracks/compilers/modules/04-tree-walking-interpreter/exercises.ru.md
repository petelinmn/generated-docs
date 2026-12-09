---
title: "Интерпретатор по дереву: упражнения"
lang: ru
track: compilers
kind: module
doc: exercises
slug: 04-tree-walking-interpreter
part: 4
tags: [interpreter, tree-walking, environment, scope, closure, visitor, evaluation, runtime-error]
versions: "Python 3.12+ (examples run on 3.10)"
status: draft
updated: 2026-12-09
---

# Интерпретатор по дереву: упражнения

🌐 **Русский** · [English](exercises.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [квиз](quiz.ru.md) · **4. Упражнения**

## Упражнение 1 🟢. Окружение с родителем

Реализуйте класс `Env` с методами `define`, `get` и `assign`: поиск идёт по цепочке родителей, `assign` меняет ближайшее определение, неизвестное имя — `NameError`.

<details>
<summary>Подсказка</summary>

`get` и `assign` сначала смотрят в свой словарь, затем рекурсивно вызываются у родителя; у корня родителя нет — ошибка.

</details>

<details>
<summary>Решение</summary>

```python
class Env:
    """A scope with a parent: lookups walk outwards, assignment updates the nearest definition."""

    def __init__(self, parent=None):
        self.vars, self.parent = {}, parent

    def define(self, name, value):
        self.vars[name] = value

    def get(self, name):
        if name in self.vars:
            return self.vars[name]
        if self.parent is None:
            raise NameError(name)
        return self.parent.get(name)

    def assign(self, name, value):
        if name in self.vars:
            self.vars[name] = value
        elif self.parent is None:
            raise NameError(name)
        else:
            self.parent.assign(name, value)


outer = Env()
outer.define("x", 1)
inner = Env(outer)
inner.define("y", 2)
inner.assign("x", 10)                                    # updates the outer variable
inner.define("x", 99)                                    # shadows it
print(inner.get("x"), outer.get("x"), inner.get("y"))
try:
    outer.get("y")
except NameError as error:
    print("NameError:", error)
```

```text
99 10 2
NameError: y
```

</details>

## Упражнение 2 🟡. Ленивые `and` и `or`

Добавьте в мини-вычислитель операции `and` и `or` с коротким замыканием: правый операнд вычисляется только при необходимости. Покажите по трассировке, какие операнды были вычислены.

<details>
<summary>Подсказка</summary>

Вычислите левый операнд; для `and` переходите к правому только если левый истинен, для `or` — только если ложен.

</details>

<details>
<summary>Решение</summary>

```python
trace = []


def evaluate(node):
    """Mini AST: numbers, ('and', a, b), ('or', a, b). The right side is evaluated only when needed."""
    if isinstance(node, int):
        trace.append(node)
        return node
    op, left, right = node
    value = evaluate(left)
    if op == "and":
        return evaluate(right) if value else value
    return value if value else evaluate(right)           # 'or'


print(evaluate(("and", 0, ("or", 1, 2))), trace)
trace.clear()
print(evaluate(("or", 0, ("and", 3, 4))), trace)
trace.clear()
print(evaluate(("or", 5, ("and", 3, 4))), trace)
```

```text
0 [0]
4 [0, 3, 4]
5 [5]
```

</details>

## Упражнение 3 🟡. Предел глубины

Ограничьте глубину рекурсии вычислителя и превратите переполнение в понятную ошибку `DepthError`.

<details>
<summary>Подсказка</summary>

Передавайте счётчик глубины параметром и увеличивайте его при каждом рекурсивном вызове.

</details>

<details>
<summary>Решение</summary>

```python
class DepthError(Exception):
    pass


def evaluate(node, depth=0, limit=100):
    """Turn runaway nesting into a clear error before Python's own limit is hit."""
    if depth > limit:
        raise DepthError(f"expression nested deeper than {limit} levels")
    if node[0] == "num":
        return node[1]
    return evaluate(node[1], depth + 1, limit) + evaluate(node[2], depth + 1, limit)


def nested(depth):
    tree = ("num", 1)
    for _ in range(depth):
        tree = ("add", tree, ("num", 1))
    return tree


print(evaluate(nested(50)))
try:
    evaluate(nested(500))
except DepthError as error:
    print(error)
```

```text
51
expression nested deeper than 100 levels
```

</details>

## Связанные материалы

- [Основы](basics.ru.md), [продвинутая теория](advanced.ru.md), [квиз](quiz.ru.md)
