---
title: "Партиции, TTL и хранение"
lang: ru
track: clickhouse
kind: module
doc: overview
slug: 09-partitioning-ttl-and-storage
part: 2
levels: [1, 2, 3, 4]
tags: [clickhouse, partitioning, ttl, storage-tiers, object-storage, data-retention]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2027-01-02
---

# Партиции, TTL и хранение

🌐 **Русский** · [English](overview.en.md)

## Коротко

Данные в аналитической базе живут долго и копятся быстро, поэтому управлять приходится не строками, а крупными кусками. **Партиция** — группа частей с общим значением выражения, которую можно целиком удалить, отсоединить или перенести. **TTL** автоматически удаляет, прореживает, пережимает или перемещает старое. **Политика хранения** раскладывает части по дискам: свежие — на быстрые, старые — на дешёвые, в том числе объектное хранилище.

## Ключевые идеи

- Партиционирование — инструмент управления данными, а не ускорения запросов.
- Обычный выбор — по месяцу; партиций должно быть немного.
- Слияния не объединяют части разных партиций.
- TTL применяется при слияниях, поэтому не в точный момент.
- Удалить целую часть по TTL намного дешевле, чем переписать её.
- Тома позволяют держать старые данные на дешёвом носителе.

## Минимальный пример

```sql
CREATE TABLE logs (ts DateTime('UTC'), level LowCardinality(String), msg String)
ENGINE = MergeTree
PARTITION BY toYYYYMM(ts)
ORDER BY (level, ts);

INSERT INTO logs VALUES
    ('2026-10-05 10:00:00', 'info', 'a'), ('2026-11-05 10:00:00', 'error', 'b'),
    ('2026-12-05 10:00:00', 'info', 'c');

SELECT partition, sum(rows) AS rows
FROM system.parts
WHERE database = currentDatabase() AND table = 'logs' AND active
GROUP BY partition
ORDER BY partition;

ALTER TABLE logs DROP PARTITION 202610;
SELECT count() AS rows FROM logs;
```

```text
┌─partition─┬─rows─┐
│ 202610    │    1 │
│ 202611    │    1 │
│ 202612    │    1 │
└───────────┴──────┘
┌─rows─┐
│    2 │
└──────┘
```

## Когда применять, а когда нет

- ✅ Хранить логи 90 дней — партиции по месяцу или дню и TTL.
- ✅ Годы истории, читаемой редко, — перенос на дешёвый том.
- ❌ Партиция на каждого клиента или пользователя.
- ❌ TTL как точный таймер удаления по секундам.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | партиции, их просмотр и удаление, TTL на удаление |
| [2. Продвинутая теория](advanced.ru.md) | операции с партициями, виды TTL, тома и политики, объектное хранилище |
| [3. Экспертная теория](expert.ru.md) | внутреннее устройство, справочник, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn clickhouse 09-partitioning-ttl-and-storage level 5` |
| 6. Тесты | ещё не создан — `/learn clickhouse 09-partitioning-ttl-and-storage level 6` |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- Пререквизиты: [MergeTree](../03-mergetree-and-primary-key/overview.ru.md), [изменения и удаления](../08-updates-deletes-and-engines/overview.ru.md)
- Дальше: [10 · Производительность запросов](../10-query-performance/overview.ru.md)
- [Партиционирование в PostgreSQL](../../../postgresql/modules/10-partitioning/overview.ru.md)
- [Жизненный цикл индексов в OpenSearch](../../../opensearch/modules/08-index-lifecycle/overview.ru.md) — ротация индексов решает ту же задачу
- [Рецепт: аналитика логов в ClickHouse](../../recipes/log-analytics/overview.ru.md)
