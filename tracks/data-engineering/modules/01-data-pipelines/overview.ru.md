---
title: "Конвейеры данных"
lang: ru
track: data-engineering
kind: module
doc: overview
slug: 01-data-pipelines
part: 1
levels: [1, 2, 3, 4]
tags: [data-engineering, etl, elt, batch-processing, stream-processing, idempotency]
versions: "Python 3.13; DuckDB 2.0"
status: draft
updated: 2026-12-30
---

# Конвейеры данных

🌐 **Русский** · [English](overview.en.md)

## Коротко

Конвейер данных регулярно забирает данные из источников, преобразует и складывает туда, где по ним работают. Главная трудность не в копировании, а в том, что конвейер падает, перезапускается и получает опоздавшие данные, а результат должен оставаться верным.

## Ключевые идеи

- Источник не подстраивается под аналитику.
- Пакет (batch) проще потока; поток нужен, когда важны секунды.
- ELT хранит сырые данные и преобразует их в хранилище.
- Повторный запуск не должен менять результат.

## Минимальный пример

```sql
BEGIN;
DELETE FROM daily_sales WHERE day = DATE '2026-03-01';
INSERT INTO daily_sales SELECT created, count(*), sum(total) FROM orders
WHERE created = DATE '2026-03-01' GROUP BY created;
COMMIT;
```

## Когда это нужно

- ✅ Отчёты и модели по данным из нескольких систем.
- ❌ Один отчёт по одной небольшой базе: хватит запроса или представления.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | источники и приёмники, batch и stream, ETL и ELT, повторный запуск |
| [2. Продвинутая теория](advanced.ru.md) | слои данных, SLA, повторы и очередь ошибок |
| [3. Экспертная теория](expert.ru.md) | гарантии доставки, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn data-engineering 01-data-pipelines level 5` |
| 6. Тесты | ещё не создан — `/learn data-engineering 01-data-pipelines level 6` |

## Связанные материалы

- Дальше: [02 · Форматы файлов](../02-file-formats/overview.ru.md), [04 · Стратегии загрузки](../04-loading-strategies/overview.ru.md)
- [SQL](../../../sql/overview.ru.md), [Kafka](../../../kafka/overview.ru.md)
