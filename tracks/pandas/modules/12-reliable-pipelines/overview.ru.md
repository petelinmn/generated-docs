---
title: "12 · Надёжные конвейеры"
lang: ru
track: pandas
kind: module
doc: overview
slug: 12-reliable-pipelines
part: 3
levels: [1, 2, 3, 4]
tags: [pandas, data-quality, validation, testing, idempotency]
versions: "pandas 3.1, pandera 0.37, pytest 9; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 12 · Надёжные конвейеры

🌐 **Русский** · [English](overview.en.md)

> Конвейер надёжен, если плохие данные останавливают его с понятным сообщением, а повторный запуск даёт тот же результат.

## Коротко

Модуль превращает блокнот с расчётом в конвейер: чистые функции, проверка схемы, тесты, карантин и атомарная запись.

## Ключевые идеи

- Шаг — функция: таблица на входе, новая таблица на выходе.
- Схема проверяет вход до расчётов.
- Тест строит маленькую таблицу и меняет в ней одно значение.
- Повторный запуск заменяет результат, а не добавляет.
- Молчаливая ошибка хуже упавшего запуска.

## Минимальный пример

Файл `pipeline.py` — в [базовой теории](basics.ru.md):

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

## Когда использовать и когда нет

| Задача | Подход |
|---|---|
| разовый вопрос | блокнот |
| отчёт каждый день | конвейер с проверками |
| десятки зависимых шагов | [оркестратор](../../../data-engineering/modules/05-orchestration/overview.ru.md) |
| преобразования внутри хранилища | [dbt](../../../data-engineering/modules/06-transformations-with-dbt/overview.ru.md) |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | функции, схема, тесты |
| [2. Продвинутая теория](advanced.ru.md) | карантин, повторяемая запись, свойства |
| [3. Экспертная теория](expert.ru.md) | схема как тип, сравнение с историей, воспроизводимость, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn pandas 12-reliable-pipelines level 5` |
| 6. Тесты | пока не создан — `/learn pandas 12-reliable-pipelines level 6` |

## Связанные материалы

- [Очистка данных](../05-cleaning/overview.ru.md)
- [Конвейеры данных](../../../data-engineering/modules/01-data-pipelines/overview.ru.md)
- [Качество данных](../../../data-engineering/modules/10-data-quality/overview.ru.md)
- [ML в эксплуатации](../../../machine-learning/modules/12-ml-in-production/overview.ru.md)
