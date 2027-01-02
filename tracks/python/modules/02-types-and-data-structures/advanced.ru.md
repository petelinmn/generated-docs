---
title: "Типы и структуры данных: продвинутая теория"
lang: ru
track: python
kind: module
doc: advanced
slug: 02-types-and-data-structures
part: 1
tags: [mutability, shallow-copy, deep-copy, identity, equality, hashable]
versions: "Python 3.12+ (examples: 3.15)"
status: verified
updated: 2027-01-02
---

# Типы и структуры данных: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md): типы, ссылки и копии там уже разобраны. Здесь — приёмы, которые делают код короче и быстрее: срезы, сортировка по ключу, модуль `collections`, деньги, текст и байты.

## Срезы как инструмент изменения

Срез справа от `=` читает часть списка, слева — заменяет её:

```python
stock = ["mouse", "cable", "monitor", "desk", "lamp"]
print(stock[1:3], stock[:2], stock[-2:], stock[::2])
stock[1:3] = ["hub"]            # replace a range: the length may change
print(stock)
del stock[-1]
print(stock, stock[10:20])      # a slice never raises IndexError
```

```text
['cable', 'monitor'] ['mouse', 'cable'] ['desk', 'lamp'] ['mouse', 'monitor', 'lamp']
['mouse', 'hub', 'desk', 'lamp']
['mouse', 'hub', 'desk'] []
```

Длина замены не обязана совпадать с длиной среза: на место двух элементов встал один. Срез за границами возвращает пустой список, а индекс за границами — `IndexError`.

## Сортировка по ключу

Параметр `key` принимает функцию, которая для каждого элемента возвращает значение для сравнения:

```python
orders = [("Ann", 30), ("Bob", 50), ("Cid", 30), ("Dan", 50)]
by_total = sorted(orders, key=lambda order: order[1], reverse=True)
print(by_total)
print(sorted(orders, key=lambda order: (-order[1], order[0])))
print(max(orders, key=lambda order: order[1]))
```

```text
[('Bob', 50), ('Dan', 50), ('Ann', 30), ('Cid', 30)]
[('Bob', 50), ('Dan', 50), ('Ann', 30), ('Cid', 30)]
('Bob', 50)
```

- Сортировка **стабильна**: элементы с равным ключом остаются в исходном порядке. Поэтому Bob стоит раньше Dan, а Ann раньше Cid.
- Кортеж в роли ключа сортирует по нескольким полям. Минус перед числом разворачивает порядок только этого поля.
- `min` и `max` принимают тот же `key`.

## Модуль collections

Четыре структуры, которые заменяют ручной код:

| Тип | Задача | Вместо чего |
|---|---|---|
| `defaultdict` | группировка | `if key not in d: d[key] = []` |
| `Counter` | подсчёт | цикл с `get(key, 0) + 1` |
| `deque` | очередь, последние N элементов | `list.pop(0)` |
| `namedtuple` | запись с именами полей | кортеж с индексами |

```python
from collections import Counter, defaultdict, deque, namedtuple

sales = [("mouse", "north"), ("cable", "south"), ("mouse", "south"), ("mouse", "north")]

by_region = defaultdict(list)
for product, region in sales:
    by_region[region].append(product)
print(dict(by_region))

counts = Counter(product for product, _ in sales)
print(counts, counts["desk"], counts.most_common(1))

recent = deque(maxlen=2)
for product, _ in sales:
    recent.append(product)
print(recent)

Price = namedtuple("Price", ["amount", "currency"])
price = Price(12.5, "EUR")
print(price.amount, price[1], price._replace(amount=10))
```

```text
{'north': ['mouse', 'mouse'], 'south': ['cable', 'mouse']}
Counter({'mouse': 3, 'cable': 1}) 0 [('mouse', 3)]
deque(['mouse', 'mouse'], maxlen=2)
12.5 EUR Price(amount=10, currency='EUR')
```

- `defaultdict(list)` сам создаёт пустой список при первом обращении к ключу. Обращение на чтение тоже создаёт ключ: для проверки используют `in` или `get`.
- `Counter` для отсутствующего ключа возвращает `0` и не создаёт его.
- `deque` добавляет и удаляет с обоих концов за O(1); `list.pop(0)` сдвигает все элементы. С `maxlen` старые элементы вытесняются.
- `namedtuple` остаётся кортежем. Для новых классов с типами обычно удобнее `dataclass` ([модуль 05](../05-oop/basics.ru.md)).

## Словари: слияние, обход, представления

```python
defaults = {"currency": "EUR", "limit": 20}
user = {"limit": 50}
print(defaults | user, {**defaults, **user})

stock = {"mouse": 9, "cable": 0, "desk": 0}
try:
    for name in stock:
        if stock[name] == 0:
            del stock[name]
except RuntimeError as error:
    print("RuntimeError:", error)

stock = {"mouse": 9, "cable": 0, "desk": 0}
print({name: qty for name, qty in stock.items() if qty})

names = stock.keys()            # a view, not a copy
stock["lamp"] = 3
print(names, names & {"lamp", "hub"})
```

```text
{'currency': 'EUR', 'limit': 50} {'currency': 'EUR', 'limit': 50}
RuntimeError: dictionary changed size during iteration
{'mouse': 9}
dict_keys(['mouse', 'cable', 'desk', 'lamp']) {'lamp'}
```

- При слиянии побеждает правый операнд.
- Удалять или добавлять ключи во время обхода нельзя. Решение — построить новый словарь или обходить копию: `for name in list(stock)`.
- `keys()`, `values()` и `items()` возвращают **представления** (views): они видят последующие изменения словаря. `keys()` поддерживает операции множеств.

## Множества в задачах

```python
cart = {"mouse", "cable", "gift-card"}
in_stock = {"mouse", "cable", "desk"}
print(sorted(cart - in_stock), cart <= in_stock, sorted(cart ^ in_stock))

seen = set()
unique = [x for x in ["b", "a", "b", "c", "a"] if not (x in seen or seen.add(x))]
print(unique, list(dict.fromkeys(["b", "a", "b", "c", "a"])))
```

```text
['gift-card'] False ['desk', 'gift-card']
['b', 'a', 'c'] ['b', 'a', 'c']
```

`<=` проверяет, что всё содержимое корзины есть на складе. Повторы с сохранением порядка убирает `dict.fromkeys`: словарь помнит порядок вставки, а множество — нет.

## Сколько стоят операции

| Операция | `list` | `deque` | `dict`, `set` |
|---|---|---|---|
| доступ по индексу или ключу | O(1) | O(n) в середине | O(1) в среднем |
| добавить в конец | O(1) амортизированно | O(1) | O(1) в среднем |
| добавить или удалить в начале | O(n) | O(1) | — |
| `x in container` | O(n) | O(n) | O(1) в среднем |
| `len()` | O(1) | O(1) | O(1) |
| сортировка | O(n log n) | — | через `sorted` |

```python
import timeit

ids = list(range(100_000))
id_set = set(ids)
slow = timeit.timeit(lambda: 99_999 in ids, number=100)
fast = timeit.timeit(lambda: 99_999 in id_set, number=100)
print("set is at least 1000 times faster:", slow > fast * 1000)
```

```text
set is at least 1000 times faster: True
```

Если проверка `in` стоит внутри цикла по большому набору, список превращают в множество один раз перед циклом. Обозначение O(n) разобрано в модуле [анализ сложности](../../../algorithms/modules/01-complexity-analysis/overview.ru.md).

## Деньги и дробные числа

```python
from decimal import ROUND_HALF_UP, Decimal

price = Decimal("19.99")
total = price * 3 * (1 - Decimal("0.15"))
print(total, total.quantize(Decimal("0.01"), rounding=ROUND_HALF_UP))
print(Decimal(0.1))
print(0.1 * 3, Decimal("0.1") * 3)
```

```text
50.9745 50.97
0.1000000000000000055511151231257827021181583404541015625
0.30000000000000004 0.3
```

- `Decimal` создают из строки. `Decimal(0.1)` переносит в точное число всю ошибку двоичного представления.
- `quantize` округляет до нужного числа знаков явным правилом. По умолчанию действует `ROUND_HALF_EVEN` — «банковское» округление.
- `float` ошибается уже на `0.1 * 3`. Деньги хранят в `Decimal` или в целых копейках.

Для измерений и расчётов, где точное равенство не нужно, сравнивают с допуском:

```python
import math

print(0.1 + 0.2 == 0.3, math.isclose(0.1 + 0.2, 0.3))
print(math.isclose(1e-12, 0.0), math.isclose(1e-12, 0.0, abs_tol=1e-9))
```

```text
False True
False True
```

Относительный допуск бесполезен рядом с нулём: там нужен `abs_tol`.

## Текст и байты

`str` — символы Unicode, `bytes` — то, что лежит в файле или идёт по сети. Между ними всегда стоит кодировка:

```python
text = "Café №5"
data = text.encode("utf-8")
print(len(text), len(data), data)
print(data.decode("utf-8") == text)
try:
    data.decode("ascii")
except UnicodeDecodeError as error:
    print(type(error).__name__, error.start)
print(data.decode("ascii", errors="replace"))
```

```text
7 10 b'Caf\xc3\xa9 \xe2\x84\x965'
True
UnicodeDecodeError 3
Caf�� ���5
```

Число символов и число байтов различаются: `é` занимает в UTF-8 два байта, `№` — три. Ошибка `UnicodeDecodeError` означает, что байты читают не той кодировкой. `errors="replace"` подходит для логов, но не для данных: исходный текст теряется.

## Форматирование

```python
name, qty, price = "Mouse", 3, 1234.5
print(f"|{name:<8}|{name:>8}|{name:^8}|{name:*^9}|")
print(f"{price:,.2f} {price:.1e} {0.256:.1%} {qty:03d} {255:#x} {5:b}")
print(f"{qty=} {name!r}")
width = 10
print(f"{price:{width}.1f}")
```

```text
|Mouse   |   Mouse| Mouse  |**Mouse**|
1,234.50 1.2e+03 25.6% 003 0xff 101
qty=3 'Mouse'
    1234.5
```

После двоеточия: заполнитель и выравнивание (`<`, `>`, `^`), ширина, разделитель тысяч, точность, тип. `{qty=}` печатает и выражение, и значение — удобно при отладке. Ширину можно подставить вложенными скобками.

## Изменить копию, не трогая оригинал

```python
import copy

order = {"id": 1, "items": ["mouse"]}
shallow = {**order, "id": 2}
shallow["items"].append("cable")
print(order)

fixed = {**order, "id": 3, "items": [*order["items"], "desk"]}
print(order["items"], fixed["items"])
print(copy.deepcopy(order)["items"] is order["items"])
```

```text
{'id': 1, 'items': ['mouse', 'cable']}
['mouse', 'cable'] ['mouse', 'cable', 'desk']
False
```

`{**order, "id": 2}` — поверхностная копия: список позиций остался общим, и добавление видно в исходном заказе. Во втором случае изменяемое поле собрано заново. `deepcopy` надёжен, но медленнее: он обходит весь граф объектов.

## Частые ошибки

- ❌ `[[0] * 3] * 2` для таблицы → ✅ `[[0] * 3 for _ in range(2)]`: в первом случае обе строки — один и тот же список.
- ❌ `list.pop(0)` в цикле обработки очереди → ✅ `deque.popleft()`.
- ❌ Удалять элементы списка при обходе → ✅ собрать новый список: иначе обход пропускает соседей удалённых.
- ❌ Склеивать длинный текст через `+=` в цикле → ✅ накопить список и вызвать `"".join(parts)`.
- ❌ `Decimal(19.99)` → ✅ `Decimal("19.99")`.
- ❌ Проверять пустоту через `len(items) == 0` → ✅ `if not items`; но `0` и `None` тоже ложны, поэтому отсутствие значения проверяют через `is None`.

## Связанные материалы

- Глубже: [экспертная теория](expert.ru.md) — справочник методов, устройство списка и словаря.
- Записи с именами полей: [классы и dataclass](../05-oop/overview.ru.md).
- Генераторы списков и словарей: [модуль 08](../08-comprehensions-and-functional/overview.ru.md).
- Очередь с приоритетом поверх списка: [кучи](../../../algorithms/modules/07-heaps-and-priority-queues/overview.ru.md).
- Аналог в JavaScript: [типы и значения](../../../javascript/modules/02-types-and-values/overview.ru.md).

## Источники

- [collections — Container datatypes](https://docs.python.org/3/library/collections.html)
- [Sorting Techniques](https://docs.python.org/3/howto/sorting.html)
- [decimal](https://docs.python.org/3/library/decimal.html)
- [Unicode HOWTO](https://docs.python.org/3/howto/unicode.html)
- [Format Specification Mini-Language](https://docs.python.org/3/library/string.html#format-specification-mini-language)
- [TimeComplexity — Python Wiki](https://wiki.python.org/moin/TimeComplexity)
