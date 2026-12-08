---
title: "Партиции, TTL и хранение: экспертная теория"
lang: ru
track: clickhouse
kind: module
doc: expert
slug: 09-partitioning-ttl-and-storage
part: 2
tags: [clickhouse, partitioning, ttl, storage-tiers, object-storage, data-retention]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Партиции, TTL и хранение: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Идентификатор партиции входит в имя части: `202610_1_1_0` — партиция, минимальный и максимальный номер блока, уровень слияния. Для каждой части хранятся минимальное и максимальное значения колонок ключа партиционирования, и запрос с фильтром по ним пропускает лишние части целиком.

```sql
CREATE TABLE m (d Date, v UInt32) ENGINE = MergeTree PARTITION BY toYYYYMM(d) ORDER BY v;
INSERT INTO m SELECT toDate('2026-01-01') + number % 90, number FROM numbers(90000);

SELECT * FROM (EXPLAIN indexes = 1 SELECT count(v) FROM m WHERE d = '2026-02-10')
FORMAT TSVRaw;
```

```text
Output: count(v)

Aggregating
│  Keys:
│  Aggregates: count(v)
│  Skip merging: 0
└──ReadFromMergeTree (learn.m)
      Read type: Default
      Parts: 1 | Granules: 3
      Output: v
      Prewhere filter
      Prewhere filter column:  d = '2026-02-10'
      Indexes:
        Min-Max
          Keys:
            d
          Condition: (d in [20494, 20494])
          Parts: 1/3
          Granules: 3/11
        Partition
          Keys:
            toYYYYMM(d)
          Condition: (toYYYYMM(d) in [202602, 202602])
          Parts: 1/1
          Granules: 3/3
        PrimaryKey
          Condition: true
          Parts: 1/1
          Granules: 3/3
        Ranges: 1
```

Для каждой части заранее вычислены и сроки TTL. Фоновые слияния выбирают части с наступившим сроком не чаще, чем раз в `merge_with_ttl_timeout` (по умолчанию 4 часа) на партицию, чтобы TTL не занял все ресурсы.

Перемещение части между дисками — копирование и атомарная подмена. Когда свободного места на первом томе остаётся меньше доли `move_factor` (по умолчанию 0.1), части переносятся на следующий том автоматически.

## Справочник

### Операции с партициями

| `ALTER TABLE t …` | Смысл |
|---|---|
| `DROP PARTITION p` | удалить |
| `DETACH PARTITION p` | убрать в `detached` |
| `ATTACH PARTITION p` | вернуть |
| `ATTACH PARTITION p FROM t2` | добавить копию из другой таблицы |
| `REPLACE PARTITION p FROM t2` | подменить копией |
| `MOVE PARTITION p TO TABLE t2` | перенести в таблицу |
| `MOVE PARTITION p TO DISK/VOLUME` | перенести на диск или том |
| `FREEZE PARTITION p WITH NAME 'x'` | локальный снимок жёсткими ссылками |
| `FETCH PARTITION p FROM 'путь'` | скачать с другой реплики |
| `DROP DETACHED PARTITION p` | удалить отсоединённое |

Партицию указывают значением выражения или идентификатором `ID '…'`.

```sql
CREATE TABLE f (d Date) ENGINE = MergeTree PARTITION BY toYYYYMM(d) ORDER BY d;
INSERT INTO f VALUES ('2026-10-01'), ('2026-11-01');

ALTER TABLE f FREEZE PARTITION 202610 WITH NAME 'learn' FORMAT Null;
ALTER TABLE f DROP PARTITION ID '202611';
SELECT * FROM f;
```

```text
┌──────────d─┐
│ 2026-10-01 │
└────────────┘
```

### TTL

| Форма | Действие |
|---|---|
| `col Type TTL expr` | значение колонки → по умолчанию |
| `TTL expr` / `TTL expr DELETE` | удалить строки |
| `TTL expr DELETE WHERE …` | удалить часть строк |
| `TTL expr GROUP BY … SET …` | прореживание |
| `TTL expr RECOMPRESS CODEC(…)` | пережать |
| `TTL expr TO DISK 'd'` / `TO VOLUME 'v'` | перенести |
| `ALTER TABLE … MODIFY TTL …` | изменить |
| `ALTER TABLE … REMOVE TTL` | убрать |
| `ALTER TABLE … MATERIALIZE TTL` | применить к имеющимся частям |

### Настройки и системные таблицы

| Настройка | По умолчанию | Смысл |
|---|---|---|
| `merge_with_ttl_timeout` | 14400 | пауза между слияниями по TTL, с |
| `merge_with_recompression_ttl_timeout` | 14400 | то же для пережатия |
| `ttl_only_drop_parts` | 0 | TTL не переписывает части, а удаляет просроченные целиком |
| `materialize_ttl_after_modify` | 1 | применять новый TTL к старым данным |
| `max_partitions_per_insert_block` | 100 | предел партиций в одной вставке |
| `max_table_size_to_drop`, `max_partition_size_to_drop` | 50 GB | защита от удаления большого |

Системные таблицы: `system.parts`, `system.detached_parts`, `system.disks`, `system.storage_policies`, `system.moves`, `system.part_log`, `system.dropped_tables`.

Удалённую по ошибке таблицу обычной базы (`Atomic`) некоторое время можно вернуть:

```sql
CREATE TABLE precious (x UInt8) ENGINE = MergeTree ORDER BY x;
INSERT INTO precious VALUES (42);
DROP TABLE precious;
UNDROP TABLE precious;
SELECT x FROM precious;
```

```text
┌──x─┐
│ 42 │
└────┘
```

## Подвохи

### Просроченные строки ещё видны

```sql
CREATE TABLE lazy (ts DateTime('UTC')) ENGINE = MergeTree ORDER BY ts
TTL ts + INTERVAL 1 DAY;

SYSTEM STOP MERGES lazy;
INSERT INTO lazy VALUES ('2020-01-01 00:00:00'), ('2100-01-01 00:00:00');
SELECT count() AS visible, countIf(ts + INTERVAL 1 DAY > now()) AS alive FROM lazy;
```

```text
┌─visible─┬─alive─┐
│       2 │     1 │
└─────────┴───────┘
```

Слияния здесь остановлены намеренно, но и без этого между сроком и удалением проходит время. Если устаревшее не должно попадать в ответ, добавь условие в запрос.

### `ttl_only_drop_parts` не запрещает удаление строк

```sql
CREATE TABLE mixed (ts DateTime('UTC')) ENGINE = MergeTree ORDER BY ts
TTL ts + INTERVAL 1 DAY
SETTINGS ttl_only_drop_parts = 1;

INSERT INTO mixed VALUES ('2020-01-01 00:00:00'), ('2100-01-01 00:00:00');
SELECT sleep(1) FORMAT Null;
SELECT count() AS rows FROM mixed;

OPTIMIZE TABLE mixed FINAL;
SELECT count() AS rows FROM mixed;
```

```text
┌─rows─┐
│    2 │
└──────┘
┌─rows─┐
│    1 │
└──────┘
```

С этой настройкой TTL сам не переписывает часть, где просрочено не всё: он ждёт и удаляет её целиком. Но любое обычное слияние такой части всё равно отфильтрует просроченные строки. Настройка управляет расходом ресурсов, а не сроком жизни строк, и хороша при партициях по тому же времени, что и TTL.

### Партиция не заменяет ключ сортировки

```sql
CREATE TABLE by_user (user_id UInt32, d Date)
ENGINE = MergeTree PARTITION BY toYYYYMM(d) ORDER BY d;
INSERT INTO by_user SELECT number % 1000, toDate('2026-01-01') + number % 90 FROM numbers(300000);

SELECT sum(rows) AS rows_to_read
FROM (EXPLAIN ESTIMATE SELECT count(d) FROM by_user WHERE user_id = 7);
```

```text
┌─rows_to_read─┐
│       300000 │
└──────────────┘
```

Фильтр по `user_id` читает всё: этой колонки нет ни в ключе партиций, ни в ключе сортировки.

### Опечатка в номере партиции не даёт ошибки

```sql
ALTER TABLE by_user DROP PARTITION 999999;
SELECT count() AS rows FROM by_user;
```

```text
┌───rows─┐
│ 300000 │
└────────┘
```

Команда молча ничего не сделала. В скриптах очистки проверяй `system.parts` до и после.

## Компромиссы и альтернативы

- Мелкие партиции дают точное удаление, но больше частей и медленнее слияния и запросы.
- Прореживание экономит место и необратимо теряет детали.
- Объектное хранилище дешевле и отделяет объём от серверов, но добавляет задержку и зависимость от сети.
- `FREEZE` — быстрый локальный снимок, а не резервная копия: он на тех же дисках.

## Вопросы с собеседований

**1. Для чего нужно партиционирование?**

<details><summary>Ответ</summary>

Для управления данными крупными кусками: удалять, переносить, подменять периоды. Пропуск лишних частей в запросах — побочная польза.

</details>

**2. Почему много партиций — плохо?**

<details><summary>Ответ</summary>

Части разных партиций не сливаются: растут их число, метаданные и время запросов и запуска сервера.

</details>

**3. Когда выполняется TTL?**

<details><summary>Ответ</summary>

При фоновых слияниях, не точно в срок; принудительно — `OPTIMIZE` или `MATERIALIZE TTL`.

</details>

**4. Что делает `ttl_only_drop_parts`?**

<details><summary>Ответ</summary>

TTL не переписывает части ради отдельных строк: по сроку удаляются только полностью просроченные. Обычные слияния по-прежнему отбрасывают просроченное.

</details>

**5. Как исправить данные за прошлый месяц в таблице на миллиарды строк?**

<details><summary>Ответ</summary>

Собрать исправленный месяц в отдельной таблице и выполнить `REPLACE PARTITION`.

</details>

**6. Чем `DETACH` отличается от `DROP`?**

<details><summary>Ответ</summary>

Данные остаются в `detached` и могут быть присоединены обратно.

</details>

**7. Что такое том и политика хранения?**

<details><summary>Ответ</summary>

Том — группа дисков; политика — упорядоченный список томов, который назначают таблице.

</details>

**8. Как устроить «горячее» и «холодное» хранение?**

<details><summary>Ответ</summary>

Политика из двух томов и `TTL … TO VOLUME 'cold'`.

</details>

**9. Является ли `FREEZE` резервной копией?**

<details><summary>Ответ</summary>

Нет: это жёсткие ссылки на тех же дисках. Для копии нужны `BACKUP` или выгрузка на другое хранилище.

</details>

**10. Что произойдёт при `MODIFY TTL` на большой таблице?**

<details><summary>Ответ</summary>

По умолчанию новый TTL применяется к имеющимся данным мутацией, что может быть тяжело.

</details>

## Шпаргалка

| Хочу | Как |
|---|---|
| Удалить месяц | `DROP PARTITION 202610` |
| Временно убрать | `DETACH` / `ATTACH` |
| Подменить период | `REPLACE PARTITION … FROM` |
| Хранить 90 дней | `TTL ts + INTERVAL 90 DAY` |
| Обезличить колонку | TTL колонки |
| Сжать историю | `RECOMPRESS CODEC(ZSTD(9))` |
| Дешёвый диск | `TTL … TO VOLUME 'cold'` |
| Список партиций | `system.parts` с `active` |

## Связанные материалы

- [Партиционирование в PostgreSQL](../../../postgresql/modules/10-partitioning/expert.ru.md)
- [Квиз](quiz.ru.md) и [упражнения](exercises.ru.md)

## Источники

- [ClickHouse: Manipulating partitions and parts](https://clickhouse.com/docs/sql-reference/statements/alter/partition)
- [ClickHouse: Managing data with TTL](https://clickhouse.com/docs/guides/developer/ttl)
- [ClickHouse: MergeTree, multiple volumes and TTL](https://clickhouse.com/docs/engines/table-engines/mergetree-family/mergetree)
- [ClickHouse: External disks for storing data](https://clickhouse.com/docs/operations/storing-data)
- [ClickHouse: Table partitions](https://clickhouse.com/docs/partitions)
