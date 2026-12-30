---
title: "Стратегии загрузки"
lang: ru
track: data-engineering
kind: module
doc: overview
slug: 04-loading-strategies
part: 1
levels: [1, 2, 3, 4]
tags: [data-engineering, incremental-load, cdc, idempotency, backfill, upsert]
versions: "Python 3.13; DuckDB 2.0"
status: draft
updated: 2026-12-30
---

# Стратегии загрузки

🌐 **Русский** · [English](overview.en.md)

## Коротко

Перечитывать всю таблицу каждый раз дорого, брать только новое — ловко, но легко потерять изменения. Выбор стратегии загрузки — это выбор того, какие изменения источника не должны пропасть.

## Ключевые идеи

- Полная перезагрузка проста и верна, пока данных мало.
- Водяной знак пропускает поздно зафиксированные строки и удаления.
- Перекрытие плюс upsert делает загрузку устойчивой.
- CDC читает журнал базы и видит всё, включая удаления.

## Минимальный пример

```sql
INSERT INTO target SELECT * FROM changes
ON CONFLICT (id) DO UPDATE SET status = excluded.status, updated_at = excluded.updated_at;
```

## Когда это нужно

- ✅ Таблицы, которые не успевают перечитываться целиком.
- ❌ Справочник из ста строк — перезагружайте целиком.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | полная и инкрементальная загрузка, водяной знак, upsert, удаления, CDC |
| [2. Продвинутая теория](advanced.ru.md) | перекрытие и дедупликация, backfill, порядок изменений |
| [3. Экспертная теория](expert.ru.md) | устройство CDC, снимок плюс поток, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn data-engineering 04-loading-strategies level 5` |
| 6. Тесты | ещё не создан — `/learn data-engineering 04-loading-strategies level 6` |

## Связанные материалы

- Раньше: [01 · Конвейеры данных](../01-data-pipelines/overview.ru.md)
- Дальше: [05 · Оркестрация](../05-orchestration/overview.ru.md)
- [PostgreSQL: репликация](../../../postgresql/overview.ru.md), [Kafka](../../../kafka/overview.ru.md)
