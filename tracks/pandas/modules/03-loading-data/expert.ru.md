---
title: "03 · Загрузка и сохранение: экспертная теория"
lang: ru
track: pandas
kind: module
doc: expert
slug: 03-loading-data
part: 1
tags: [pandas, csv, parquet, excel, sql]
versions: "pandas 3.1; PyArrow; openpyxl; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 03 · Загрузка и сохранение: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~1 ч

## Подвохи вывода типов

```python
from io import StringIO

import pandas as pd

print(pd.read_csv(StringIO("a\n1\n2\n"))["a"].dtype)
print(pd.read_csv(StringIO("a\n1\n\n"), skip_blank_lines=False)["a"].dtype)
print(pd.read_csv(StringIO("a\n1\nx\n"))["a"].dtype)
print(pd.read_csv(StringIO("a\nNA\nnull\nNone\n-\n"))["a"].isna().tolist())
countries = pd.read_csv(StringIO("code\nNA\nLV\n"))
print(countries["code"].isna().tolist())
print(pd.read_csv(StringIO("code\nNA\nLV\n"), keep_default_na=False, na_values=[""])["code"].tolist())
print(pd.read_csv(StringIO("d\n05/04/2026\n"), parse_dates=["d"])["d"][0].date())
print(pd.read_csv(StringIO("d\n05/04/2026\n"), parse_dates=["d"], dayfirst=True)["d"][0].date())
```

```text
int64
float64
str
[True, True, True, False]
[True, False]
['NA', 'LV']
2026-05-04
2026-04-05
```

- Один посторонний символ делает весь столбец строковым.
- Пропуск превращает целые в дробные.
- `NA` — код Намибии, но по умолчанию это пропуск.
- Дата `05/04/2026` неоднозначна: порядок задают `dayfirst` или `date_format`.

## Плохие строки и кодировки

```python
from io import StringIO

import pandas as pd

raw = "a,b\n1,2\n3,4,5\n6,7\n"
try:
    pd.read_csv(StringIO(raw))
except pd.errors.ParserError as error:
    print(str(error).strip().split("C error: ")[-1])
print(pd.read_csv(StringIO(raw), on_bad_lines="skip").values.tolist())

data = "name\nКофе\n".encode("cp1251")
with open("ru.csv", "wb") as f:
    f.write(data)
try:
    pd.read_csv("ru.csv")
except UnicodeDecodeError as error:
    print("UnicodeDecodeError")
print(pd.read_csv("ru.csv", encoding="cp1251")["name"][0] == "Кофе")
```

```text
Expected 2 fields in line 3, saw 3
[[1, 2], [6, 7]]
UnicodeDecodeError
True
```

`on_bad_lines="skip"` теряет данные молча: допустимо только после оценки потерь, можно передать функцию для разбора таких строк (с `engine="python"`).

## Справочник: параметры read_csv

| Параметр | Назначение |
|---|---|
| `sep`, `quotechar`, `escapechar` | разбор строки |
| `header`, `names`, `skiprows`, `skipfooter` | заголовок |
| `usecols`, `index_col`, `nrows` | что читать |
| `dtype`, `converters`, `dtype_backend` | типы |
| `na_values`, `keep_default_na`, `true_values`, `false_values` | обозначения |
| `parse_dates`, `date_format`, `dayfirst` | даты |
| `decimal`, `thousands` | числа |
| `encoding`, `compression` | файл |
| `chunksize`, `iterator` | порции |
| `engine` | `c`, `python`, `pyarrow` |

`compression` по умолчанию определяется по расширению: `sales.csv.gz` читается напрямую.

## Безопасность форматов

`read_pickle` выполняет код из файла — только для своих файлов. `read_excel` и `read_html` разбирают сложные форматы сторонними библиотеками: файлы извне ограничивают по размеру.

## Вопросы с собеседований

<details>
<summary>Почему CSV теряет типы?</summary>


Это текст без схемы; типы выводятся при чтении.


</details>

<details>
<summary>Как сохранить ведущие нули?</summary>


Задать `dtype` строкой для этих столбцов.


</details>

<details>
<summary>Чем Parquet лучше CSV?</summary>


Типы, сжатие, чтение отдельных столбцов, скорость.


</details>

<details>
<summary>Что делать с файлом больше памяти?</summary>


`chunksize`, выбор столбцов, Parquet, база данных, Polars.


</details>

<details>
<summary>Откуда берётся `Unnamed: 0`?</summary>


Индекс сохранили в CSV как безымянный столбец.


</details>

<details>
<summary>Как защититься от неверного порядка дня и месяца?</summary>


Задать `date_format` явно.


</details>

<details>
<summary>Что делает `keep_default_na=False`?</summary>


Отключает встроенные обозначения пропуска.


</details>

<details>
<summary>Почему `read_pickle` опасен?</summary>


Десериализация может выполнить произвольный код.


</details>

<details>
<summary>Что такое колоночный формат?</summary>


Значения одного столбца лежат рядом: лучше сжатие и чтение части столбцов.


</details>

<details>
<summary>Как проверить загрузку?</summary>


Ожидаемые столбцы, типы, число строк, доля пропусков.


</details>

## Чек-лист code review

- Типы идентификаторов и дат заданы явно.
- Кодировка и разделитель указаны.
- Пропуски строк не теряются молча.
- SQL с параметрами.
- Есть проверка схемы после загрузки.

## Связанные материалы

- [02 · Series и DataFrame](../02-series-and-dataframe/overview.ru.md)
- [Файлы и ввод-вывод](../../../python/modules/11-files-and-io/overview.ru.md)
- [Трек SQLAlchemy](../../../sqlalchemy/overview.ru.md)
- [Трек SQL](../../../sql/overview.ru.md)

## Источники

- [pandas.read_csv](https://pandas.pydata.org/docs/reference/api/pandas.read_csv.html)
- [Dealing with mixed data types](https://pandas.pydata.org/docs/user_guide/io.html#mixed-dtypes)
- [pickle: security warning](https://docs.python.org/3/library/pickle.html)
