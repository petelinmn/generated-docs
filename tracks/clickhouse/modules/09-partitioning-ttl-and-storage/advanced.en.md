---
title: "Partitions, TTL and storage: advanced"
lang: en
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

# Partitions, TTL and storage: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Choosing the partitioning key

Ask not "how is it searched" but "how is it deleted and moved". If data is kept a year and dropped by month, partition by month. Aim for no more than hundreds or a few thousand partitions per table. A safety net: one insert block cannot touch more than 100 partitions.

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

## Moving partitions between tables

`REPLACE PARTITION … FROM` atomically replaces a partition with a copy from another table of the same structure and keys, `MOVE PARTITION … TO TABLE` moves it. The recipe for fixing a period: build the right data aside and swap it in.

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

## Kinds of TTL

A column TTL replaces expired values with the default while keeping the row. A table TTL can delete only some rows (`DELETE WHERE`).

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

**Rollup** replaces old detailed rows with aggregates. The `GROUP BY` key must be a prefix of the primary key.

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

**Recompression** switches old parts to a stronger codec:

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

## Volumes and storage policies

A **disk** is a storage location, a **volume** a group of disks, a **policy** an ordered list of volumes. All are set in the server configuration. For a learning server a second directory is enough; put the file into `/etc/clickhouse-server/config.d/storage.xml` and run `SYSTEM RELOAD CONFIG`.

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

A table picks the policy with a setting, and a TTL with `TO VOLUME` moves old parts. The next example requires the configuration above.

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

Data that is already expired may be written to the cold volume right at insert. A partition can also be moved by hand: `ALTER TABLE … MOVE PARTITION … TO DISK` or `TO VOLUME`.

## Object storage

A disk can be S3-compatible storage (also Azure Blob and others). A local cache is usually placed in front. Do not put access keys into the configuration in plain text: use the environment or roles. The configuration from the documentation (not run on the learning server):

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

Object storage is cheaper per gigabyte, but every request has noticeable latency and a price, so it holds rarely read data or relies on the cache.

## Best practices

- Partition by time, usually by month.
- Align TTL with the partition so that parts are dropped whole (`ttl_only_drop_parts = 1`).
- Fix a period through a side table and `REPLACE PARTITION`.
- Watch free space and part counts per disk.
- Check background moves in `system.part_log`.

## Common mistakes

- Too fine partitions and the "too many parts" error.
- A TTL rewriting big parts every day.
- Removing part directories by hand.
- Forgetting that detached and frozen parts take disk space.

## Comparison with other tracks

| | `DROP PARTITION` | TTL `DELETE` | Mutation |
|---|---|---|---|
| Started by | you or a scheduler | the server in merges | you |
| Granularity | a partition | a row | a row |
| When | at once | when a merge gets there | after the rewrite |
| Cost | almost none | a merge | rewriting parts |

## Related materials

- Next: [expert theory](expert.en.md)
- [Backups in PostgreSQL](../../../postgresql/modules/12-backups-and-recovery/advanced.en.md): a copy and a snapshot are not the same

## Sources

- [ClickHouse: Choosing a partitioning key](https://clickhouse.com/docs/best-practices/choosing-a-partitioning-key)
- [ClickHouse: Manipulating partitions and parts](https://clickhouse.com/docs/sql-reference/statements/alter/partition)
- [ClickHouse: Managing data with TTL](https://clickhouse.com/docs/guides/developer/ttl)
- [ClickHouse: MergeTree, multiple volumes and TTL](https://clickhouse.com/docs/engines/table-engines/mergetree-family/mergetree)
- [ClickHouse: External disks for storing data](https://clickhouse.com/docs/operations/storing-data)
