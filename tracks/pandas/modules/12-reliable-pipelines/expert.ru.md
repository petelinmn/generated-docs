---
title: "12 · Надёжные конвейеры: экспертная теория"
lang: ru
track: pandas
kind: module
doc: expert
slug: 12-reliable-pipelines
part: 3
tags: [pandas, data-quality, validation, testing, idempotency]
versions: "pandas 3.1, pandera 0.37, pytest 9; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 12 · Надёжные конвейеры: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~1 ч

## Схема как тип

```python
import pandas as pd
import pandera.pandas as pa
from pandera.typing import DataFrame, Series


class Orders(pa.DataFrameModel):
    packs: Series[int] = pa.Field(ge=1)
    price: Series[float] = pa.Field(gt=0)

    class Config:
        coerce = True

    @pa.dataframe_check
    def reasonable_total(cls, table):
        return table["packs"] * table["price"] < 1000


@pa.check_types
def revenue(orders: DataFrame[Orders]) -> float:
    return float((orders["packs"] * orders["price"]).sum())


print(revenue(pd.DataFrame({"packs": ["2", "3"], "price": [4.5, 3]})))
try:
    revenue(pd.DataFrame({"packs": [100], "price": [50.0]}))
except pa.errors.SchemaError as error:
    print("rejected:", error.check.name)
```

```bash
python model.py
```

```text
18.0
rejected: reasonable_total
```

Класс читается как описание таблицы и проверяется на входе функции. `coerce=True` приводит типы: удобно, но `"2"` вместо `2` пройдёт незаметно. `dataframe_check` сверяет несколько столбцов.

## Верная схема, неверный смысл

Источник начал присылать копейки вместо рублей. Все числа положительные, схема довольна. Помогает сравнение с прошлыми днями:

```python
import pandas as pd

history = pd.DataFrame({"rows": [980, 1010, 1005, 990, 1020], "mean_price": [4.4, 4.5, 4.7, 4.6, 4.3]})
today = pd.Series({"rows": 1003, "mean_price": 450.0})  # the source began to send cents

middle = history.median()
spread = (history - middle).abs().median() * 1.48
distance = ((today - middle).abs() / spread).round(1)
print(distance.to_dict())
print("suspicious:", distance[distance > 5].index.tolist())
```

```bash
python drift.py
```

```text
{'rows': 0.1, 'mean_price': 3010.1}
suspicious: ['mean_price']
```

Медиана и медианное отклонение взяты вместо среднего: один прошлый выброс их не испортит. Порог подбирают так, чтобы на ложную тревогу не перестали смотреть.

## Воспроизводимость

| Что меняется | Как закрепить |
|---|---|
| версии библиотек | файл блокировки (`uv.lock`, `requirements.txt` с точными версиями) |
| случайность | `np.random.default_rng(seed)` |
| порядок строк | сортировка по уникальному ключу |
| «сегодня» | дата — параметр запуска |
| исходные данные | неизменяемая копия сырого файла |
| код | номер коммита в журнале и результате |

## Наблюдение

В журнал каждого запуска пишите: дату данных, строк прочитано, отклонено и записано, время шага, версию кода. Отдельно следите за свежестью: упавший конвейер молчит, а отчёт показывает вчерашнее.

## Подвохи

- `assert_frame_equal` по умолчанию сравнивает дроби с допуском; `check_exact=True` отключает его.
- `dt.date.today()` внутри расчёта мешает пересчитать прошлый день.
- `coerce` скрывает смену типа в источнике.
- Повторы: `drop_duplicates()` убирает только полностью одинаковые строки.
- `os.replace` атомарен в пределах одного диска; в S3 переименования нет, там пишут новый ключ и меняют указатель.
- `assert` в рабочем коде исчезает при `python -O`.

## Вопросы с собеседований

<details>
<summary>Что проверять во входных данных?</summary>


Столбцы, типы, пропуски, уникальность, пределы, связи и объём.


</details>

<details>
<summary>Что такое идемпотентный конвейер?</summary>


Повторный запуск даёт то же состояние.


</details>

<details>
<summary>Как записать файл атомарно?</summary>


Временный файл и `os.replace`.


</details>

<details>
<summary>Остановиться или отложить плохие строки?</summary>


Зависит от цены ошибки; откладывать — с пределом и отчётом.


</details>

<details>
<summary>Как тестировать преобразования?</summary>


Маленькие таблицы в тесте, `assert_frame_equal`, свойства.


</details>

<details>
<summary>Как поймать смену единиц измерения?</summary>


Сравнить распределение с историей.


</details>

<details>
<summary>Почему дата — параметр?</summary>


Иначе нельзя пересчитать прошлое.


</details>

<details>
<summary>Зачем хранить сырой файл?</summary>


Исправить ошибку в коде и пересчитать без источника.


</details>

<details>
<summary>Что класть в журнал?</summary>


Числа строк на каждом шаге, версию кода, дату данных.


</details>

<details>
<summary>Чем плох блокнот в работе?</summary>


Порядок ячеек, скрытое состояние, трудно проверять и сравнивать.


</details>

## Чек-лист code review

- Шаги — функции без побочных действий.
- Вход и выход проверены схемой.
- Повторный запуск безопасен.
- Число отклонённых строк видно.
- Есть тесты на пустую таблицу и пропуски.
- Дата и пути — параметры.

## Связанные материалы

- [Очистка данных](../05-cleaning/overview.ru.md)
- [Конвейеры данных](../../../data-engineering/modules/01-data-pipelines/overview.ru.md)
- [Качество данных](../../../data-engineering/modules/10-data-quality/overview.ru.md)
- [ML в эксплуатации](../../../machine-learning/modules/12-ml-in-production/overview.ru.md)

## Источники

- [pandera: DataFrame models](https://pandera.readthedocs.io/en/stable/dataframe_models.html)
- [assert_frame_equal](https://pandas.pydata.org/docs/reference/api/pandas.testing.assert_frame_equal.html)
