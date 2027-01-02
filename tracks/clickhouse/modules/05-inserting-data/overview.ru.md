---
title: "Загрузка данных"
lang: ru
track: clickhouse
kind: module
doc: overview
slug: 05-inserting-data
part: 2
levels: [1, 2, 3, 4]
tags: [clickhouse, async-insert, batching, deduplication, idempotency, formats, ingestion]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2027-01-02
---

# Загрузка данных

🌐 **Русский** · [English](overview.en.md)

## Коротко

Загрузка данных в ClickHouse определяет здоровье всего кластера: пакеты нужного размера дают мало частей, а ошибки в повторных попытках — дубликаты. Модуль разбирает пакетную и асинхронную вставку, форматы, обработку некорректных строк, атомарность и дедупликацию повторов. Здесь есть неочевидные умолчания: лишние поля JSON молча отбрасываются, а большой `INSERT` может записаться наполовину.

## Ключевые идеи

- Один пакет — одна часть (на партицию): вставляй крупно.
- Асинхронные вставки собирают мелкие пакеты на стороне сервера.
- Атомарен один блок, а не весь большой `INSERT`.
- Повтор того же пакета можно сделать безопасным дедупликацией.
- Проверяй настройки разбора: многие ошибки по умолчанию не ошибки.

## Минимальный пример

```python
import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
client.command("CREATE OR REPLACE TABLE demo_events (id UInt32, level String) "
               "ENGINE = MergeTree ORDER BY tuple()")

rows = [[i, "info" if i % 10 else "error"] for i in range(10_000)]
summary = client.insert("demo_events", rows, column_names=["id", "level"])
print("written:", summary.written_rows)
print("errors:", client.query("SELECT countIf(level = 'error') FROM demo_events").result_rows[0][0])
```

```text
written: 10000
errors: 1000
```

## Когда применять, а когда нет

- ✅ Пакеты от тысяч строк, отправляемые приложением или очередью.
- ✅ Асинхронные вставки, когда источников много и каждый шлёт понемногу.
- ❌ Вставка по строке в цикле с ожиданием ответа.
- ❌ `wait_for_async_insert = 0` там, где потеря данных недопустима.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | пакеты, `INSERT SELECT`, форматы, файлы |
| [2. Продвинутая теория](advanced.ru.md) | асинхронные вставки, ошибки разбора, атомарность, дедупликация |
| [3. Экспертная теория](expert.ru.md) | путь вставки, справочник настроек, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn clickhouse 05-inserting-data level 5` |
| 6. Тесты | ещё не создан — `/learn clickhouse 05-inserting-data level 6` |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- Пререквизиты: [основы ClickHouse](../01-clickhouse-basics/overview.ru.md), [MergeTree](../03-mergetree-and-primary-key/overview.ru.md)
- Дальше: [06 · Материализованные представления и проекции](../06-materialized-views-and-projections/overview.ru.md)
- [Семантика доставки в Kafka](../../../kafka/modules/05-delivery-semantics/overview.ru.md) — повторы и идемпотентность
- [Producer в Kafka](../../../kafka/modules/02-producers/overview.ru.md) — пакетирование на стороне источника
- [clickhouse-client — консольный клиент ClickHouse](../../tools/clickhouse-client/overview.ru.md)
- [clickhouse-connect — клиент ClickHouse для Python](../../libraries/clickhouse-connect/overview.ru.md)
- [ClickHouse.Driver — клиент ClickHouse для .NET](../../libraries/clickhouse-driver-dotnet/overview.ru.md)
