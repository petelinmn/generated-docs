---
title: "05 · Очистка данных: базовая теория"
lang: ru
track: pandas
kind: module
doc: basics
slug: 05-cleaning
part: 1
tags: [pandas, data-cleaning, missing-values, duplicates, dtypes]
versions: "pandas 3.1; NumPy 2.6; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 05 · Очистка данных: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 03](../03-loading-data/basics.ru.md), [модуль 04](../04-selecting-and-filtering/basics.ru.md) · **Время:** ~1,5 ч

## О чём этот модуль

Выгрузка заказов «Лавки чая» собрана вручную: `Sencha` с пробелами и `sencha` — разные товары, цена записана как `300 rub`, один заказ повторён, дата содержит тринадцатый месяц. Сумма по такой таблице либо не посчитается, либо окажется неверной. К концу модуля читатель умеет:

- найти проблемы в таблице;
- нормализовать строки и типы;
- осознанно обращаться с пропусками.

## Модель: сортировка на складе

Очистка похожа на приёмку товара: сначала всё осматривают, потом убирают повторы, приводят этикетки к одному виду, а сомнительное откладывают для проверки, а не выбрасывают молча.

```mermaid
flowchart LR
  A[inspect] --> B[duplicates] --> C[strings] --> D[types] --> E[missing values] --> F[checks]
```

**Пропуск** (missing value) — отсутствующее значение: `NaN` у чисел и строк, `NaT` у дат.

**Тип столбца** (dtype) определяет, что с ним можно делать: складывать строки `"300 rub"` бессмысленно.

## Подготовка

Файл `raw.py`:

```python
import io

import pandas as pd

CSV = """order_id,product,price,quantity,ordered,city
1, Sencha ,450,2,2026-01-05,Moscow
2,assam,300 rub,1,2026-01-06,moscow
3,PUER,900,,2026-13-01,Kazan
3,PUER,900,,2026-13-01,Kazan
4,sencha,,3,2026-01-09,
5,Assam,300,1,2026-01-10,SPb
"""

raw = pd.read_csv(io.StringIO(CSV))
```

## Осмотр

```python
from raw import raw

print(raw.dtypes)
print(raw.isna().sum())
print("duplicates:", raw.duplicated().sum())
print(raw["product"].unique().tolist())
```

```bash
python inspect_data.py
```

```text
order_id      int64
product         str
price           str
quantity    float64
ordered         str
city            str
dtype: object
order_id    0
product     0
price       1
quantity    2
ordered     0
city        1
dtype: int64
duplicates: 1
[' Sencha ', 'assam', 'PUER', 'sencha', 'Assam']
```

- `price` прочитан как строка (`str`) из-за одного `300 rub`.
- `quantity` стал `float64`: в целом типе NumPy нет места для пропуска.
- Один полный дубликат.
- Пять вариантов написания для трёх товаров.

## Очистка

```python
import pandas as pd

from raw import raw

orders = raw.drop_duplicates().copy()
orders["product"] = orders["product"].str.strip().str.lower()
orders["city"] = orders["city"].str.title().replace({"Spb": "Saint Petersburg"}).fillna("unknown")
orders["price"] = pd.to_numeric(orders["price"].str.removesuffix(" rub"), errors="coerce")
orders["quantity"] = orders["quantity"].fillna(1).astype("int64")
orders["ordered"] = pd.to_datetime(orders["ordered"], format="%Y-%m-%d", errors="coerce")
```

```python
from clean import orders

print(orders.to_string(index=False))
print(orders.dtypes)
problems = orders[orders[["price", "ordered"]].isna().any(axis=1)]
print("to check:", problems["order_id"].tolist())
good = orders.dropna(subset=["price", "ordered"])
print("good rows:", len(good), "total:", (good["price"] * good["quantity"]).sum())
```

```bash
python show.py
```

```text
 order_id product  price  quantity    ordered             city
        1  sencha  450.0         2 2026-01-05           Moscow
        2   assam  300.0         1 2026-01-06           Moscow
        3    puer  900.0         1        NaT            Kazan
        4  sencha    NaN         3 2026-01-09          unknown
        5   assam  300.0         1 2026-01-10 Saint Petersburg
order_id             int64
product                str
price              float64
quantity             int64
ordered     datetime64[us]
city                   str
dtype: object
to check: [3, 4]
good rows: 3 total: 1500.0
```

Разбор:

- `drop_duplicates` убирает строки, совпадающие во всех столбцах.
- `.str` применяет строковый метод к каждому значению; пропуски остаются пропусками.
- `replace` сводит синонимы, `fillna` подставляет явное значение для города.
- `to_numeric(..., errors="coerce")` и `to_datetime(..., errors="coerce")`: то, что разобрать нельзя, стало пропуском. Дата `2026-13-01` — `NaT`.
- Строки с пропусками в важных столбцах не удалены молча, а перечислены; сумма посчитана по надёжным.

`copy()` здесь не обязателен при copy-on-write, но показывает, что дальше работа идёт с отдельной таблицей.

## Когда использовать

| Что делать с пропуском | Когда уместно |
|---|---|
| оставить | значение неизвестно, агрегаты его пропустят |
| `dropna(subset=...)` | без этого поля строка бесполезна |
| заполнить константой | есть очевидное значение («неизвестно», 1 штука) |
| заполнить по статистике | анализ, где оценка допустима; помечать флагом |
| вернуть источнику | деньги, юридически значимые данные |

Заполнять цену нулём почти всегда ошибка: сумма посчитается и окажется неправдой.

## Попробуйте сами

<details>
<summary>Что изменится, если вызвать `drop_duplicates` после очистки строк?</summary>


В этих данных ничего; в общем случае строки, отличавшиеся только пробелами или регистром, стали бы дубликатами и удалились бы.


</details>

<details>
<summary>Уберите `errors="coerce"` у дат. Что произойдёт?</summary>


`to_datetime` бросит `ValueError` на `2026-13-01`.


</details>

## Ошибки новичка

- ❌ `df[df["price"] == np.nan]` → ✅ `df["price"].isna()`.
- ❌ `fillna(0)` для всего → ✅ решение по каждому столбцу.
- ❌ `dropna()` без `subset` → ✅ потеряете строки из-за неважных полей.
- ❌ Удалять дубликаты до нормализации → ✅ сначала привести к одному виду.

## Итоги

- Осмотр раньше исправлений.
- Строки и типы приводят к одному виду.
- `coerce` делает мусор видимым пропуском.
- Пропуски обрабатывают по смыслу.

**Дальше:** по чистой таблице можно отвечать на вопросы «сколько по каждому товару»: [модуль 06](../06-groupby/overview.ru.md).

## Связанные материалы

- [Выбор и фильтрация](../04-selecting-and-filtering/overview.ru.md)
- [Группировки](../06-groupby/overview.ru.md)
- [Инженерия данных](../../../data-engineering/overview.ru.md)

## Источники

- [Working with missing data](https://pandas.pydata.org/docs/user_guide/missing_data.html)
- [Working with text data](https://pandas.pydata.org/docs/user_guide/text.html)
- [Duplicate labels and data](https://pandas.pydata.org/docs/user_guide/indexing.html#duplicate-data)
