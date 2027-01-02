---
title: "Изменение данных и движки семейства MergeTree"
lang: ru
track: clickhouse
kind: module
doc: overview
slug: 08-updates-deletes-and-engines
part: 2
levels: [1, 2, 3, 4]
tags: [clickhouse, mutations, lightweight-delete, replacingmergetree, collapsingmergetree, final]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2027-01-02
---

# Изменение данных и движки семейства MergeTree

🌐 **Русский** · [English](overview.en.md)

## Коротко

Части MergeTree неизменяемы, поэтому «поменять одну строку» в ClickHouse — не то же самое, что в PostgreSQL. Есть три пути: **мутация** переписывает части, **легковесные** `DELETE` и `UPDATE` помечают строки или добавляют заплатки, а **объединяющие движки** вообще не меняют старое: вставляется новая версия строки, и лишние исчезают при слиянии. Модуль объясняет, что выбрать и почему до слияния нужны `FINAL` или агрегация.

## Ключевые идеи

- `ALTER TABLE … UPDATE/DELETE` — асинхронная тяжёлая операция, переписывающая части.
- `DELETE FROM` скрывает строки сразу, а место освобождается позже.
- `ReplacingMergeTree` оставляет последнюю версию строки с одним ключом сортировки.
- Слияния происходят когда угодно: до них в таблице лежат все версии.
- `FINAL` даёт объединённый результат во время запроса ценой скорости.
- Самое дешёвое удаление — `DROP PARTITION`.

## Минимальный пример

```sql
CREATE TABLE profiles (id UInt32, city String, updated UInt32)
ENGINE = ReplacingMergeTree(updated) ORDER BY id;

INSERT INTO profiles VALUES (1, 'Oslo', 1);
INSERT INTO profiles VALUES (1, 'Rome', 2);

SELECT * FROM profiles ORDER BY updated;
SELECT * FROM profiles FINAL;
```

```text
┌─id─┬─city─┬─updated─┐
│  1 │ Oslo │       1 │
│  1 │ Rome │       2 │
└────┴──────┴─────────┘
┌─id─┬─city─┬─updated─┐
│  1 │ Rome │       2 │
└────┴──────┴─────────┘
```

## Когда применять, а когда нет

- ✅ Поток изменений из OLTP-базы — `ReplacingMergeTree` с версией.
- ✅ Редкое точечное удаление по требованию пользователя — `DELETE FROM`.
- ❌ Обновление счётчика в строке на каждое событие.
- ❌ Частые мутации как часть обычной работы приложения.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | мутации, `DELETE FROM`, `ReplacingMergeTree` и `FINAL` |
| [2. Продвинутая теория](advanced.ru.md) | слежение за мутациями, `UPDATE` с заплатками, признак удаления, сворачивающие движки |
| [3. Экспертная теория](expert.ru.md) | внутреннее устройство, справочник, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn clickhouse 08-updates-deletes-and-engines level 5` |
| 6. Тесты | ещё не создан — `/learn clickhouse 08-updates-deletes-and-engines level 6` |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- Пререквизиты: [MergeTree и первичный ключ](../03-mergetree-and-primary-key/overview.ru.md)
- Дальше: [09 · Партиции, TTL и хранение](../09-partitioning-ttl-and-storage/overview.ru.md)
- [Транзакции и MVCC в PostgreSQL](../../../postgresql/modules/06-transactions/overview.ru.md) — другая модель изменения строк
- [Топики и хранение в Kafka](../../../kafka/modules/04-topics-and-retention/overview.ru.md) — compaction тоже оставляет последнее значение ключа
