---
title: "07 · Соединения и форма таблиц"
lang: ru
track: pandas
kind: module
doc: overview
slug: 07-joins-and-reshaping
part: 2
levels: [1, 2, 3, 4]
tags: [pandas, joins, reshaping, pivot, tidy-data]
versions: "pandas 3.1; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 07 · Соединения и форма таблиц

🌐 **Русский** · [English](overview.en.md)

> `merge` соединяет таблицы по ключу, `concat` складывает их стопкой, `melt` и `pivot` меняют форму: длинная удобна для расчётов, широкая — для людей.

## Коротко

Модуль соединяет заказы лавки с прайсом, находит заказы без цены и лишние строки, превращает отчёт по месяцам в длинную таблицу и обратно.

## Ключевые идеи

- Вид соединения решает, что станет со строками без пары.
- Повтор ключа справа размножает строки: ловит `validate`.
- `indicator=True` показывает, откуда взялась строка.
- Длинная форма: одна строка — одно наблюдение.
- `pivot` требует уникальных пар, `pivot_table` их сворачивает.

## Минимальный пример

Данные описаны в [базовой теории](basics.ru.md):

```python
from data import orders, teas

print(orders.merge(teas, on="tea"))
print()
full = orders.merge(teas, on="tea", how="left", validate="many_to_one", indicator=True)
full["total"] = full["packs"] * full["price"]
print(full)
print()
print("orders with an unknown tea:", full.loc[full["_merge"] == "left_only", "order"].tolist())
```

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| добавить столбцы из справочника | `merge(how="left", validate="many_to_one")` |
| сложить файлы за месяцы | `concat` |
| столбцы-месяцы превратить в строки | `melt` |
| отчёт для чтения | `pivot_table` |
| таблицы в одной базе | `JOIN` в SQL |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `merge`, `concat`, `melt`, `pivot` |
| [2. Продвинутая теория](advanced.ru.md) | `stack`, `merge_asof`, вложенные данные |
| [3. Экспертная теория](expert.ru.md) | справочник, пустые ключи, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn pandas 07-joins-and-reshaping level 5` |
| 6. Тесты | пока не создан — `/learn pandas 07-joins-and-reshaping level 6` |

## Связанные материалы

- [Группировки](../06-groupby/overview.ru.md)
- [Очистка данных](../05-cleaning/overview.ru.md)
- [Соединения в PostgreSQL](../../../postgresql/modules/04-joins-and-subqueries/overview.ru.md)
