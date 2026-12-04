---
title: "Итераторы и генераторы: продвинутая теория"
lang: ru
track: python
kind: module
doc: advanced
slug: 07-iterators-and-generators
part: 1
tags: [iterators,generators,yield,lazy-evaluation,itertools,generator-expressions]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-04
---

# Итераторы и генераторы: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md). Примеры запускались на Python 3.15.2.

## Протокол итератора в своём классе

Классический способ — отдельный класс итератора с `__next__`:

```python
class Countdown:
    """An iterable: each for-loop gets a fresh iterator."""

    def __init__(self, start: int) -> None:
        self.start = start

    def __iter__(self):
        return CountdownIterator(self.start)


class CountdownIterator:
    def __init__(self, n: int) -> None:
        self.n = n

    def __iter__(self):
        return self

    def __next__(self) -> int:
        if self.n <= 0:
            raise StopIteration
        self.n -= 1
        return self.n + 1


c = Countdown(3)
print(list(c), list(c))
```

```text
[3, 2, 1] [3, 2, 1]
```

Контейнер возвращает **новый** итератор из `__iter__`, поэтому его можно обходить много раз. Если бы `Countdown` сам был итератором, второй `list(c)` вернул бы пусто.

Короче — сделать `__iter__` генератором:

```python
class Tree:
    def __init__(self, value, *children: "Tree") -> None:
        self.value, self.children = value, children

    def __iter__(self):                 # a generator method is the shortest __iter__
        yield self.value
        for child in self.children:
            yield from child            # delegate to the child's iterator


t = Tree(1, Tree(2, Tree(4)), Tree(3))
print(list(t), sum(t))
```

```text
[1, 2, 4, 3] 10
```

## yield from

```python
def inner():
    yield 1
    yield 2
    return "inner done"         # becomes the value of "yield from"


def outer():
    result = yield from inner()
    print("  got:", result)
    yield 3


print(list(outer()))
```

```text
  got: inner done
[1, 2, 3]
```

`yield from it` выдаёт все значения `it`, пробрасывает `send()`/`throw()` во вложенный генератор и возвращает значение его `return`. Это основа рекурсивных генераторов (обход дерева выше).

## Конвейеры генераторов

```python
from pathlib import Path

Path("access.log").write_text(
    "GET /home 200 12\nGET /api 500 340\nPOST /api 201 95\nGET /api 200 80\n",
    encoding="utf-8")


def read(path):
    with open(path, encoding="utf-8") as f:
        yield from f


def parse(lines):
    for line in lines:
        method, url, status, ms = line.split()
        yield {"url": url, "status": int(status), "ms": int(ms)}


def only(records, url):
    return (r for r in records if r["url"] == url)


api = only(parse(read("access.log")), "/api")   # nothing is read yet
print(sum(r["ms"] for r in api))                 # one pass, one line in memory at a time
```

```text
515
```

Каждый этап — генератор, принимающий итератор предыдущего. Данные текут по одной записи: память не зависит от размера файла, а этапы легко переставлять и тестировать по отдельности.

## itertools

```python
import itertools as it

print(list(it.islice(it.count(10, 5), 4)))                  # 10, 15, 20, 25
print(list(it.chain([1, 2], (3,), "ab")))
print(list(it.batched(range(7), 3)))                          # 3.12+
print(list(it.pairwise("abcd")))
print(list(it.accumulate([1, 2, 3, 4])))
print(list(it.takewhile(lambda x: x < 3, [1, 2, 5, 1])))
print(list(it.product("ab", repeat=2)))
print(list(it.combinations("abc", 2)))
print([(k, len(list(g))) for k, g in it.groupby("aaabbc")])
```

```text
[10, 15, 20, 25]
[1, 2, 3, 'a', 'b']
[(0, 1, 2), (3, 4, 5), (6,)]
[('a', 'b'), ('b', 'c'), ('c', 'd')]
[1, 3, 6, 10]
[1, 2]
[('a', 'a'), ('a', 'b'), ('b', 'a'), ('b', 'b')]
[('a', 'b'), ('a', 'c'), ('b', 'c')]
[('a', 3), ('b', 2), ('c', 1)]
```

| Функция | Назначение |
|---|---|
| `count`, `cycle`, `repeat` | бесконечные последовательности |
| `islice(it, start, stop, step)` | срез итератора |
| `chain(*its)`, `chain.from_iterable` | склеить итераторы |
| `batched(it, n)` | пачки по `n` (3.12+) |
| `pairwise(it)` | соседние пары (3.10+) |
| `accumulate(it, func)` | накопительные итоги |
| `takewhile`, `dropwhile`, `filterfalse`, `compress` | фильтрация |
| `groupby(it, key)` | группы **соседних** элементов |
| `product`, `permutations`, `combinations` | комбинаторика |
| `tee(it, n)` | несколько независимых копий итератора |
| `zip_longest` | `zip` до самого длинного |

```python
import itertools as it

source = iter(range(5))
a, b = it.tee(source, 2)        # two independent iterators over one source
print(list(a), list(b))
```

```text
[0, 1, 2, 3, 4] [0, 1, 2, 3, 4]
```

`tee` буферизует элементы, которые одна копия уже прочитала, а другая ещё нет. После `tee` исходный итератор не используйте.

## send и close

Генератор — не только источник: через `send()` в него можно передавать значения.

```python
def running_average():
    total = count = 0
    average = None
    while True:
        value = yield average   # receives what send() passes
        total += value
        count += 1
        average = total / count


avg = running_average()
next(avg)                       # "prime" the generator: run to the first yield
for v in (10, 20, 60):
    print(avg.send(v))
avg.close()
```

```text
10.0
15.0
30.0
```

`yield` — выражение: его значение — то, что пришло через `send`. Первый вызов — `next(gen)` (или `send(None)`), чтобы дойти до первого `yield`.

`close()` поднимает `GeneratorExit` в точке паузы, и выполняются `finally` и `with` внутри генератора:

```python
def numbers():
    try:
        for i in range(10):
            yield i
    finally:
        print("  cleanup")      # runs on close() or garbage collection


gen = numbers()
print(next(gen), next(gen))
gen.close()                     # raises GeneratorExit at the paused yield
print("closed")
```

```text
0 1
  cleanup
closed
```

Для генераторов, держащих ресурсы, используйте `contextlib.closing(gen)` или полное исчерпание — иначе очистка случится только при сборке мусора.

## Best practices

- Возвращайте из функций генераторы, когда данных много или они потоковые.
- Стройте обработку как конвейер маленьких генераторов.
- Делайте контейнеры итерируемыми через `__iter__` с `yield`.
- Используйте `itertools` вместо ручных циклов с индексами.
- Ресурсы внутри генератора — в `with`, а сам генератор — исчерпывайте или закрывайте.

## Связанные материалы

- [Базовая теория](basics.ru.md) · [Экспертная теория](expert.ru.md)
- [08 · Comprehensions и функциональный стиль](../08-comprehensions-and-functional/overview.ru.md)
- [14 · Asyncio](../14-asyncio/overview.ru.md) — асинхронные генераторы

## Источники

- [itertools](https://docs.python.org/3/library/itertools.html)
- [Yield expressions](https://docs.python.org/3/reference/expressions.html#yield-expressions)
- [PEP 380: Syntax for Delegating to a Subgenerator](https://peps.python.org/pep-0380/)
- [PEP 342: Coroutines via Enhanced Generators](https://peps.python.org/pep-0342/)
- [Functional Programming HOWTO: Generators](https://docs.python.org/3/howto/functional.html#generators)
