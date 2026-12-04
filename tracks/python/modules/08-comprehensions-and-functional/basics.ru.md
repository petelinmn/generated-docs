---
title: "Comprehensions и функциональный стиль: базовая теория"
lang: ru
track: python
kind: module
doc: basics
slug: 08-comprehensions-and-functional
part: 1
tags: [comprehensions,functional-programming,lambda,functools,higher-order-functions,memoization]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-04
---

# Comprehensions и функциональный стиль: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [03 · Управление потоком и функции](../03-control-flow-and-functions/basics.ru.md) и [07 · Итераторы и генераторы](../07-iterators-and-generators/basics.ru.md). Примеры запускались на Python 3.15.2.

## Списковые включения

```python
nums = [3, -1, 4, -1, 5, 9]

squares = [n * n for n in nums]
positive = [n for n in nums if n > 0]               # filter
signs = ["+" if n > 0 else "-" for n in nums]       # transform with a condition

print(squares)
print(positive)
print(signs)
```

```text
[9, 1, 16, 1, 25, 81]
[3, 4, 5, 9]
['+', '-', '+', '-', '+', '+']
```

Форма: `[выражение for элемент in итерируемое if условие]`. Фильтр `if` — в конце; тернарное `a if c else b` — часть выражения, поэтому стоит до `for`.

Включение — это сокращение цикла:

```python
words = ["apple", "Bob", "cat", "Dune"]

result = []
for w in words:
    if w[0].isupper():
        result.append(w.lower())

print(result, [w.lower() for w in words if w[0].isupper()])
```

```text
['bob', 'dune'] ['bob', 'dune']
```

## Словарные и множественные включения

```python
prices = {"pen": 1.5, "book": 12.0, "lamp": 30.0}

with_tax = {name: round(p * 1.2, 2) for name, p in prices.items()}
cheap = {name for name, p in prices.items() if p < 20}
inverted = {p: name for name, p in prices.items()}
lengths = {len(w) for w in ["a", "bb", "cc", "ddd"]}

print(with_tax)
print(sorted(cheap), inverted[30.0], lengths)
```

```text
{'pen': 1.8, 'book': 14.4, 'lamp': 36.0}
['book', 'pen'] lamp {1, 2, 3}
```

| Синтаксис | Результат |
|---|---|
| `[x for x in it]` | `list` |
| `{k: v for … in it}` | `dict` |
| `{x for x in it}` | `set` |
| `(x for x in it)` | генератор ([07 · Итераторы и генераторы](../07-iterators-and-generators/basics.ru.md#генераторные-выражения)) |

«Кортежного включения» нет: `tuple(x for x in it)`.

## lambda и key

```python
users = [("ann", 31), ("bob", 25), ("eve", 40)]

print(sorted(users, key=lambda u: u[1]))                 # by age
print(max(users, key=lambda u: u[1])[0])
print(sorted(["b", "C", "a"]), sorted(["b", "C", "a"], key=str.lower))

double = lambda x: x * 2        # works, but a def with a name is better
print(double(21))
```

```text
[('bob', 25), ('ann', 31), ('eve', 40)]
eve
['C', 'a', 'b'] ['a', 'b', 'C']
42
```

`lambda аргументы: выражение` — анонимная функция из одного выражения. Главное применение — параметр `key` у `sorted`, `min`, `max`, `list.sort`: функция возвращает то, по чему сравнивать. Не присваивайте `lambda` переменной — используйте `def`, у функции будет имя в traceback.

Сортировка по нескольким полям — кортеж в ключе:

```python
people = [("bob", 25), ("ann", 31), ("eve", 25)]
print(sorted(people, key=lambda p: (p[1], p[0])))        # age, then name
print(sorted(people, key=lambda p: (-p[1], p[0])))       # age descending
```

```text
[('bob', 25), ('eve', 25), ('ann', 31)]
[('ann', 31), ('bob', 25), ('eve', 25)]
```

## map и filter

```python
nums = ["1", "2", "x", "4"]

print(list(map(str.upper, ["a", "b"])))
digits = filter(str.isdigit, nums)          # lazy iterator
print(list(map(int, digits)))
print([int(n) for n in nums if n.isdigit()])  # the same, usually more readable
```

```text
['A', 'B']
[1, 2, 4]
[1, 2, 4]
```

`map(f, it)` и `filter(f, it)` возвращают ленивые итераторы. С готовой функцией (`int`, `str.upper`) они кратки; с `lambda` включение обычно понятнее.

## Функции как значения

```python
def shout(text: str) -> str:
    return text.upper() + "!"


def whisper(text: str) -> str:
    return text.lower() + "..."


def greet(style, name: str) -> str:     # a function is a value: pass it around
    return style(f"hello, {name}")


for style in (shout, whisper):
    print(greet(style, "Ann"))
print(shout.__name__, callable(shout))
```

```text
HELLO, ANN!
hello, ann...
shout True
```

Функцию можно передать, вернуть, положить в список или словарь. Функция, принимающая или возвращающая функции, — **функция высшего порядка** (`sorted`, `map`, `greet`).

## any, all и next

```python
orders = [{"id": 1, "paid": True}, {"id": 2, "paid": False}, {"id": 3, "paid": True}]

print(all(o["paid"] for o in orders), any(not o["paid"] for o in orders))
unpaid = next((o["id"] for o in orders if not o["paid"]), None)   # first match or None
print(unpaid)
```

```text
False True
2
```

`next(генератор, default)` — идиома «первый подходящий или значение по умолчанию».

## Частые ошибки

- Включение ради побочных эффектов: `[print(x) for x in xs]` — создаёт ненужный список.
- Слишком длинное включение в одну строку с несколькими условиями.
- `list(map(lambda x: …, xs))` там, где включение проще.
- Путать позицию `if`-фильтра и тернарного выражения.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md): вложенные включения, `functools`, `operator`
- [C#: LINQ](../../../csharp/modules/07-linq/basics.ru.md) — `Select`/`Where` против включений

## Источники

- [Python Tutorial: List Comprehensions](https://docs.python.org/3/tutorial/datastructures.html#list-comprehensions)
- [Displays for lists, sets and dictionaries](https://docs.python.org/3/reference/expressions.html#displays-for-lists-sets-and-dictionaries)
- [Lambdas](https://docs.python.org/3/reference/expressions.html#lambda)
- [Sorting Techniques](https://docs.python.org/3/howto/sorting.html)
