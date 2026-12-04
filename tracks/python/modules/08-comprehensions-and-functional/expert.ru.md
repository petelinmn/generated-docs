---
title: "Comprehensions и функциональный стиль: экспертная теория"
lang: ru
track: python
kind: module
doc: expert
slug: 08-comprehensions-and-functional
part: 1
tags: [comprehensions,functional-programming,lambda,functools,higher-order-functions,memoization]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-04
---

# Comprehensions и функциональный стиль: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Примеры запускались на Python 3.15.2.

## Справочник

| Форма | Пример | Заметка |
|---|---|---|
| список | `[f(x) for x in it if p(x)]` | строит `list` сразу |
| словарь | `{k(x): v(x) for x in it}` | при одинаковых ключах побеждает последний |
| множество | `{f(x) for x in it}` | дубликаты убираются |
| генератор | `(f(x) for x in it)` | ленивый, один проход |
| несколько `for` | `[… for a in A for b in B]` | слева направо = внешний → внутренний |
| несколько `if` | `[… for x in it if p if q]` | то же, что `p and q` |
| асинхронное | `[x async for x in aiter()]` | только внутри `async def` |
| моржовый | `[y for x in it if (y := f(x))]` | переменная `y` видна снаружи включения |

| `functools` | Назначение |
|---|---|
| `partial`, `partialmethod` | зафиксировать аргументы |
| `reduce` | свёртка |
| `cache`, `lru_cache`, `cached_property` | мемоизация |
| `wraps`, `update_wrapper` | метаданные обёрток ([10 · Декораторы и замыкания](../10-decorators-and-closures/overview.ru.md)) |
| `singledispatch`, `singledispatchmethod` | диспетчеризация по типу |
| `total_ordering` | достроить операторы сравнения |
| `cmp_to_key` | старый компаратор → `key` |

## Внутреннее устройство

- **Встраивание включений (PEP 709, Python 3.12).** Раньше включение компилировалось во вложенную функцию и вызывалось; теперь списковые, словарные и множественные включения встраиваются в тело функции, а переменная цикла изолируется сохранением и восстановлением (`LOAD_FAST_AND_CLEAR`). Генераторные выражения по-прежнему отдельные функции:

```python
import dis

def f(xs):
    return [x * 2 for x in xs]

ops = [i.opname for i in dis.get_instructions(f)]
print("LOAD_FAST_AND_CLEAR" in ops, "MAKE_FUNCTION" in ops)
```

```text
True False
```

- Область видимости при этом сохранена: переменная включения не видна снаружи.
- **`lambda`** компилируется в обычный объект функции с именем `<lambda>`; отличие от `def` только синтаксическое.

## Подвохи

### Область видимости

```python
x = "outer"
squares = [x for x in range(3)]
print(x)                          # the loop variable does not leak (Python 3)

for y in range(3):
    pass
print(y)                          # a for loop variable does leak
```

```text
outer
2
```

### Включения в теле класса

```python
class Config:
    factor = 10
    values = [1, 2, 3]
    try:
        scaled = [v * factor for v in values]
    except NameError as e:
        error = str(e)

print(Config.error)
```

```text
name 'factor' is not defined
```

Первая итерируемая (`values`) вычисляется в области класса, а остальное — во вложенной области, которая не видит атрибуты класса. Вынесите вычисление в метод или используйте `Config.factor` после создания класса.

### lambda в цикле

```python
funcs = [lambda: i for i in range(3)]
print([f() for f in funcs])       # late binding: all see the last i

funcs = [lambda i=i: i for i in range(3)]
print([f() for f in funcs])       # a default argument captures the current value
```

```text
[2, 2, 2]
[0, 1, 2]
```

### Повторяющиеся ключи

```python
pairs = [("a", 1), ("b", 2), ("a", 3)]
print({k: v for k, v in pairs})          # the last value wins

from collections import defaultdict
groups = defaultdict(list)
for k, v in pairs:
    groups[k].append(v)
print(dict(groups))
```

```text
{'a': 3, 'b': 2}
{'a': [1, 3], 'b': [2]}
```

### cache и изменяемые аргументы

```python
from functools import cache

@cache
def total(items):
    return sum(items)

print(total((1, 2, 3)))
try:
    total([1, 2, 3])
except TypeError as e:
    print("TypeError:", e)
```

```text
6
TypeError: unhashable type: 'list'
```

Кэш использует аргументы как ключ словаря, поэтому они должны быть хэшируемыми. Ещё один риск: `cache` на методе держит ссылку на `self` и не даёт объекту освободиться.

### cached_property и изменения

```python
from functools import cached_property

class Report:
    def __init__(self, rows: list[int]) -> None:
        self.rows = rows

    @cached_property
    def total(self) -> int:
        print("  computing")
        return sum(self.rows)

r = Report([1, 2, 3])
print(r.total, r.total)
r.rows.append(4)
print(r.total)                    # stale: the cache does not know about the change
del r.total
print(r.total)
```

```text
  computing
6 6
6
  computing
10
```

### Скорость

```python
import timeit

setup = "data = list(range(10_000))"
loop = """
r = []
for x in data:
    r.append(x * 2)
"""
t_loop = min(timeit.repeat(loop, setup, number=300, repeat=5))
t_comp = min(timeit.repeat("[x * 2 for x in data]", setup, number=300, repeat=5))
t_map = min(timeit.repeat("list(map(lambda x: x * 2, data))", setup, number=300, repeat=5))
print("comprehension faster than loop:", t_comp < t_loop)
print("comprehension faster than map+lambda:", t_comp < t_map)
```

```text
comprehension faster than loop: True
comprehension faster than map+lambda: True
```

Включение быстрее цикла с `append`; `map` с `lambda` проигрывает включению из-за вызова функции на каждый элемент. `map` со встроенной функцией (`map(int, xs)`) бывает быстрее включения. Для больших объёмов чисел — NumPy ([18 · Производительность](../18-performance/overview.ru.md)).

## Компромиссы и альтернативы

- **Включение или цикл**: включение — для чистого построения коллекции; цикл — для побочных эффектов, `break`, сложной логики.
- **Включение или `map`/`filter`**: дело вкуса и читаемости; PEP 8 и сообщество обычно предпочитают включения.
- **`lambda` или `def`**: `lambda` — однострочник «на месте»; всё, что переиспользуется или требует документации, — `def`.
- **Функциональный стиль в Python** ограничен: нет оптимизации хвостовой рекурсии, `lambda` — одно выражение. Для конвейеров данных — генераторы и библиотеки вроде pandas/polars.

## Вопросы с собеседований

<details><summary>1. Чем списковое включение лучше цикла с `append`?</summary>

Короче, выражает намерение «построить коллекцию» и обычно быстрее: нет поиска и вызова метода `append` на каждой итерации.

→ [expert](expert.ru.md#скорость)

</details>

<details><summary>2. Где ставится условие в включении — до или после `for`?</summary>

Фильтр `if` — после `for`: `[x for x in xs if x > 0]`. Тернарное выражение для преобразования — до `for`: `[a if c else b for x in xs]`.

→ [basics](basics.ru.md#списковые-включения)

</details>

<details><summary>3. В каком порядке выполняются несколько `for` в включении?</summary>

Слева направо, как вложенные циклы: `[x for row in m for x in row]` — внешний цикл первым.

→ [advanced](advanced.ru.md#вложенные-включения)

</details>

<details><summary>4. Утекает ли переменная включения наружу?</summary>

Нет (с Python 3): у включения своя область видимости. Переменная обычного `for` остаётся после цикла.

→ [expert](expert.ru.md#область-видимости)

</details>

<details><summary>5. Почему `[lambda: i for i in range(3)]` возвращает функции, которые все дают 2?</summary>

Позднее связывание: `lambda` читает `i` в момент вызова, когда цикл уже закончен. Решение — аргумент по умолчанию `lambda i=i: i` или `functools.partial`.

→ [expert](expert.ru.md#lambda-в-цикле)

</details>

<details><summary>6. Когда использовать `map`/`filter`, а когда включения?</summary>

С готовой функцией (`map(int, xs)`) `map` короток; с `lambda` включение читается лучше. Оба варианта ленивые только у `map`/`filter` и генераторного выражения.

→ [basics](basics.ru.md#map-и-filter)

</details>

<details><summary>7. Что делает `functools.partial`?</summary>

Создаёт новый вызываемый объект с зафиксированной частью аргументов: `partial(int, base=16)`.

→ [advanced](advanced.ru.md#partial)

</details>

<details><summary>8. Чем `cache` отличается от `lru_cache`?</summary>

`cache` — неограниченный кэш (то же, что `lru_cache(maxsize=None)`); `lru_cache(maxsize=n)` вытесняет давно не использованные. Аргументы должны быть хэшируемыми.

→ [advanced](advanced.ru.md#cache-и-lru_cache)

</details>

<details><summary>9. Зачем моржовый оператор `:=` в включениях?</summary>

Вычислить значение один раз и использовать его и в фильтре, и в результате: `[m[1] for s in xs if (m := re.match(...))]`.

→ [advanced](advanced.ru.md#моржовый-оператор)

</details>

<details><summary>10. Почему включение в теле класса не видит атрибуты класса?</summary>

Область класса не видна во вложенных областях; во включении доступна только первая итерируемая (`values`), а `factor` — нет.

→ [expert](expert.ru.md#включения-в-теле-класса)

</details>

<details><summary>11. Что будет при повторяющихся ключах в словарном включении?</summary>

Побеждает последнее значение; для группировки — `defaultdict(list)`.

→ [expert](expert.ru.md#повторяющиеся-ключи)

</details>

<details><summary>12. Когда `cached_property` опасен?</summary>

Значение вычисляется один раз на объект и не обновляется при изменении данных — нужно сбрасывать через `del obj.attr`.

→ [expert](expert.ru.md#cached_property-и-изменения)

</details>


## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [C#: LINQ](../../../csharp/modules/07-linq/expert.ru.md)
- [JavaScript: замыкания и функциональный стиль](../../../javascript/modules/10-closures-and-functional/overview.ru.md)

## Источники

- [PEP 709: Inlined comprehensions](https://peps.python.org/pep-0709/)
- [Execution model: resolution of names (class scope)](https://docs.python.org/3/reference/executionmodel.html#resolution-of-names)
- [functools.cached_property](https://docs.python.org/3/library/functools.html#functools.cached_property)
- [Programming FAQ: lambdas defined in a loop](https://docs.python.org/3/faq/programming.html#why-do-lambdas-defined-in-a-loop-with-different-values-all-return-the-same-result)
