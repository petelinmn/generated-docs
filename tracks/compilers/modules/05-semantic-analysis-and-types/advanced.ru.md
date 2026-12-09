---
title: "Семантический анализ и типы: продвинутая теория"
lang: ru
track: compilers
kind: module
doc: advanced
slug: 05-semantic-analysis-and-types
part: 2
tags: [semantic-analysis, symbol-table, type-checking, type-inference, unification, constant-folding, scope, static-typing]
versions: "Python 3.12+ (examples run on 3.10)"
status: draft
updated: 2026-12-09
---

# Семантический анализ и типы: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Вывод типов и унификация

В [основах](basics.ru.md) типы определяются объявлениями и литералами. **Вывод типов** (type inference) находит типы по тому, как значения используются. Метод основан на **унификации**: каждому неизвестному типу даётся **переменная типа**, а каждая операция добавляет уравнения («тип аргумента равен `int`»). Унификация решает уравнения, подставляя типы в переменные.

Мини-вывод типов для лямбда-термов (в стиле Хиндли–Милнера, без полиморфных `let`):

```python
import itertools


class TypeErr(Exception):
    pass


class TVar:
    """A type variable: an unknown type to be found by unification."""
    ids = itertools.count()

    def __init__(self):
        self.id = next(TVar.ids)


def prune(t, subst):
    while isinstance(t, TVar) and t in subst:
        t = subst[t]
    return t


def occurs(var, t, subst):
    t = prune(t, subst)
    if t is var:
        return True
    return isinstance(t, tuple) and (occurs(var, t[1], subst) or occurs(var, t[2], subst))


def unify(a, b, subst):
    a, b = prune(a, subst), prune(b, subst)
    if a is b or a == b:
        return
    if isinstance(a, TVar):
        if occurs(a, b, subst):
            raise TypeErr("infinite type (a variable occurs inside its own type)")
        subst[a] = b
    elif isinstance(b, TVar):
        unify(b, a, subst)
    elif isinstance(a, tuple) and isinstance(b, tuple):     # ("fn", argument, result)
        unify(a[1], b[1], subst)
        unify(a[2], b[2], subst)
    else:
        raise TypeErr(f"cannot unify {show(a, subst)} with {show(b, subst)}")


def infer(term, env, subst):
    """Terms: ("int", n) ("var", x) ("lam", x, body) ("app", f, arg) ("add", a, b)."""
    kind = term[0]
    if kind == "int":
        return "int"
    if kind == "var":
        if term[1] not in env:
            raise TypeErr(f"unbound variable {term[1]}")
        return env[term[1]]
    if kind == "lam":
        parameter = TVar()
        result = infer(term[2], {**env, term[1]: parameter}, subst)
        return ("fn", parameter, result)
    if kind == "app":
        function, argument, result = infer(term[1], env, subst), infer(term[2], env, subst), TVar()
        unify(function, ("fn", argument, result), subst)
        return result
    if kind == "add":
        for operand in term[1:]:
            unify(infer(operand, env, subst), "int", subst)
        return "int"
    raise ValueError(kind)


def show(t, subst):
    names = {}

    def go(t):
        t = prune(t, subst)
        if isinstance(t, TVar):
            return names.setdefault(t, chr(ord("a") + len(names)))
        if isinstance(t, tuple):
            left = go(t[1])
            if isinstance(prune(t[1], subst), tuple):
                left = f"({left})"
            return f"{left} -> {go(t[2])}"
        return t

    return go(t)


def type_of(term):
    subst = {}
    return show(infer(term, {}, subst), subst)
```

Термы: целое, переменная, лямбда `fn x -> тело`, применение и сложение. Ключевые функции:

- `unify` приравнивает два типа; переменная получает значение, функции сравниваются по аргументу и результату, несовместимое вызывает `TypeErr`;
- `occurs` не даёт создать бесконечный тип;
- `infer` обходит терм и добавляет уравнения; для лямбды параметр получает свежую переменную типа.

Прогон на примерах:

```python
identity = ("lam", "x", ("var", "x"))
const = ("lam", "x", ("lam", "y", ("var", "x")))
apply_ = ("lam", "f", ("lam", "x", ("app", ("var", "f"), ("var", "x"))))
compose = ("lam", "f", ("lam", "g", ("lam", "x", ("app", ("var", "f"), ("app", ("var", "g"), ("var", "x"))))))
increment = ("lam", "x", ("add", ("var", "x"), ("int", 1)))
for name, term in [("identity", identity), ("const", const), ("apply", apply_), ("compose", compose),
                   ("increment", increment), ("increment 2", ("app", increment, ("int", 2)))]:
    print(f"{name:12} : {type_of(term)}")
```

```text
identity     : a -> a
const        : a -> b -> a
apply        : (a -> b) -> a -> b
compose      : (a -> b) -> (c -> a) -> c -> b
increment    : int -> int
increment 2  : int
```

Тождественная функция получает тип `a -> a`: «что угодно в то же самое». Функция `compose` выводится как `(a -> b) -> (c -> a) -> c -> b` без единой аннотации. `x + 1` фиксирует `x` как `int`.

## Ошибки типов и проверка вхождения

```python
self_application = ("lam", "x", ("app", ("var", "x"), ("var", "x")))
bad_call = ("app", ("int", 1), ("int", 2))
bad_add = ("lam", "f", ("add", ("var", "f"), ("app", ("var", "f"), ("int", 1))))
for name, term in [("x x", self_application), ("1 2", bad_call), ("f + f 1", bad_add)]:
    try:
        print(type_of(term))
    except TypeErr as error:
        print(f"{name:8} -> {error}")
```

```text
x x      -> infinite type (a variable occurs inside its own type)
1 2      -> cannot unify int with int -> a
f + f 1  -> cannot unify int with int -> a
```

В `x x` параметр применяется к самому себе: тогда тип `x` должен содержать себя (`a = a -> b`), то есть бесконечный; проверка вхождения (occurs check) отвергает такое уравнение. Остальные ошибки — несовместимые типы: целое не функция.

## Свёртка констант

Знание структуры программы позволяет упрощать её во время компиляции. **Свёртка констант** (constant folding) вычисляет выражения, где все операнды — константы, и применяет тождества (`x + 0` → `x`):

```python
import operator

OPS = {"+": operator.add, "-": operator.sub, "*": operator.mul, "/": operator.truediv}


def fold(node):
    """Constant folding on tuples: ("num", n), ("var", name), (op, left, right)."""
    if node[0] in ("num", "var"):
        return node
    op, left, right = node[0], fold(node[1]), fold(node[2])
    if left[0] == "num" and right[0] == "num":
        if op == "/" and right[1] == 0:
            return (op, left, right)                        # leave the runtime error for run time
        return ("num", OPS[op](left[1], right[1]))
    if op == "+" and right == ("num", 0):
        return left                                         # x + 0 -> x
    if op == "*" and right == ("num", 1):
        return left                                         # x * 1 -> x
    return (op, left, right)
```

```python
tree = ("+", ("*", ("num", 2), ("num", 3)), ("*", ("var", "x"), ("+", ("num", 1), ("num", 0))))
print(fold(tree))
print(fold(("/", ("num", 1), ("num", 0))))
print(fold(("/", ("+", ("num", 3), ("num", 4)), ("num", 2))))
```

```text
('+', ('num', 6), ('var', 'x'))
('/', ('num', 1), ('num', 0))
('num', 3.5)
```

Выражение `2 * 3 + x * (1 + 0)` упрощено до `6 + x`. Деление `1 / 0` оставлено как есть, чтобы ошибка проявилась во время выполнения, а не при компиляции. `(3 + 4) / 2` свёрнуто в `3.5`.

## Статическая и динамическая типизация

| Критерий | Статическая | Динамическая |
|---|---|---|
| Когда проверяются типы | до запуска | во время выполнения |
| Ошибки | находятся рано | проявляются на путях выполнения |
| Скорость | быстрее: типы известны компилятору | накладные расходы на проверки |
| Гибкость | аннотации или вывод типов | значения без объявленных типов |

Промежуточный вариант — **постепенная типизация** (gradual typing): аннотации необязательны, как в Python с `mypy` или TypeScript.

## Лучшие практики

- Собирайте все ошибки и показывайте их по порядку.
- Храните позицию в узлах и показывайте её в сообщении.
- Явно описывайте допустимые преобразования (`int` → `float`).
- Отделяйте анализ от оптимизации: сначала проверка, потом упрощения.

## Частые ошибки

- ❌ Забыть проверку вхождения → ✅ иначе бесконечные типы и зацикливание.
- ❌ Сворачивать константы с другой арифметикой, чем во время выполнения → ✅ та же арифметика (см. [экспертную теорию](expert.ru.md)).
- ❌ Сворачивать деление на ноль → ✅ оставить ошибку для выполнения.

## Связанные материалы

- [Основы](basics.ru.md), [экспертная теория](expert.ru.md)
- [Интерпретатор по дереву](../04-tree-walking-interpreter/advanced.ru.md), [промежуточное представление](../07-intermediate-representation/overview.ru.md)

## Источники

- [Crafting Interpreters: A Map of the Territory](https://craftinginterpreters.com/a-map-of-the-territory.html)
- [Wikipedia: Hindley–Milner type system](https://en.wikipedia.org/wiki/Hindley%E2%80%93Milner_type_system)
- [Wikipedia: Constant folding](https://en.wikipedia.org/wiki/Constant_folding)
- [Python: PEP 484 — Type Hints](https://peps.python.org/pep-0484/)
