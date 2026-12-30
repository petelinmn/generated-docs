---
title: "Преобразования в dbt"
lang: ru
track: data-engineering
kind: module
doc: overview
slug: 06-transformations-with-dbt
part: 2
levels: [1, 2, 3, 4]
tags: [data-engineering, dbt, elt, data-testing, lineage]
versions: "Python 3.13; dbt-core 1.12; dbt-duckdb 1.12"
status: draft
updated: 2026-12-30
---

# Преобразования в dbt

🌐 **Русский** · [English](overview.en.md)

## Коротко

dbt превращает SQL-преобразования в проект: каждая таблица — файл с `SELECT`, зависимости выводятся из ссылок, тесты и документация лежат рядом с кодом.

## Ключевые идеи

- Модель — это один `SELECT`; создание объекта берёт на себя dbt.
- `ref` задаёт и имя таблицы, и зависимость.
- Тест — запрос, возвращающий плохие строки.
- Упавший тест останавливает зависимые модели.

## Минимальный пример

```sql
select customer, sum(total) as revenue
from {{ ref('stg_orders') }}
group by customer
```

## Когда это нужно

- ✅ Много взаимосвязанных преобразований в хранилище.
- ❌ Извлечение и загрузка данных: dbt этим не занимается.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | модели, ref, тесты, порядок выполнения |
| [2. Продвинутая теория](advanced.ru.md) | материализации, инкрементальные модели, snapshots |
| [3. Экспертная теория](expert.ru.md) | структура проекта, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn data-engineering 06-transformations-with-dbt level 5` |
| 6. Тесты | ещё не создан — `/learn data-engineering 06-transformations-with-dbt level 6` |

## Связанные материалы

- Раньше: [03 · Моделирование хранилища](../03-data-warehouse-modeling/overview.ru.md), [05 · Оркестрация](../05-orchestration/overview.ru.md)
- Дальше: [07 · Распределённая обработка](../07-distributed-processing/overview.ru.md)
