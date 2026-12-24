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
updated: 2026-12-24
---

# Comprehensions и функциональный стиль: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [03 · Управление потоком и функции](../03-control-flow-and-functions/overview.ru.md), [07 · Итераторы и генераторы](../07-iterators-and-generators/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

Большая часть кода обработки данных выглядит одинаково: пройти по коллекции, отобрать подходящие элементы, преобразовать их и собрать результат. Цикл `for` с `append` справляется, но занимает пять строк там, где мысль укладывается в одну. Модуль показывает, как записывать такие преобразования коротко и читаемо: включения (comprehensions), функции как значения и несколько стандартных помощников.

К концу модуля читатель умеет:

- писать списковые, словарные и множественные включения, в том числе с условием и вложенными циклами;
- сортировать и искать максимум по ключу через `key=` и `lambda`;
- передавать функции как аргументы и пользоваться `map`, `filter`, `any`, `all`, `next`;
- фиксировать часть аргументов через `functools.partial` и понимать, когда включение лучше цикла.

## Как устроены включения

Аналогия: включение — конвейер на фабрике. Сырьё (исходная коллекция) идёт по ленте, контролёр (`if`) отбраковывает негодное, станок (выражение) преобразует остальное, а в конце всё собирается в коробку нужного вида: список, словарь или множество.

```mermaid
flowchart LR
    S["исходная коллекция"] --> F{"if условие"}
    F -- нет --> X["отброшено"]
    F -- да --> T["выражение: преобразование"]
    T --> C["результат: list / dict / set"]
```

Определения:

- **Включение (comprehension)** — выражение, которое строит коллекцию из другой коллекции.
- **Функция высшего порядка** — функция, принимающая или возвращающая функции.
- **Анонимная функция (lambda)** — функция без имени, состоящая из одного выражения.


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

## Сценарий: отчёт по заказам

Исходные данные — заказы с позициями `(название, цена, количество)`. Нужно: итог по каждому заказу, оплаченные суммы по покупателям, список товаров, топ-заказ.

```python
from collections import defaultdict
from operator import itemgetter

orders = [
    {"id": 1, "customer": "ann", "items": [("mouse", 12.5, 2), ("cable", 3.0, 1)], "paid": True},
    {"id": 2, "customer": "bob", "items": [("monitor", 150.0, 1)], "paid": False},
    {"id": 3, "customer": "ann", "items": [("cable", 3.0, 4)], "paid": True},
]


def order_total(o):
    return sum(p * q for _, p, q in o["items"])


totals = {o["id"]: order_total(o) for o in orders}
print(totals)

paid_by_customer = defaultdict(float)
for o in orders:
    if o["paid"]:
        paid_by_customer[o["customer"]] += order_total(o)
print(dict(paid_by_customer))

all_names = [name for o in orders for name, _, _ in o["items"]]
print(all_names, sorted(set(all_names)))

top = sorted(orders, key=order_total, reverse=True)[0]["id"]
print(top, sorted(orders, key=itemgetter("customer", "id"))[0]["id"])
```

```text
{1: 28.0, 2: 150.0, 3: 12.0}
{'ann': 40.0}
['mouse', 'cable', 'monitor', 'cable'] ['cable', 'monitor', 'mouse']
2 1
```

### Разбор

- `order_total` использует генераторное выражение внутри `sum`: промежуточный список не создаётся.
- Словарное включение `{o["id"]: order_total(o) for o in orders}` — один проход, ключ и значение вычисляются вместе.
- Для суммирования по группам цикл с `defaultdict` понятнее включения: накопление состояния плохо ложится на выражение. Выбирайте включение, когда результат — прямое отображение или фильтрация исходных данных, и цикл — когда нужно накапливать.
- Вложенное включение `for o in orders for name, _, _ in o["items"]` читается слева направо так же, как два вложенных цикла: внешний цикл идёт первым. Результат — плоский список названий.
- `sorted(orders, key=order_total, reverse=True)` принимает функцию как значение; `itemgetter("customer", "id")` возвращает функцию, достающую кортеж полей, — заменяет `lambda` для простого доступа к ключам.

## Вложенные включения и оператор `:=`

```python
pairs = [(a, b) for a in "xy" for b in (1, 2)]
matrix = [[1, 2], [3, 4]]
transposed = [[row[i] for row in matrix] for i in range(2)]
print(pairs)
print(transposed)

if (n := len(orders)) > 2:
    print("many orders:", n)
print([y for x in range(5) if (y := x * x) > 3])
```

```text
[('x', 1), ('x', 2), ('y', 1), ('y', 2)]
[[1, 3], [2, 4]]
many orders: 3
[4, 9, 16]
```

Два `for` подряд дают декартово произведение пар. Включение во включении транспонирует матрицу. Оператор «морж» `:=` присваивает значение внутри выражения: `y := x * x` считается один раз и используется и в условии, и в результате. Больше двух уровней вложенности читаются плохо — тогда лучше цикл или вспомогательная функция.

## Фиксация аргументов: `functools.partial` и `reduce`

```python
from functools import partial, reduce


def add_tax(rate, price):
    return round(price * (1 + rate), 2)


vat20 = partial(add_tax, 0.2)
print(vat20(100), list(map(vat20, [10, 20])))
print(reduce(lambda acc, x: acc + x, [1, 2, 3, 4], 0), sum([1, 2, 3, 4]))
```

```text
120.0 [12.0, 24.0]
10 10
```

`partial(f, a)` создаёт новую функцию с уже подставленным первым аргументом: `vat20` — «налог 20 %» для передачи в `map`. `reduce` сворачивает последовательность в одно значение, но для суммы и максимума есть готовые `sum` и `max`, поэтому `reduce` нужен редко.

## Сортировка: устойчивость и составные ключи

Сортировка `sorted` **устойчива**: элементы с одинаковым ключом сохраняют исходный порядок. Это позволяет сортировать в несколько проходов: сначала по второстепенному признаку, затем по главному.

```python
rows = [("pen", "office", 1.5), ("cable", "tech", 3.0), ("lamp", "home", 30.0),
        ("mouse", "tech", 12.5), ("desk", "home", 90.0)]

by_price = sorted(rows, key=lambda r: r[2])
by_cat = sorted(by_price, key=lambda r: r[1])
print([r[0] for r in by_cat])
print(sorted(rows, key=lambda r: (r[1], -r[2]))[:2])

nums = [5, -3, 2, -8]
print(sorted(nums), sorted(nums, key=abs), max(nums, key=abs), min(nums, key=abs))
print(sorted(["b", "A", "c"], key=str.lower, reverse=True))
```

```text
['lamp', 'desk', 'pen', 'cable', 'mouse']
[('desk', 'home', 90.0), ('lamp', 'home', 30.0)]
[-8, -3, 2, 5] [2, -3, 5, -8] -8 2
['c', 'b', 'A']
```

### Разбор

- Сначала сортировка по цене, затем по категории: внутри каждой категории товары остались упорядочены по цене (`lamp` дешевле `desk`, `cable` дешевле `mouse`), потому что вторая сортировка не меняет порядок равных элементов.
- Составной ключ `(r[1], -r[2])` сортирует по категории по возрастанию, а внутри — по цене по убыванию: знак минус «переворачивает» число. Для строк так сделать нельзя — для них используют два прохода или `reverse=True` на последнем.
- `key=abs` сортирует по модулю, но возвращает исходные элементы (с их знаком): `key` только вычисляет, по чему сравнивать.
- `reverse=True` обращает порядок, при этом равные элементы сохраняют исходный относительный порядок.

## Читаемость превыше краткости

Включение хорошо, пока читается как предложение: «для каждого заказа взять его итог». Как только появляются несколько условий, вложенные циклы и побочные переменные, оно превращается в головоломку:

```python
bad = [(x, y) for x in range(4) for y in range(4) if x != y if (x + y) % 2 == 0 if x < y]


def good():
    result = []
    for x in range(4):
        for y in range(x + 1, 4):
            if (x + y) % 2 == 0:
                result.append((x, y))
    return result


print(bad)
print(good() == bad)
```

```text
[(0, 2), (1, 3)]
True
```

Обе записи дают одинаковый результат, но вторая сразу показывает, что `y` начинается с `x + 1` (поэтому проверки `x != y` и `x < y` избыточны). Практические правила:

- одно включение — не более одного-двух условий и двух `for`;
- если для включения приходится придумывать комментарий, лучше цикл или вспомогательная функция с именем;
- не пишите включение ради побочного эффекта: `[print(x) for x in xs]` создаёт ненужный список — здесь нужен обычный `for`;
- пустые коллекции в `max` и `min` вызывают ошибку: безопасная форма — `max(items, default=None)`.

## Ловушки замыканий и область видимости включений

```python
fns = [lambda: i for i in range(3)]
print([f() for f in fns])
fns2 = [lambda i=i: i for i in range(3)]
print([f() for f in fns2])
x = 10
print([x for x in range(3)], x)
```

```text
[2, 2, 2]
[0, 1, 2]
10
```

- Все `lambda` в первом списке читают переменную `i` в момент вызова, а не создания; к тому времени цикл закончился, и `i == 2`. Значение фиксируют аргументом по умолчанию (`i=i`).
- Переменная включения живёт только внутри него: внешний `x` остался `10`, включение не «протекло» наружу.

## Когда что использовать

| Задача | Выбор | Почему |
|---|---|---|
| преобразовать и/или отфильтровать коллекцию | включение | короче и читаемее цикла |
| накопление, счётчики, несколько результатов за проход | цикл `for` | состояние проще вести явно |
| готовая функция без `lambda` | `map(int, items)` | кратко |
| простая сортировка или поиск максимума | `key=` с `lambda` или `itemgetter` | одна функция вместо кода сравнения |
| ленивый конвейер большого потока | генераторное выражение | не создаёт список |
| первое подходящее значение | `next(выражение, None)` | остановка на первом |
| проверить условие для всех/хотя бы одного | `all` / `any` | читается как фраза |

Сравнение с другими языками: включения Python соответствуют `Select`/`Where` в LINQ ([C#](../../../csharp/modules/07-linq/basics.ru.md)) и цепочкам `map`/`filter` в JavaScript. Отличие: в Python обычно выбирают включение, а не цепочку методов, и результат — настоящая коллекция, а не отложенный запрос (ленивость включается генераторным выражением).

## Попробуйте сами

1. Перепишите `totals` циклом `for` и сравните с включением. Что понятнее?
2. Как получить словарь «покупатель → число заказов» из `orders`?
3. Что выведет `[x for x in range(5) if x % 2 if x > 1]`?
4. Почему `all([])` возвращает `True`, а `any([])` — `False`?

<details>
<summary>Ответы</summary>

1. Цикл: `totals = {}` и `totals[o["id"]] = order_total(o)` в `for` — тот же результат за три строки. Включение короче; выбор — вопрос читаемости.
2. `{c: sum(1 for o in orders if o["customer"] == c) for c in {o["customer"] for o in orders}}` даёт `{'ann': 2, 'bob': 1}`; для больших данных нагляднее `collections.Counter(o["customer"] for o in orders)`.
3. `[3]`: два `if` подряд работают как `and`: нужны нечётные и больше 1; в диапазоне 0–4 это только `3`.
4. `all` проверяет «нет ни одного нарушителя» — для пустой последовательности это верно; `any` ищет «есть хотя бы один подходящий» — в пустой его нет.

</details>

## Частые ошибки

- Включение ради побочных эффектов: `[print(x) for x in xs]` — создаёт ненужный список.
- Слишком длинное включение в одну строку с несколькими условиями.
- `list(map(lambda x: …, xs))` там, где включение проще.
- Путать позицию `if`-фильтра и тернарного выражения.

## Итоги

- Включение строит `list`, `dict` или `set` из другой коллекции: `[выражение for x in it if условие]`.
- Для накопления состояния и нескольких результатов за проход лучше цикл.
- Функции — значения: их передают в `sorted`, `max`, `map`, `filter` через `key=`; `partial` фиксирует часть аргументов.
- `any`, `all`, `next(…, default)` выражают проверки и поиск первого подходящего без явного цикла.
- Переменная включения не протекает наружу; значения в `lambda` читаются в момент вызова.

**Дальше:** функции можно не только передавать, но и оборачивать другими функциями, добавляя поведение (логирование, кэш, проверки). [Модуль 10](../10-decorators-and-closures/overview.ru.md) объясняет замыкания и декораторы; прежде в [модуле 09](../09-type-hints/basics.ru.md) разбираются аннотации типов, которые описывают, какие значения принимают и возвращают такие функции.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md): вложенные включения, `functools`, `operator`
- [C#: LINQ](../../../csharp/modules/07-linq/basics.ru.md) — `Select`/`Where` против включений

## Источники

- [Python Tutorial: List Comprehensions](https://docs.python.org/3/tutorial/datastructures.html#list-comprehensions)
- [Displays for lists, sets and dictionaries](https://docs.python.org/3/reference/expressions.html#displays-for-lists-sets-and-dictionaries)
- [Lambdas](https://docs.python.org/3/reference/expressions.html#lambda)
- [Sorting Techniques](https://docs.python.org/3/howto/sorting.html)
