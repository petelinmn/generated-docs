---
title: "05 · Правила скидок"
lang: ru
track: python
kind: code-review
doc: task
slug: 05-discount-rules
part: 2
tags: [code-review]
versions: "Python 3.12+"
status: draft
updated: 2026-12-16
---


# 05 · Правила скидок 🟡

🌐 **Русский** · [English](05-discount-rules.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Сервис строит функции скидок из конфигурации. Требования:

- `build_rules` возвращает список функций «цена → цена», по одной на каждый процент.
- `tier_for` возвращает настройки уровня клиента. Изменение результата вызывающим кодом не должно влиять на другие вызовы.
- `best_price` возвращает минимальную цену по всем правилам; без правил — исходную цену.
- Правила применяются многократно и из разных мест.

## Код

`discount_rules.py`:

```python
from collections.abc import Callable, Iterable
from functools import lru_cache

Rule = Callable[[int], int]


def build_rules(percents: Iterable[int]) -> list[Rule]:
    rules = []
    for percent in percents:
        rules.append(lambda price: price - price * percent // 100)
    return rules


@lru_cache
def tier_for(spent: int) -> dict:
    name = "gold" if spent > 10_000 else "basic"
    return {"name": name, "perks": []}


def best_price(price: int, rules: Iterable[Rule] = None) -> int:
    best = None
    for rule in rules:
        result = rule(price)
        if not best or result < best:
            best = result
    return best or price
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**4 проблемы:** 1 блокер и 3 важные. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 10 · блокер · позднее связывание в замыкании**

Лямбда запоминает не значение, а переменную `percent`, и читает её при вызове. После цикла там последний процент — все правила одинаковые. Зафиксируй значение параметром по умолчанию `percent=percent` или фабричной функцией.

**Комментарий к PR:** «Блокер: все скидки равны последней»

</details>

<details><summary>Проблема 2</summary>

**Строка 14 · важно · кэшируется изменяемый объект**

`lru_cache` отдаёт всем один и тот же словарь. Кто-то добавил привилегию — она появилась у всех с той же суммой покупок. К тому же кэш по точной сумме почти не попадает. Здесь вычисление дешёвое: убери кэш (или кэшируй неизменяемый объект по имени уровня).

**Комментарий к PR:** «Кэш отдаёт общий изменяемый словарь»

</details>

<details><summary>Проблема 3</summary>

**Строка 20 · важно · вызов без правил падает**

`for rule in None` даёт `TypeError`, а по требованию без правил возвращается исходная цена. Значение по умолчанию — пустой кортеж; аннотация `Iterable[Rule] = None` к тому же неверна.

**Комментарий к PR:** «`rules=()` вместо `None`»

</details>

<details><summary>Проблема 4</summary>

**Строки 24 и 26 · важно · нулевая цена считается отсутствующей**

`0` ложен. Бесплатный товар (скидка 100%) затирается следующим правилом или заменяется исходной ценой. Сравнивай с `None` или напиши `min(..., default=price)`.

**Комментарий к PR:** «0 — законная цена, а код считает её «нет значения»»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 10.** Цена в копейках и целочисленное деление `//` — намеренно: скидка округляется вниз, в пользу магазина, и `float` не появляется.

</details>

<details><summary>Замечания вне счёта</summary>

`-> dict` без параметров типа; `TypedDict` или `dataclass(frozen=True)` были бы понятнее.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/fixed/discount_rules.py](code/fixed/discount_rules.py), [code/tests/test_discount_rules.py](code/tests/test_discount_rules.py).

```bash
cd tracks/python/code-review/code
python -m pytest tests/test_discount_rules.py
```

</details>

<details><summary>Связанные материалы</summary>

- [Декораторы и замыкания](../modules/10-decorators-and-closures/overview.ru.md)
- [Comprehensions и функциональный стиль](../modules/08-comprehensions-and-functional/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [Late binding in closures (FAQ)](https://docs.python.org/3/faq/programming.html#why-do-lambdas-defined-in-a-loop-with-different-values-all-return-the-same-result)
- [functools.lru_cache](https://docs.python.org/3/library/functools.html#functools.lru_cache)

</details>
