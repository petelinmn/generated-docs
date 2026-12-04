---
title: "Упражнения: Comprehensions и функциональный стиль"
lang: ru
track: python
kind: module
doc: exercises
slug: 08-comprehensions-and-functional
part: 1
tags: [comprehensions,functional-programming,lambda,functools,higher-order-functions,memoization]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-04
---

# Упражнения: Comprehensions и функциональный стиль

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском на Python 3.15.

## 1. 🟢 Частоты слов

**Задача:** по тексту постройте словарь «слово → длина» для слов длиннее 3 букв (в нижнем регистре, без знаков препинания) и множество первых букв.

**Ожидаемый результат:** `{'python': 6, 'makes': 5, 'simple': 6, 'things': 6, 'easy': 4}` и `['e', 'm', 'p', 's', 't']`.

<details><summary>Подсказка</summary>

`w.strip('.,!').lower()`.

</details>

<details><summary>Решение</summary>

```python
text = "Python makes simple things easy, and it is fun!"
words = [w.strip(".,!?:").lower() for w in text.split()]
lengths = {w: len(w) for w in words if len(w) > 3}
print(lengths)
print(sorted({w[0] for w in lengths}))
```

```text
{'python': 6, 'makes': 5, 'simple': 6, 'things': 6, 'easy': 4}
['e', 'm', 'p', 's', 't']
```

</details>

## 2. 🟡 Топ по полю

**Задача:** из списка словарей заказов получите имена трёх клиентов с наибольшей суммой заказов (сумма по клиенту), используя `defaultdict`, `sorted` и `itemgetter`.

**Ожидаемый результат:** `['eve', 'ann', 'bob']`.

<details><summary>Подсказка</summary>

Сначала сгруппируйте суммы, потом `sorted(totals.items(), key=itemgetter(1), reverse=True)[:3]`.

</details>

<details><summary>Решение</summary>

```python
from collections import defaultdict
from operator import itemgetter

orders = [
    {"customer": "ann", "total": 40}, {"customer": "bob", "total": 25},
    {"customer": "eve", "total": 90}, {"customer": "ann", "total": 30},
    {"customer": "max", "total": 10}, {"customer": "bob", "total": 5},
]
totals = defaultdict(int)
for o in orders:
    totals[o["customer"]] += o["total"]
top = sorted(totals.items(), key=itemgetter(1), reverse=True)[:3]
print([name for name, _ in top])
```

```text
['eve', 'ann', 'bob']
```

</details>

## 3. 🟡 Валидаторы как данные

**Задача:** словарь «имя правила → функция» проверяет пароль; функция `check(password)` возвращает список нарушенных правил включением.

**Ожидаемый результат:** `['digit', 'upper']` для `secretpass`, `[]` для `Secret123`.

<details><summary>Подсказка</summary>

`[name for name, ok in RULES.items() if not ok(password)]`.

</details>

<details><summary>Решение</summary>

```python
RULES = {
    "length": lambda p: len(p) >= 8,
    "digit": lambda p: any(c.isdigit() for c in p),
    "upper": lambda p: any(c.isupper() for c in p),
}


def check(password: str) -> list[str]:
    return [name for name, ok in RULES.items() if not ok(password)]


print(check("secretpass"), check("Secret123"))
```

```text
['digit', 'upper'] []
```

</details>

## 4. 🔴 Композиция конвейера

**Задача:** функция `pipeline(*steps)` возвращает функцию, применяющую шаги слева направо; соберите очистку списка строк: убрать пробелы, отбросить пустые, привести к нижнему регистру, убрать дубликаты с сохранением порядка.

**Ожидаемый результат:** `['ann', 'bob', 'eve']`.

<details><summary>Подсказка</summary>

`functools.reduce(lambda acc, f: f(acc), steps, value)`; дубликаты — `dict.fromkeys`.

</details>

<details><summary>Решение</summary>

```python
from functools import partial, reduce


def pipeline(*steps):
    return lambda value: reduce(lambda acc, f: f(acc), steps, value)


clean = pipeline(
    partial(map, str.strip),
    partial(filter, None),          # None keeps truthy items only
    partial(map, str.lower),
    lambda items: list(dict.fromkeys(items)),
)
print(clean([" Ann", "bob ", "", "ANN", "  ", "Eve"]))
```

```text
['ann', 'bob', 'eve']
```

</details>
