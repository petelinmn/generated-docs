---
title: "04 · Импорт цен из CSV"
lang: ru
track: python
kind: code-review
doc: task
slug: 04-price-import
part: 1
tags: [code-review]
versions: "Python 3.12+"
status: draft
updated: 2026-12-16
---


# 04 · Импорт цен из CSV 🟢

🌐 **Русский** · [English](04-price-import.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Поставщик присылает CSV в UTF-8 с заголовком `sku,name,price`. Требования:

- Функция возвращает словарь «артикул → цена» (`Decimal`).
- Названия товаров могут содержать запятые — тогда они взяты в кавычки по правилам CSV.
- Ошибка в строке не должна молча пропадать: функция сообщает номер строки.
- Повтор артикула — ошибка файла.

## Код

`price_import.py`:

```python
from decimal import Decimal


def import_prices(path: str) -> dict[str, Decimal]:
    prices = {}
    file = open(path)
    lines = file.readlines()

    for line in lines[1:]:
        try:
            parts = line.strip().split(",")
            sku = parts[0]
            price = Decimal(float(parts[2]))
            prices[sku] = price
        except:
            continue

    file.close()
    return prices
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**5 проблем:** 2 блокера и 3 важные. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 6 · важно · файл без кодировки и без `with`**

Без `encoding` берётся кодировка локали: на Windows с русской локалью UTF-8 читается как cp1251 (до Python 3.15). При исключении до `close()` файл останется открытым. Пиши `with open(path, encoding="utf-8-sig", newline="")`.

**Комментарий к PR:** «Укажи кодировку и открой через `with`»

</details>

<details><summary>Проблема 2</summary>

**Строка 11 · блокер · самодельный разбор CSV**

`"Cable, 2 m"` распадается на две колонки, `parts[2]` оказывается куском названия, ошибка уходит в `except`, и товар пропадает из прайса. Используй модуль `csv`.

**Комментарий к PR:** «Блокер: названия с запятой теряются. Нужен `csv.DictReader`»

</details>

<details><summary>Проблема 3</summary>

**Строка 13 · важно · цена проходит через `float`**

`Decimal(float("0.1"))` — это `0.1000000000000000055511151231257827…`. Строку нужно передавать в `Decimal` напрямую.

**Комментарий к PR:** «`float` портит цену: `Decimal(parts[2])`»

</details>

<details><summary>Проблема 4</summary>

**Строка 14 · важно · дубликат артикула молча перезаписывается**

Требование — считать повтор ошибкой. Сейчас побеждает последняя строка, и никто не узнает.

**Комментарий к PR:** «Проверь, что артикула ещё нет»

</details>

<details><summary>Проблема 5</summary>

**Строка 15 · блокер · ошибки проглатываются**

Голый `except:` ловит всё, включая `KeyboardInterrupt`, а `continue` молча выбрасывает строку. Магазин получит неполный прайс без единого сообщения. Лови конкретные исключения и сообщай номер строки.

**Комментарий к PR:** «Блокер: битые строки исчезают молча»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 9.** Пропуск заголовка срезом `lines[1:]` работает и для пустого файла: срез за границей возвращает пустой список, а не бросает `IndexError`.

</details>

<details><summary>Замечания вне счёта</summary>

`readlines()` читает весь файл в память. `path` лучше принимать как `str | Path`.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/fixed/price_import.py](code/fixed/price_import.py), [code/tests/test_price_import.py](code/tests/test_price_import.py).

```bash
cd tracks/python/code-review/code
python -m pytest tests/test_price_import.py
```

</details>

<details><summary>Связанные материалы</summary>

- [Файлы и ввод-вывод](../modules/11-files-and-io/overview.ru.md)
- [Исключения и контекстные менеджеры](../modules/06-exceptions-and-context-managers/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [csv](https://docs.python.org/3/library/csv.html)
- [open](https://docs.python.org/3/library/functions.html#open)

</details>
