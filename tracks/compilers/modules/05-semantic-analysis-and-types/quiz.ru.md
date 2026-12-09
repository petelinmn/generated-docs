---
title: "Семантический анализ и типы: квиз"
lang: ru
track: compilers
kind: module
doc: quiz
slug: 05-semantic-analysis-and-types
part: 4
tags: [semantic-analysis, symbol-table, type-checking, type-inference, unification, constant-folding, scope, static-typing]
versions: "Python 3.12+ (examples run on 3.10)"
status: draft
updated: 2026-12-09
---

# Семантический анализ и типы: квиз

🌐 **Русский** · [English](quiz.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · **4. Квиз** · [упражнения](exercises.ru.md)

Для вопросов с кодом нужны мини-вывод типов и свёртка констант из [продвинутой теории](advanced.ru.md):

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

## Вопросы

### 1. 🟢 Что проверяет семантический анализ?

- A. Форму программы по грамматике
- B. Объявления, типы и области видимости
- C. Только орфографию имён
- D. Скорость выполнения

<details>
<summary>Ответ</summary>

**B.** Форму проверяет парсер (A). Орфографии и скорости семантический анализ не касается. См. [обзор](overview.ru.md).

</details>

### 2. 🟢 Что такое таблица символов?

- A. Таблица токенов
- B. Соответствие имён сведениям о них, с областями видимости
- C. Таблица приоритетов операторов
- D. Список ошибок

<details>
<summary>Ответ</summary>

**B.** Для вложенных областей это стек словарей. См. [основы](basics.ru.md).

</details>

### 3. 🟢 Когда проверяются типы при статической типизации?

- A. Во время выполнения
- B. До запуска программы
- C. Только при выводе ошибок
- D. Никогда

<details>
<summary>Ответ</summary>

**B.** Динамическая типизация проверяет типы во время выполнения (A).

</details>

### 4. 🟢 Какой тип у `1 / 2` в мини-языке модуля?

- A. `int`
- B. `float`
- C. `bool`
- D. Ошибка

<details>
<summary>Ответ</summary>

**B.** Деление в статическом языке модуля всегда даёт `float`, поэтому `let ratio = count / 2` имеет тип `float`.

</details>

### 5. 🟡 Зачем ядовитый тип `error`?

- A. Чтобы ускорить анализ
- B. Чтобы одна ошибка не порождала лавину сообщений
- C. Чтобы пропускать ошибки
- D. Чтобы хранить значения

<details>
<summary>Ответ</summary>

**B.** Для ошибочного выражения новые сообщения не создаются, поэтому `print bad * 2` после ошибки в `bad` не даёт второго сообщения.

</details>

### 6. 🟡 Что выведет код? Подумайте и проверьте

```python
double = ("lam", "x", ("add", ("var", "x"), ("var", "x")))
call_with_one = ("lam", "f", ("app", ("var", "f"), ("int", 1)))
print(type_of(double))
print(type_of(call_with_one))
```

- A. `int -> int` и `int -> a`
- B. `int -> int` и `(int -> a) -> a`
- C. `a -> a` дважды
- D. Ошибку типов

<details>
<summary>Ответ</summary>

**B.**

```text
int -> int
(int -> a) -> a
```

`x + x` фиксирует `x` как `int`. Во втором терме `f` применяется к `1`, поэтому это функция `int -> a`, а результат — `a`.

</details>

### 7. 🟡 Зачем нужна проверка вхождения?

- A. Чтобы вычислять быстрее
- B. Чтобы отвергать бесконечные типы, как в `x x`
- C. Чтобы находить необъявленные переменные
- D. Чтобы сворачивать константы

<details>
<summary>Ответ</summary>

**B.** Уравнение `a = a -> b` не имеет конечного решения; без проверки унификация зациклилась бы.

</details>

### 8. 🔴 Что выведет код?

```python
big = 2 ** 53 + 1
print(big, float(big), int(float(big)) == big)           # implicit int -> float widening can lose precision
print(float(2 ** 53) == float(2 ** 53 + 1))
```

- A. `9007199254740993 9007199254740993.0 True` и `False`
- B. `9007199254740993 9007199254740992.0 False` и `True`
- C. Ошибку
- D. `9007199254740993 9007199254740992.0 True` и `True`

<details>
<summary>Ответ</summary>

**B.**

```text
9007199254740993 9007199254740992.0 False
True
```

Вещественное число с двойной точностью не хранит `2**53 + 1`, поэтому неявное расширение теряет точность.

</details>

### 9. 🔴 Во что свернётся `1 / 0`?

```python
print(fold(("/", ("num", 1), ("num", 0))))
```

- A. В `('num', inf)`
- B. Останется `('/', ('num', 1), ('num', 0))`
- C. Компилятор упадёт
- D. В `('num', 0)`

<details>
<summary>Ответ</summary>

**B.**

```text
('/', ('num', 1), ('num', 0))
```

Ошибку деления на ноль нужно оставить для времени выполнения: свёртка не должна менять поведение программы.

</details>

### 10. 🔴 Почему `x * 0` не всегда можно заменить на `0`?

- A. Потому что умножение на ноль запрещено
- B. Из-за побочных эффектов `x` и значений `NaN` у вещественных
- C. Потому что `x` может быть строкой
- D. Это всегда можно

<details>
<summary>Ответ</summary>

**B.** Если `x` — вызов с выводом, замена потеряет эффект; для `NaN` результат `NaN`, а не `0`. См. [экспертную теорию](expert.ru.md).

</details>

## Связанные материалы

- [Основы](basics.ru.md), [продвинутая теория](advanced.ru.md), [экспертная теория](expert.ru.md), [упражнения](exercises.ru.md)
