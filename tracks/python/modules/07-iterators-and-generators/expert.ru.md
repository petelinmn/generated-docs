---
title: "Итераторы и генераторы: экспертная теория"
lang: ru
track: python
kind: module
doc: expert
slug: 07-iterators-and-generators
part: 1
tags: [iterators,generators,yield,lazy-evaluation,itertools,generator-expressions]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-04
---

# Итераторы и генераторы: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Примеры запускались на Python 3.15.2.

## Справочник

| Протокол / ABC (`collections.abc`) | Методы |
|---|---|
| `Iterable` | `__iter__` |
| `Iterator` | `__iter__`, `__next__` |
| `Reversible` | `__reversed__` |
| `Generator` | `send`, `throw`, `close` + `Iterator` |
| `AsyncIterable` / `AsyncIterator` / `AsyncGenerator` | `__aiter__`, `__anext__`, `asend`, `athrow`, `aclose` |

```python
from collections.abc import Iterable, Iterator, Generator


def gen():
    yield 1


g = gen()
print(isinstance([1], Iterable), isinstance([1], Iterator))
print(isinstance(g, Iterator), isinstance(g, Generator))
print([m for m in ("send", "throw", "close", "gi_frame") if hasattr(g, m)])
```

```text
True False
True True
['send', 'throw', 'close', 'gi_frame']
```

| Метод генератора | Действие |
|---|---|
| `next(g)` / `g.send(None)` | выполнить до следующего `yield` |
| `g.send(v)` | возобновить, `yield` вернёт `v` |
| `g.throw(exc)` | поднять исключение в точке паузы |
| `g.close()` | поднять `GeneratorExit`; если генератор выдал значение — `RuntimeError` |

| Функция | Особенность |
|---|---|
| `iter(obj)` | `__iter__`, а если его нет — старый протокол `__getitem__` с индексами 0, 1, 2… |
| `iter(callable, sentinel)` | вызывать, пока не вернётся `sentinel` |
| `next(it, default)` | вернуть `default` вместо `StopIteration` |
| `zip(..., strict=True)` | `ValueError` при разной длине (3.10+) |
| `map(f, *its, strict=True)` | то же для `map` (3.14+) |

Старый протокол последовательности и форма с «стражем»:

```python
class Squares:
    def __getitem__(self, i: int) -> int:     # the old sequence protocol
        if i >= 4:
            raise IndexError(i)
        return i * i


print(list(Squares()), 9 in Squares())
```

```text
[0, 1, 4, 9] True
```

```python
import io

stream = io.StringIO("abcdefgh")
for chunk in iter(lambda: stream.read(3), ""):   # call until it returns the sentinel
    print(chunk)
```

```text
abc
def
gh
```

## Внутреннее устройство

- **Генератор** хранит свой кадр (frame): локальные переменные и позицию в байт-коде. `next()` возобновляет кадр до следующего `yield`, затем кадр снова приостанавливается.
- В байт-коде это видно как `RETURN_GENERATOR` в начале, `YIELD_VALUE` и `RESUME` после каждой точки паузы:

```python
import dis


def gen():
    x = yield 1
    yield x


dis.dis(gen)
```

```text
   4           RETURN_GENERATOR
               POP_TOP
       L1:     RESUME                   0

   5           LOAD_SMALL_INT           1
               YIELD_VALUE              0
               RESUME                   9
               STORE_FAST               0 (x)

   6           LOAD_FAST_BORROW         0 (x)
               YIELD_VALUE              0
               RESUME                   9
               POP_TOP
               LOAD_COMMON_CONSTANT     7 (None)
               RETURN_VALUE

  --   L2:     CALL_INTRINSIC_1         3 (INTRINSIC_STOPITERATION_ERROR)
               RERAISE                  1
ExceptionTable:
  L1 to L2 -> L2 [0] lasti
```

- **Состояния** генератора:

```python
import inspect


def gen():
    yield 1


g = gen()
print(inspect.getgeneratorstate(g))
next(g)
print(inspect.getgeneratorstate(g))
for _ in g:
    pass
print(inspect.getgeneratorstate(g))
```

```text
GEN_CREATED
GEN_SUSPENDED
GEN_CLOSED
```

- `StopIteration.value` содержит значение `return` генератора — так `yield from` получает результат.
- `async def` + `yield` даёт асинхронный генератор; корутины `async def` исторически выросли из генераторов (PEP 342 → PEP 492).

## Подвохи

### Исчерпание итератора

```python
nums = (x for x in range(5))
print(3 in nums)        # consumes 0..3
print(list(nums))       # only what is left
print(sum(nums))        # already empty
```

```text
True
[4]
0
```

`in`, `sum`, `list`, `max` потребляют итератор. Если данные нужны дважды — сохраните их в список или создайте генератор заново.

### Позднее связывание

```python
values = [1, 2, 3]
gen = (v * 10 for v in values)
values.append(4)                # the generator is evaluated later
print(list(gen))

factor = 10
gen2 = (v * factor for v in [1, 2])
factor = 100                    # free variables are looked up at iteration time
print(list(gen2))
```

```text
[10, 20, 30, 40]
[100, 200]
```

Генераторное выражение вычисляет первый `for` (источник) сразу, а остальное — при обходе. Изменения списка и свободных переменных до обхода видны.

### StopIteration внутри генератора

```python
def first(it):
    return next(it)             # StopIteration leaks into the generator below


def firsts(lists):
    for lst in lists:
        yield first(iter(lst))


try:
    print(list(firsts([[1], [], [3]])))
except RuntimeError as e:
    print("RuntimeError:", e)
```

```text
RuntimeError: generator raised StopIteration
```

`next()` на пустом итераторе поднял `StopIteration` внутри генератора. С PEP 479 он превращается в `RuntimeError`: иначе внешний `list()` молча оборвался бы. Используйте `next(it, default)`.

### groupby без сортировки

```python
import itertools as it

words = ["apple", "bob", "avocado", "banana"]
print([(k, list(g)) for k, g in it.groupby(words, key=lambda w: w[0])])
words.sort(key=lambda w: w[0])
print([(k, list(g)) for k, g in it.groupby(words, key=lambda w: w[0])])
```

```text
[('a', ['apple']), ('b', ['bob']), ('a', ['avocado']), ('b', ['banana'])]
[('a', ['apple', 'avocado']), ('b', ['bob', 'banana'])]
```

### zip молча обрезает

```python
print(list(zip([1, 2, 3], "ab")))         # silently truncated
try:
    list(zip([1, 2, 3], "ab", strict=True))
except ValueError as e:
    print("ValueError:", e)
```

```text
[(1, 'a'), (2, 'b')]
ValueError: zip() argument 2 is shorter than argument 1
```

### Изменение коллекции при обходе

```python
d = {"a": 1, "b": 2}
try:
    for k in d:
        d[k + k] = 0
except RuntimeError as e:
    print("RuntimeError:", e)

nums = [2, 4, 6, 7]
for n in nums:
    if n % 2 == 0:
        nums.remove(n)          # skips the element after the removed one
print(nums)
```

```text
RuntimeError: dictionary changed size during iteration
[4, 7]
```

Словарь запрещает изменение размера во время обхода; список позволяет, но элементы пропускаются. Обходите копию (`list(d)`, `nums[:]`) или стройте новую коллекцию.

## Компромиссы и альтернативы

- **Генератор или список**: генератор экономит память и время до первого результата; список даёт повторный обход, `len` и индексы, а при небольших данных часто быстрее.
- **Генератор или класс-итератор**: генератор короче; класс нужен, когда у итератора есть дополнительное состояние или методы (`reset`, `peek`).
- **`send()`-корутины** сегодня почти не пишут вручную: для конкурентности есть `async`/`await` ([14 · Asyncio](../14-asyncio/overview.ru.md)).
- **`itertools` или pandas/polars**: для табличных данных и векторных операций — библиотеки анализа ([21 · Анализ данных](../21-data-analysis/overview.ru.md)).

## Вопросы с собеседований

<details><summary>1. Чем итерируемый объект отличается от итератора?</summary>

Итерируемый объект (`list`, `str`, `dict`) умеет выдавать итератор через `__iter__`, и его можно обходить много раз. Итератор — объект с `__next__`, который помнит позицию; он исчерпывается один раз, а `iter(it) is it`.

→ [basics](basics.ru.md#итерируемый-объект-и-итератор)

</details>

<details><summary>2. Что происходит при вызове генераторной функции?</summary>

Тело не выполняется: возвращается объект-генератор. Код идёт до первого `yield` только при первом `next()`.

→ [basics](basics.ru.md#генераторные-функции)

</details>

<details><summary>3. Как завершается итерация?</summary>

`__next__` поднимает `StopIteration`; `for` перехватывает его и выходит из цикла. В генераторе — выход из функции или `return`.

→ [basics](basics.ru.md#как-работает-for)

</details>

<details><summary>4. Чем генераторное выражение лучше списка?</summary>

Значения считаются лениво, по одному: память O(1) вместо O(n), можно остановиться раньше. Минус — обходится один раз, нет `len` и индексов.

→ [basics](basics.ru.md#генераторные-выражения)

</details>

<details><summary>5. Что делает `yield from`?</summary>

Делегирует итерацию вложенному итератору, пробрасывает `send`/`throw` и возвращает значение `return` вложенного генератора.

→ [advanced](advanced.ru.md#yield-from)

</details>

<details><summary>6. Зачем «запускать» генератор перед `send`?</summary>

Первый `send` должен прийти, когда генератор стоит на `yield`; до этого допустим только `send(None)`/`next()`, иначе `TypeError`.

→ [advanced](advanced.ru.md#send-и-close)

</details>

<details><summary>7. Что произойдёт с `StopIteration`, вылетевшим внутри генератора?</summary>

С PEP 479 (Python 3.7) он превращается в `RuntimeError`, чтобы не обрывать внешнюю итерацию молча.

→ [expert](expert.ru.md#stopiteration-внутри-генератора)

</details>

<details><summary>8. Почему `itertools.groupby` выдал повторяющиеся ключи?</summary>

Он группирует только соседние элементы; данные нужно сначала отсортировать по тому же ключу.

→ [expert](expert.ru.md#groupby-без-сортировки)

</details>

<details><summary>9. Когда выполняется `finally` в генераторе?</summary>

При исчерпании, при `close()` (в точке `yield` поднимается `GeneratorExit`) или при сборке мусора незавершённого генератора.

→ [advanced](advanced.ru.md#send-и-close)

</details>

<details><summary>10. Почему `zip` опасен для данных разной длины?</summary>

Он молча обрезает по самому короткому; `zip(..., strict=True)` (3.10+) поднимает `ValueError`.

→ [expert](expert.ru.md#zip-молча-обрезает)

</details>

<details><summary>11. Как сделать класс итерируемым проще всего?</summary>

Сделать `__iter__` генераторным методом с `yield`: каждый `for` получит новый итератор.

→ [advanced](advanced.ru.md#протокол-итератора-в-своём-классе)

</details>

<details><summary>12. Что выведет `list(gen)` после `x in gen`?</summary>

Только элементы после найденного: `in` потребляет итератор до совпадения.

→ [expert](expert.ru.md#исчерпание-итератора)

</details>


## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [C#: LINQ](../../../csharp/modules/07-linq/expert.ru.md)
- [17 · Модель данных и внутренности](../17-data-model-internals/overview.ru.md)

## Источники

- [collections.abc](https://docs.python.org/3/library/collections.abc.html)
- [Generator-iterator methods](https://docs.python.org/3/reference/expressions.html#generator-iterator-methods)
- [PEP 479: Change StopIteration handling inside generators](https://peps.python.org/pep-0479/)
- [iter()](https://docs.python.org/3/library/functions.html#iter)
- [inspect.getgeneratorstate](https://docs.python.org/3/library/inspect.html#inspect.getgeneratorstate)
- [itertools.groupby](https://docs.python.org/3/library/itertools.html#itertools.groupby)
