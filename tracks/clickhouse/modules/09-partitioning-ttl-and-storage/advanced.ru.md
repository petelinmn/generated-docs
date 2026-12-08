---
title: "Партиции, TTL и хранение: продвинутая теория"
lang: ru
track: clickhouse
kind: module
doc: advanced
slug: 09-partitioning-ttl-and-storage
part: 2
tags: [clickhouse, partitioning, ttl, storage-tiers, object-storage, data-retention]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Партиции, TTL и хранение: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Выбор ключа партиционирования

Спроси не «как ищут», а «как удаляют и переносят». Если данные хранят год и удаляют помесячно — партиция по месяцу. Ориентир — не больше нескольких сотен-тысяч партиций на таблицу. Защита от ошибки: одна вставка не может затронуть более 100 партиций.

```python
import re

import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
client.command("CREATE OR REPLACE TABLE demo_days (d Date) ENGINE = MergeTree "
               "PARTITION BY d ORDER BY d")
try:
    client.command("INSERT INTO demo_days SELECT toDate('2026-01-01') + number FROM numbers(101)")
except Exception as error:
    print(re.search(r"\(([A-Z_]+)\)", str(error)).group(1))
```

```text
TOO_MANY_PARTS
```

## Перенос партиций между таблицами

`REPLACE PARTITION … FROM` атомарно подменяет партицию копией из другой таблицы с той же структурой и ключами, `MOVE PARTITION … TO TABLE` переносит её. Приём для исправления периода: собрать правильные данные в стороне и подменить.

```sql
CREATE TABLE sales (d Date, v UInt32) ENGINE = MergeTree PARTITION BY toYYYYMM(d) ORDER BY d;
CREATE TABLE sales_fix AS sales;

INSERT INTO sales VALUES ('2026-10-01', 999), ('2026-11-01', 10);
INSERT INTO sales_fix VALUES ('2026-10-01', 1), ('2026-10-02', 2);

ALTER TABLE sales REPLACE PARTITION 202610 FROM sales_fix;
SELECT d, v FROM sales ORDER BY d;
```

```text
┌──────────d─┬──v─┐
│ 2026-10-01 │  1 │
│ 2026-10-02 │  2 │
│ 2026-11-01 │ 10 │
└────────────┴────┘
```

## Виды TTL

TTL колонки заменяет просроченные значения значением по умолчанию, оставляя строку. Табличный TTL может удалять только часть строк (`DELETE WHERE`).

```sql
CREATE TABLE requests
(
    ts    DateTime('UTC'),
    level LowCardinality(String),
    ip    String TTL ts + INTERVAL 7 DAY
)
ENGINE = MergeTree ORDER BY ts
TTL ts + INTERVAL 1 MONTH DELETE WHERE level = 'debug';

INSERT INTO requests VALUES
    ('2020-01-01 00:00:00', 'debug', '10.0.0.1'), ('2020-01-01 00:00:00', 'error', '10.0.0.2');

OPTIMIZE TABLE requests FINAL;
SELECT level, ip FROM requests;
```

```text
┌─level─┬─ip─┐
│ error │    │
└───────┴────┘
```

**Прореживание (rollup)** заменяет старые подробные строки агрегатами. Ключ `GROUP BY` должен быть префиксом первичного ключа.

```sql
CREATE TABLE hits (site String, ts DateTime('UTC'), hits UInt64)
ENGINE = MergeTree
PRIMARY KEY (site, toStartOfDay(ts))
ORDER BY (site, toStartOfDay(ts), ts)
TTL ts + INTERVAL 1 MONTH
    GROUP BY site, toStartOfDay(ts) SET hits = sum(hits);

INSERT INTO hits VALUES
    ('a', '2020-01-01 01:00:00', 1), ('a', '2020-01-01 02:00:00', 2), ('a', '2020-01-01 03:00:00', 3);

OPTIMIZE TABLE hits FINAL;
SELECT site, toStartOfDay(ts) AS day, hits FROM hits;
```

```text
┌─site─┬─────────────────day─┬─hits─┐
│ a    │ 2020-01-01 00:00:00 │    6 │
└──────┴─────────────────────┴──────┘
```

**Пережатие** переводит старые части на более сильный кодек:

```sql
CREATE TABLE archive (d Date, body String)
ENGINE = MergeTree ORDER BY d
TTL d + INTERVAL 1 MONTH RECOMPRESS CODEC(ZSTD(9));

INSERT INTO archive VALUES ('2020-01-01', 'text');
OPTIMIZE TABLE archive FINAL;

SELECT default_compression_codec AS codec FROM system.parts
WHERE database = currentDatabase() AND table = 'archive' AND active;
```

```text
┌─codec───┐
│ ZSTD(9) │
└─────────┘
```

## Тома и политики хранения

**Диск** — место хранения, **том (volume)** — группа дисков, **политика** — упорядоченный список томов. Всё это задаётся в конфигурации сервера. Для учебного сервера хватит второго каталога; файл кладут в `/etc/clickhouse-server/config.d/storage.xml` и выполняют `SYSTEM RELOAD CONFIG`.

```xml
<clickhouse>
  <storage_configuration>
    <disks>
      <cold_disk>
        <path>/var/lib/clickhouse/cold/</path>
      </cold_disk>
    </disks>
    <policies>
      <tiered>
        <volumes>
          <hot><disk>default</disk></hot>
          <cold><disk>cold_disk</disk></cold>
        </volumes>
      </tiered>
    </policies>
  </storage_configuration>
</clickhouse>
```

Таблица выбирает политику настройкой, а TTL с `TO VOLUME` переносит старые части. Следующий пример требует конфигурацию выше.

```sql
CREATE TABLE tiered_log (ts DateTime('UTC'), v UInt32)
ENGINE = MergeTree ORDER BY ts
TTL ts + INTERVAL 30 DAY TO VOLUME 'cold'
SETTINGS storage_policy = 'tiered';

INSERT INTO tiered_log VALUES ('2020-01-01 00:00:00', 1);
INSERT INTO tiered_log VALUES ('2100-01-01 00:00:00', 2);

SELECT sleep(1) FORMAT Null;
SELECT v FROM tiered_log ORDER BY v;
SELECT disk_name, sum(rows) AS rows FROM system.parts
WHERE database = currentDatabase() AND table = 'tiered_log' AND active
GROUP BY disk_name
ORDER BY disk_name;
```

```text
┌─v─┐
│ 1 │
│ 2 │
└───┘
┌─disk_name─┬─rows─┐
│ cold_disk │    1 │
│ default   │    1 │
└───────────┴──────┘
```

Уже просроченные данные могут быть записаны на холодный том сразу при вставке. Переместить партицию можно и вручную: `ALTER TABLE … MOVE PARTITION … TO DISK` или `TO VOLUME`.

## Объектное хранилище

Диском может быть S3-совместимое хранилище (а также Azure Blob и другие). Перед ним обычно ставят локальный кеш. Ключи доступа не пишут в конфигурацию открытым текстом: используют окружение или роли. Конфигурация из документации (на учебном сервере она не запускалась):

```xml
<clickhouse>
  <storage_configuration>
    <disks>
      <s3>
        <type>s3</type>
        <endpoint>https://s3.eu-west-1.amazonaws.com/example-bucket/data/</endpoint>
        <use_environment_credentials>1</use_environment_credentials>
      </s3>
      <s3_cache>
        <type>cache</type>
        <disk>s3</disk>
        <path>s3_cache/</path>
        <max_size>10Gi</max_size>
      </s3_cache>
    </disks>
    <policies>
      <s3_cached>
        <volumes>
          <main><disk>s3_cache</disk></main>
        </volumes>
      </s3_cached>
    </policies>
  </storage_configuration>
</clickhouse>
```

Объектное хранилище дешевле за гигабайт, но каждое обращение имеет заметную задержку и стоимость, поэтому на нём держат редко читаемое или полагаются на кеш.

## Лучшие практики

- Партиционировать по времени, обычно по месяцу.
- Согласовывать TTL с партицией, чтобы части удалялись целиком (`ttl_only_drop_parts = 1`).
- Исправления периода — через отдельную таблицу и `REPLACE PARTITION`.
- Следить за свободным местом и числом частей по дискам.
- Проверять фоновые переносы в `system.part_log`.

## Частые ошибки

- Слишком мелкие партиции и ошибка «too many parts».
- TTL, переписывающий большие части каждый день.
- Удалять каталоги частей руками.
- Забывать, что отсоединённые и замороженные части занимают диск.

## Сравнение с другими треками

| | `DROP PARTITION` | TTL `DELETE` | Мутация |
|---|---|---|---|
| Кто запускает | ты или планировщик | сервер при слияниях | ты |
| Гранулярность | партиция | строка | строка |
| Когда | сразу | когда дойдёт слияние | после переписывания |
| Цена | почти ничего | слияние | переписывание частей |

## Связанные материалы

- Дальше: [экспертная теория](expert.ru.md)
- [Резервные копии в PostgreSQL](../../../postgresql/modules/12-backups-and-recovery/advanced.ru.md) — копия и снимок не одно и то же

## Источники

- [ClickHouse: Choosing a partitioning key](https://clickhouse.com/docs/best-practices/choosing-a-partitioning-key)
- [ClickHouse: Manipulating partitions and parts](https://clickhouse.com/docs/sql-reference/statements/alter/partition)
- [ClickHouse: Managing data with TTL](https://clickhouse.com/docs/guides/developer/ttl)
- [ClickHouse: MergeTree, multiple volumes and TTL](https://clickhouse.com/docs/engines/table-engines/mergetree-family/mergetree)
- [ClickHouse: External disks for storing data](https://clickhouse.com/docs/operations/storing-data)
