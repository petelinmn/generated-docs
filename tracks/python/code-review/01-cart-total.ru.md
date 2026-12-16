---
title: "01 · Сумма корзины с промокодом"
lang: ru
track: python
kind: code-review
doc: task
slug: 01-cart-total
part: 1
tags: [code-review]
versions: "Python 3.12+"
status: draft
updated: 2026-12-16
---


# 01 · Сумма корзины с промокодом 🟢

🌐 **Русский** · [English](01-cart-total.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Интернет-магазин добавляет промокоды. Требования:

- Сумма равна сумме «цена × количество» по всем позициям. Цены — `Decimal`.
- Количество положительное: корзина с другим значением некорректна.
- Промокод даёт скидку в процентах и действует по указанную дату **включительно**.
- Покупатели вводят код вручную, регистр не важен.
- Результат округляется до копеек, половина копейки — вверх.
- Неизвестный или просроченный код не даёт скидки, это не ошибка.

## Код

`cart_total.py`:

```python
from datetime import date
from decimal import Decimal

PROMO_CODES = {
    "SALE10": (10, date(2026, 12, 31)),
}


def cart_total(items: list[tuple[Decimal, int]], code: str | None, today: date) -> Decimal:
    try:
        total = Decimal("0")
        for price, quantity in items:
            assert quantity > 0, "invalid quantity"
            total += price * quantity

        if code in PROMO_CODES:
            percent, valid_until = PROMO_CODES[code]
            if today < valid_until:
                total -= total * Decimal(percent / 100)

        return round(total, 2)
    except Exception as error:
        print(f"Failed to calculate total: {error}")
        return Decimal("0")
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**5 проблем:** 1 блокер и 4 важные. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 13 · важно · проверка через `assert`**

`assert` — отладочная проверка: при запуске с `python -O` инструкция удаляется целиком, и отрицательное количество пройдёт. Для проверки входных данных бросай исключение: `raise ValueError(...)`.

**Комментарий к PR:** «`assert` пропадает с `-O`. Замени на `raise ValueError`»

</details>

<details><summary>Проблема 2</summary>

**Строка 16 · важно · код чувствителен к регистру**

`sale10` не находится в словаре. Покупатель не получает скидку и не видит ошибки. Приведи ввод к регистру ключей: `code.upper()`.

**Комментарий к PR:** «Коды вводят вручную — нормализуй регистр»

</details>

<details><summary>Проблема 3</summary>

**Строка 18 · важно · в последний день код не действует**

Требование — «по дату включительно», а `<` исключает саму дату. Нужно `<=`.

**Комментарий к PR:** «Здесь нужно `<=`: последний день входит в срок»

</details>

<details><summary>Проблема 4</summary>

**Строка 21 · важно · банковское округление**

`round()` для `Decimal` по умолчанию округляет половину к чётному: `round(Decimal('0.125'), 2)` даёт `0.12`. Нужно `total.quantize(Decimal('0.01'), rounding=ROUND_HALF_UP)`.

**Комментарий к PR:** «`round` округляет к чётному, а нужно вверх: `quantize` с `ROUND_HALF_UP`»

</details>

<details><summary>Проблема 5</summary>

**Строка 22 · блокер · при любой ошибке заказ бесплатный**

`except Exception` ловит и `AssertionError`, и любую ошибку в данных, и возвращает `0`. Вызывающий код не отличит сбой от «платить нечего». Убери `try` целиком: исключение должно дойти до того, кто умеет его обработать.

**Комментарий к PR:** «Блокер: любая ошибка превращается в сумму 0. Убираем `try`»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 14.** `Decimal * int` — точная операция, явное преобразование не нужно. А вот `Decimal * float` вызвал бы `TypeError`.

</details>

<details><summary>Замечания вне счёта</summary>

`Decimal(percent / 100)` строит `Decimal` из `float` (`0.1` превращается в длинный двоичный хвост) — на этих суммах результат после округления не меняется, но привычка опасная. `print` вместо `logging`, нет тестов.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/fixed/cart_total.py](code/fixed/cart_total.py), [code/tests/test_cart_total.py](code/tests/test_cart_total.py).

```bash
cd tracks/python/code-review/code
python -m pytest tests/test_cart_total.py
```

</details>

<details><summary>Связанные материалы</summary>

- [Типы и структуры данных](../modules/02-types-and-data-structures/overview.ru.md)
- [Исключения и контекстные менеджеры](../modules/06-exceptions-and-context-managers/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [decimal](https://docs.python.org/3/library/decimal.html)
- [assert](https://docs.python.org/3/reference/simple_stmts.html#the-assert-statement)

</details>
