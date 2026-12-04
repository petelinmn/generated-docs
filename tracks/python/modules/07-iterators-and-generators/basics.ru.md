---
title: "Итераторы и генераторы: базовая теория"
lang: ru
track: python
kind: module
doc: basics
slug: 07-iterators-and-generators
part: 1
tags: [iterators,generators,yield,lazy-evaluation,itertools,generator-expressions]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-04
---

# Итераторы и генераторы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [03 · Управление потоком и функции](../03-control-flow-and-functions/overview.ru.md) и [06 · Исключения](../06-exceptions-and-context-managers/basics.ru.md). Примеры запускались на Python 3.15.2.

## Как работает for

```python
nums = [10, 20, 30]
it = iter(nums)                 # what "for" does under the hood
print(next(it), next(it), next(it))
try:
    next(it)
except StopIteration:
    print("exhausted")

for ch in "hi":                 # strings, dicts, files, ranges are iterable too
    print(ch, end=" ")
print()
```

```text
10 20 30
exhausted
h i 
```

`for x in obj` — это `it = iter(obj)`, затем `next(it)` в цикле, пока не возникнет `StopIteration`. Поэтому `for` работает со списками, строками, словарями, файлами, `range` и любыми своими объектами, поддерживающими протокол.

## Итерируемый объект и итератор

```python
nums = [1, 2, 3]
it = iter(nums)
print(iter(nums) is iter(nums))   # a list makes a new iterator every time
print(iter(it) is it)             # an iterator returns itself
print(list(it), list(it))         # an iterator is used up once
print(list(nums), list(nums))     # a list can be iterated again
```

```text
False
True
[1, 2, 3] []
[1, 2, 3] [1, 2, 3]
```

| | Итерируемый объект (iterable) | Итератор (iterator) |
|---|---|---|
| Метод | `__iter__` | `__iter__` (возвращает себя) и `__next__` |
| Примеры | `list`, `str`, `dict`, `range`, файл* | результат `iter()`, генератор, `zip`, `map`, `enumerate` |
| Повторный обход | да | нет — исчерпывается |

\* Файл сам является итератором по строкам.

## Генераторные функции

Функция с `yield` — генераторная: вызов возвращает генератор, а тело выполняется по шагам.

```python
def countdown(n: int):
    print("  start")
    while n > 0:
        yield n                 # pause here and hand out a value
        n -= 1
    print("  end")


gen = countdown(3)
print(type(gen).__name__)       # nothing has run yet
print(next(gen))
print(list(gen))
```

```text
generator
  start
3
  end
[2, 1]
```

`start` напечатан только при первом `next()`, `end` — когда генератор исчерпан. Между `yield` функция «спит», сохраняя локальные переменные.

## Генераторные выражения

```python
import sys

squares_list = [x * x for x in range(1_000_000)]
squares_gen = (x * x for x in range(1_000_000))
print(sys.getsizeof(squares_list) > 1_000_000, sys.getsizeof(squares_gen) < 1_000)
print(sum(x * x for x in range(1_000_000)))   # parentheses of the call are enough
```

```text
True True
333332833333500000
```

Круглые скобки вместо квадратных дают ленивый генератор: он занимает мало памяти, сколько бы элементов ни выдал. Если генераторное выражение — единственный аргумент функции, вторые скобки не нужны.

## Ленивость

```python
def read_lines():
    for i in range(1, 1_000_000_000):          # "endless" source
        yield f"line {i}"


def first_matching(lines, word):
    for line in lines:
        if word in line:
            return line


print(first_matching(read_lines(), "7"))       # stops early: only 7 lines produced
```

```text
line 7
```

Генератор не вычисляет значения заранее: источник на миллиард строк выдал только семь — ровно столько, сколько понадобилось.

## Файлы построчно

```python
from pathlib import Path

Path("log.txt").write_text("INFO start\nERROR disk\nINFO ok\nERROR net\n", encoding="utf-8")

with open("log.txt", encoding="utf-8") as f:   # a file is an iterator over lines
    errors = [line.strip() for line in f if line.startswith("ERROR")]
print(errors)
```

```text
['ERROR disk', 'ERROR net']
```

Обход файла читает его по строкам, не загружая целиком — так обрабатывают логи любого размера.

## Встроенные функции для итерации

```python
names = ["ann", "bob", "eve"]
ages = [31, 25, 40]

for i, name in enumerate(names, start=1):
    print(i, name)
print(list(zip(names, ages)))
print(dict(zip(names, ages)))
print(list(reversed(names)), sorted(ages, reverse=True))
print(any(a > 35 for a in ages), all(a > 18 for a in ages))
print(min(zip(ages, names)), max(names, key=len))
```

```text
1 ann
2 bob
3 eve
[('ann', 31), ('bob', 25), ('eve', 40)]
{'ann': 31, 'bob': 25, 'eve': 40}
['eve', 'bob', 'ann'] [40, 31, 25]
True True
(25, 'bob') ann
```

| Функция | Что делает |
|---|---|
| `enumerate(it, start=0)` | пары (номер, элемент) |
| `zip(a, b, …)` | кортежи из соседних элементов |
| `reversed(seq)`, `sorted(it)` | обратный порядок, новый отсортированный список |
| `map(f, it)`, `filter(f, it)` | ленивое преобразование и фильтрация |
| `sum`, `min`, `max`, `any`, `all` | агрегаты; `any`/`all` останавливаются досрочно |
| `iter`, `next(it, default)` | получить итератор, следующий элемент со значением по умолчанию |

## Частые ошибки

- Обходить итератор или генератор второй раз и получать пусто.
- Ожидать, что генераторная функция выполнится при вызове.
- `list(...)` большого генератора «на всякий случай» — теряется вся экономия памяти.
- Использовать `len()` или индекс у генератора.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md): свои итераторы, конвейеры, `itertools`
- [C#: LINQ](../../../csharp/modules/07-linq/basics.ru.md)

## Источники

- [Python Tutorial: Iterators](https://docs.python.org/3/tutorial/classes.html#iterators)
- [Python Tutorial: Generators](https://docs.python.org/3/tutorial/classes.html#generators)
- [Glossary: iterable, iterator, generator](https://docs.python.org/3/glossary.html#term-iterator)
- [Built-in Functions](https://docs.python.org/3/library/functions.html)
