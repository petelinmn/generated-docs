---
title: "12 · Надёжные конвейеры: базовая теория"
lang: ru
track: pandas
kind: module
doc: basics
slug: 12-reliable-pipelines
part: 3
tags: [pandas, data-quality, validation, testing, idempotency]
versions: "pandas 3.1, pandera 0.37, pytest 9; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 12 · Надёжные конвейеры: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [очистка](../05-cleaning/basics.ru.md), [группировки](../06-groupby/basics.ru.md), [pytest](../../../python/modules/12-testing-pytest/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Блокнот посчитал выручку, начальник доволен и просит то же каждое утро. Через неделю поставщик пришлёт отрицательное количество, и отчёт молча станет неверным. К концу модуля читатель умеет:

- разложить расчёт на функции;
- проверить входные данные схемой;
- написать тесты на таблицы.

## Модель: приёмка на складе

Грузовик не разгружают сразу на полки. На входе стоит **приёмщик** со списком: какие товары ждём, в каких пределах количество. Это **схема**. Непонятный ящик ставят отдельно и звонят поставщику. Дальше товар идёт по столам, и каждый стол делает одну вещь — это **чистые функции**: они не меняют то, что получили, и не заглядывают в соседнюю комнату.

```mermaid
flowchart LR
  R[read] --> C[clean] --> V{check the schema}
  V -->|right| S[summarize] --> W[write]
  V -->|wrong| E[clear message, stop]
```

## Подготовка

```bash
python -m pip install pandas pandera pyarrow pytest
```

## Конвейер

Файл `pipeline.py`:

```python
"""Daily report of the tea stall: raw file → checked table → summary."""
import pandas as pd
import pandera.pandas as pa

RAW = pa.DataFrameSchema(
    {
        "order": pa.Column(int, unique=True),
        "date": pa.Column("datetime64[us]"),
        "tea": pa.Column(str, pa.Check.isin(["sencha", "assam", "oolong"])),
        "packs": pa.Column(int, pa.Check.in_range(1, 100)),
        "price": pa.Column(float, pa.Check.gt(0)),
    },
    strict=True,  # an unexpected column is an error too
)


def read(path) -> pd.DataFrame:
    return pd.read_csv(path, dtype={"tea": "str"}, parse_dates=["date"], date_format="%Y-%m-%d")


def clean(raw: pd.DataFrame) -> pd.DataFrame:
    return raw.assign(tea=raw["tea"].str.strip().str.lower()).drop_duplicates()


def check(table: pd.DataFrame) -> pd.DataFrame:
    return RAW.validate(table, lazy=True)  # lazy: collect all the errors


def summarize(table: pd.DataFrame) -> pd.DataFrame:
    return (
        table.assign(total=table["packs"] * table["price"])
        .groupby("tea", as_index=False)
        .agg(orders=("order", "size"), packs=("packs", "sum"), total=("total", "sum"))
        .sort_values("tea", ignore_index=True)
    )
```

Разбор:

- Каждый шаг принимает таблицу и возвращает новую. Чтение отделено: остальное проверяется без файлов.
- `RAW` описывает ожидания: типы, уникальность, список сортов, пределы.
- `strict=True` отклоняет незнакомый столбец: источник изменился, и об этом надо узнать.
- `lazy=True` собирает все нарушения, а не первое.

## Два дня

`2026-03-01.csv` — обычный день с лишним пробелом и повторённой строкой:

```text
order,date,tea,packs,price
1,2026-03-01, Sencha,2,4.5
2,2026-03-01,assam,1,3
2,2026-03-01,assam,1,3
3,2026-03-01,sencha,3,4.5
```

`2026-03-02.csv` — испорченный:

```text
order,date,tea,packs,price
4,2026-03-02,sencha,2,4.5
5,2026-03-02,coffee,1,3
6,2026-03-02,assam,-1,3
6,2026-03-02,assam,2,0
```

```python
import sys

import pandera.errors

from pipeline import check, clean, read, summarize

for day in ("2026-03-01", "2026-03-02"):
    try:
        report = summarize(check(clean(read(f"{day}.csv"))))
    except pandera.errors.SchemaErrors as error:
        print(f"{day}: rejected")
        print(error.failure_cases[["column", "check", "failure_case", "index"]].to_string(index=False))
    else:
        print(f"{day}: accepted")
        print(report.to_string(index=False))
```

```bash
python run.py
```

```text
2026-03-01: accepted
   tea  orders  packs  total
 assam       1      1    3.0
sencha       2      5   22.5
2026-03-02: rejected
column                               check failure_case  index
 order                    field_uniqueness            6      2
 order                    field_uniqueness            6      3
   tea isin(['sencha', 'assam', 'oolong'])       coffee      1
 packs                    in_range(1, 100)           -1      2
 price                     greater_than(0)          0.0      3
```

Первый день очищен и посчитан. Второй отклонён, и по таблице видно, какой столбец, какое правило и в какой строке нарушены. Без проверки получился бы отчёт с кофе и отрицательными продажами.

## Тесты

```python
import pandas as pd
import pandera.errors
import pytest
from pandas.testing import assert_frame_equal

from pipeline import check, clean, summarize


def orders(**changes) -> pd.DataFrame:
    """One right row; a test changes only what it is about."""
    row = {"order": 1, "date": pd.Timestamp("2026-03-01").as_unit("us"), "tea": "sencha", "packs": 2, "price": 4.5}
    return pd.DataFrame([row | changes])


def test_names_are_cleaned():
    assert clean(orders(tea="  Sencha "))["tea"].tolist() == ["sencha"]


def test_input_is_not_changed():
    raw = orders(tea=" Sencha")
    clean(raw)
    assert raw["tea"].tolist() == [" Sencha"]


@pytest.mark.parametrize("change", [{"packs": 0}, {"packs": 101}, {"price": 0.0}, {"tea": "coffee"}])
def test_wrong_rows_are_rejected(change):
    with pytest.raises(pandera.errors.SchemaErrors):
        check(orders(**change))


def test_summary():
    table = pd.concat([orders(), orders(order=2, packs=1), orders(order=3, tea="assam", packs=4, price=3.0)])
    expected = pd.DataFrame({"tea": ["assam", "sencha"], "orders": [1, 2], "packs": [4, 3], "total": [12.0, 13.5]})
    assert_frame_equal(summarize(table), expected)


def test_empty_day():
    assert summarize(orders().head(0)).empty
```

```bash
python -m pytest -q test_pipeline.py
```

```text
........                                                                 [100%]
8 passed in 2.34s
```

- `orders()` даёт одну верную строку; тест меняет то, о чём он. Причина падения видна сразу.
- `assert_frame_equal` сравнивает значения, типы и имена столбцов и показывает различие.
- Пустой день — тоже случай, и он не должен падать.

## Когда использовать

| Критерий | pandera | Проверки `assert` | Great Expectations | Pydantic |
|---|---|---|---|---|
| единица | таблица | что угодно | набор данных | одна запись |
| все ошибки сразу | да | нет | да | в одной записи |
| отчёт для людей | таблица ошибок | нет | HTML | нет |
| настройка | мало | нет | много | мало |

## Попробуйте сами

<details>
<summary>Уберите `check` из `run.py`.</summary>


Второй день посчитается без ошибок: появится кофе, а у ассама — одна пачка и отрицательная выручка.


</details>

<details>
<summary>Добавьте в файл столбец `discount`.</summary>


`strict=True` отклонит файл. Дальше решение: добавить столбец в схему или попросить источник его убрать.


</details>

## Ошибки новичка

- ❌ Ячейки блокнота, запущенные в случайном порядке → ✅ функции и один запуск.
- ❌ Проверка глазами → ✅ схема.
- ❌ Тест на большом настоящем файле → ✅ две-три строки, созданные в тесте.
- ❌ `except: pass` → ✅ остановка с сообщением.

## Итоги

- Чистые функции легко проверить и переставить.
- Схема — письменная договорённость с источником.
- Ошибка должна быть громкой.

**Дальше:** трек пройден. Продолжение: [качество данных](../../../data-engineering/modules/10-data-quality/overview.ru.md) и [машинное обучение](../../../machine-learning/overview.ru.md).

## Связанные материалы

- [Очистка данных](../05-cleaning/overview.ru.md)
- [Конвейеры данных](../../../data-engineering/modules/01-data-pipelines/overview.ru.md)
- [Качество данных](../../../data-engineering/modules/10-data-quality/overview.ru.md)
- [ML в эксплуатации](../../../machine-learning/modules/12-ml-in-production/overview.ru.md)

## Источники

- [pandera: DataFrameSchema](https://pandera.readthedocs.io/en/stable/dataframe_schemas.html)
- [pandas: testing](https://pandas.pydata.org/docs/reference/testing.html)
