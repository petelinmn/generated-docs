---
title: "Основы ClickHouse"
lang: ru
track: clickhouse
kind: module
doc: overview
slug: 01-clickhouse-basics
part: 1
levels: [1, 2, 3, 4]
tags: [clickhouse, olap, columnar-storage, sql, async-insert, aggregations]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2027-01-02
---

# Основы ClickHouse

🌐 **Русский** · [English](overview.en.md)

## Коротко

ClickHouse — колоночная СУБД для аналитики. Таблица хранится не по строкам, а по колонкам, поэтому отчёт по двум полям из ста читает только эти два, а однотипные значения рядом хорошо сжимаются. Запросы пишутся на SQL и выполняются параллельно блоками по десяткам тысяч строк. Модуль знакомит с запуском, клиентами, созданием таблиц, вставкой и первыми отчётами, а также с тем, что здесь работает не так, как в транзакционной базе.

## Ключевые идеи

- Колоночное хранение: платишь за те колонки, которые читаешь.
- У таблицы есть движок; обычный выбор — `MergeTree` с ключом сортировки `ORDER BY`.
- Данные вставляют пакетами: мелкие вставки сервер по умолчанию объединяет сам.
- Первичный ключ ускоряет чтение, но не запрещает дубликаты.
- Доступ — по нативному протоколу (порт 9000) или HTTP (порт 8123).

## Минимальный пример

```sql
CREATE TABLE events
(
    ts      DateTime('UTC'),
    user_id UInt32,
    action  LowCardinality(String),
    ms      UInt32
)
ENGINE = MergeTree
ORDER BY (action, ts);

INSERT INTO events
SELECT toDateTime('2026-12-01 00:00:00', 'UTC') + number,
       number % 1000,
       ['view', 'click', 'buy'][if(number % 20 = 0, 3, if(number % 4 = 0, 2, 1))],
       number % 500
FROM numbers(1000000);

SELECT action, count() AS events, uniqExact(user_id) AS users, round(avg(ms), 1) AS avg_ms
FROM events
GROUP BY action
ORDER BY events DESC;
```

```text
┌─action─┬─events─┬─users─┬─avg_ms─┐
│ view   │ 750000 │   750 │    250 │
│ click  │ 200000 │   200 │    250 │
│ buy    │  50000 │    50 │    240 │
└────────┴────────┴───────┴────────┘
```

## Когда применять, а когда нет

- ✅ Агрегации по большим объёмам событий, логов, метрик.
- ✅ Данные в основном добавляются и редко меняются.
- ❌ Транзакции, частые изменения отдельных строк, ограничения уникальности и внешние ключи.
- ❌ Выборка одной записи по ключу как основная нагрузка.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | колонки, запуск, клиенты, таблицы, первые отчёты |
| [2. Продвинутая теория](advanced.ru.md) | параметры, форматы, пакетные вставки, системные таблицы |
| [3. Экспертная теория](expert.ru.md) | внутреннее устройство, справочник, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn clickhouse 01-clickhouse-basics level 5` |
| 6. Тесты | ещё не создан — `/learn clickhouse 01-clickhouse-basics level 6` |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- Пререквизиты: SQL — [основы PostgreSQL](../../../postgresql/modules/01-postgresql-basics/overview.ru.md)
- Дальше: [02 · Типы данных и схема](../02-data-types-and-schema/overview.ru.md)
- [Хранение данных в проектировании систем](../../../system-design/modules/04-data-storage/overview.ru.md)
- [Иерархия памяти](../../../computer-architecture/modules/05-memory-hierarchy/overview.ru.md) — почему последовательное чтение колонки быстрое
- [clickhouse-client — консольный клиент ClickHouse](../../tools/clickhouse-client/overview.ru.md)
- [clickhouse-connect — клиент ClickHouse для Python](../../libraries/clickhouse-connect/overview.ru.md)
- [ClickHouse.Driver — клиент ClickHouse для .NET](../../libraries/clickhouse-driver-dotnet/overview.ru.md)
