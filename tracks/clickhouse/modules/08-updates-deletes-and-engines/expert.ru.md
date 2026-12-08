---
title: "Изменение данных и движки семейства MergeTree: экспертная теория"
lang: ru
track: clickhouse
kind: module
doc: expert
slug: 08-updates-deletes-and-engines
part: 2
tags: [clickhouse, mutations, lightweight-delete, replacingmergetree, collapsingmergetree, final]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Изменение данных и движки семейства MergeTree: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Мутация получает номер из той же последовательности, что и блоки вставки, и применяется только к частям с меньшими номерами: данные, вставленные позже, она не трогает. Каждая такая часть переписывается в новую; неизменившиеся колонки обычно не копируются, а связываются жёсткими ссылками.

Мутации таблицы применяются строго по порядку, поэтому одна «ядовитая» мутация задерживает все следующие.

`DELETE FROM` — тоже мутация, но дешёвая: она пишет только служебную колонку `_row_exists`.

```sql
CREATE TABLE t (id UInt32) ENGINE = MergeTree ORDER BY id;
INSERT INTO t SELECT number FROM numbers(100000);
DELETE FROM t WHERE id < 10;

SELECT command FROM system.mutations
WHERE database = currentDatabase() AND table = 't';

SELECT count() AS with_deleted FROM t SETTINGS apply_deleted_mask = 0;
```

```text
┌─command────────────────────────────────┐
│ (UPDATE _row_exists = 0 WHERE id < 10) │
└────────────────────────────────────────┘
┌─with_deleted─┐
│       100000 │
└──────────────┘
```

Объединяющая логика (`Replacing`, `Collapsing`, `Summing` и другие) выполняется только при слиянии частей **одной партиции**. Кроме того, при `optimize_on_insert = 1` она применяется уже к вставляемому блоку:

```sql
CREATE TABLE r (id UInt8, v UInt8) ENGINE = ReplacingMergeTree ORDER BY id;
INSERT INTO r VALUES (1, 1), (1, 2), (1, 3);
SELECT * FROM r;
```

```text
┌─id─┬─v─┐
│  1 │ 3 │
└────┴───┘
```

Без колонки версии побеждает строка, вставленная последней.

## Справочник

### Команды

| Команда | Смысл |
|---|---|
| `ALTER TABLE t UPDATE col = expr WHERE …` | мутация |
| `ALTER TABLE t DELETE WHERE …` | мутация с физическим удалением |
| `… IN PARTITION p` | ограничить мутацию партицией |
| `DELETE FROM t WHERE …` | легковесное удаление |
| `UPDATE t SET … WHERE …` | заплатки (бета) |
| `ALTER TABLE t APPLY DELETED MASK` | физически убрать помеченные строки |
| `ALTER TABLE t APPLY PATCHES` | встроить заплатки в части |
| `KILL MUTATION WHERE …` | отменить незавершённую мутацию |
| `OPTIMIZE TABLE t FINAL` | принудительное слияние |
| `TRUNCATE TABLE t` | очистить таблицу |

### Движки

| Движок | Что делает при слиянии |
|---|---|
| `MergeTree` | только объединяет части |
| `ReplacingMergeTree([ver[, is_deleted]])` | оставляет последнюю версию ключа |
| `SummingMergeTree([columns])` | складывает числовые колонки |
| `AggregatingMergeTree` | объединяет состояния агрегатов |
| `CoalescingMergeTree` | последнее не-`NULL` значение каждой колонки |
| `CollapsingMergeTree(sign)` | убирает пары `1` и `-1` |
| `VersionedCollapsingMergeTree(sign, ver)` | то же при любом порядке вставки |
| `GraphiteMergeTree` | прореживает метрики Graphite |

### Настройки

| Настройка | По умолчанию | Смысл |
|---|---|---|
| `mutations_sync` | 0 | ждать мутацию: 1 — здесь, 2 — на репликах |
| `alter_update_mode` | `heavy` | как выполнять `ALTER … UPDATE` |
| `lightweight_delete_mode` | `alter_update` | как выполнять `DELETE FROM` |
| `lightweight_deletes_sync` | 2 | ждать `DELETE FROM` |
| `apply_deleted_mask` | 1 | скрывать помеченные строки |
| `enable_lightweight_update` | 1 | разрешить `UPDATE` |
| `final` | 0 | добавлять `FINAL` ко всем таблицам запроса |
| `do_not_merge_across_partitions_select_final` | 0 | `FINAL` отдельно по партициям |
| `optimize_on_insert` | 1 | объединять уже при вставке |

## Подвохи

### Ключ в двух партициях не объединяется

```sql
CREATE TABLE p (id UInt8, day Date, ver UInt8)
ENGINE = ReplacingMergeTree(ver) PARTITION BY toYYYYMM(day) ORDER BY id;
INSERT INTO p VALUES (1, '2026-10-01', 1);
INSERT INTO p VALUES (1, '2026-11-01', 2);
OPTIMIZE TABLE p FINAL;

SELECT count() AS plain FROM p;
SELECT count() AS final FROM p FINAL;
SELECT count() AS per_partition FROM p FINAL
SETTINGS do_not_merge_across_partitions_select_final = 1;
```

```text
┌─plain─┐
│     2 │
└───────┘
┌─final─┐
│     1 │
└───────┘
┌─per_partition─┐
│             2 │
└───────────────┘
```

`OPTIMIZE FINAL` не помог: слияния не пересекают партиции. `FINAL` в запросе объединяет и их, а ускоряющая настройка это отключает — включай её только если ключ всегда живёт в одной партиции.

### Колонки ключа не изменить

```python
import re

import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
client.command("CREATE OR REPLACE TABLE demo_key (id UInt8, v UInt8) ENGINE = MergeTree ORDER BY id")
try:
    client.command("ALTER TABLE demo_key UPDATE id = 2 WHERE v = 0")
except Exception as error:
    print(re.search(r"\(([A-Z_]+)\)", str(error)).group(1))
```

```text
CANNOT_UPDATE_COLUMN
```

Чтобы «изменить» ключ, вставляют новую строку и удаляют старую.

### Версия решает, а не порядок вставки

```sql
CREATE TABLE late (id UInt8, name String, ver UInt8)
ENGINE = ReplacingMergeTree(ver) ORDER BY id;
INSERT INTO late VALUES (1, 'new', 2);
INSERT INTO late VALUES (1, 'old', 1);
SELECT name FROM late FINAL;
```

```text
┌─name─┐
│ new  │
└──────┘
```

Это защищает от опоздавших сообщений. Но если версии равны или берутся из часов разных машин, результат перестаёт быть предсказуемым по смыслу.

### Фильтр по значению и FINAL

```sql
SELECT count() AS without_final FROM late WHERE name = 'old';
SELECT count() AS with_final FROM late FINAL WHERE name = 'old';
```

```text
┌─without_final─┐
│             1 │
└───────────────┘
┌─with_final─┐
│          0 │
└────────────┘
```

Без `FINAL` фильтр находит устаревшие версии. С `FINAL` условие проверяется уже после объединения. По той же причине в запросе с `argMax` фильтр по изменяемым полям пишут в `HAVING`, а не в `WHERE`.

## Компромиссы и альтернативы

- Объединяющие движки дают дешёвую запись и дорогое или «не сразу правильное» чтение.
- Мутации дают чистые данные и быстрое чтение ценой переписывания.
- `Collapsing` считает агрегаты без `FINAL`, но требует знать прежнее состояние.
- Если данные часто меняются построчно и нужны транзакции, это работа для OLTP-базы.

## Вопросы с собеседований

**1. Почему `UPDATE` в ClickHouse не такой, как в PostgreSQL?**

<details><summary>Ответ</summary>

Части неизменяемы и колоночны: изменение требует переписать части либо добавить новые данные, которые объединятся позже.

</details>

**2. Что такое мутация?**

<details><summary>Ответ</summary>

Фоновая операция `ALTER TABLE UPDATE/DELETE`, переписывающая затронутые части; состояние — в `system.mutations`.

</details>

**3. Чем `DELETE FROM` отличается от `ALTER TABLE DELETE`?**

<details><summary>Ответ</summary>

Первый только помечает строки и сразу скрывает их; второй переписывает части без этих строк.

</details>

**4. Гарантирует ли `ReplacingMergeTree` уникальность?**

<details><summary>Ответ</summary>

Нет: дедупликация происходит при слияниях, время которых не определено, и только внутри партиции.

</details>

**5. Как получить актуальные строки прямо сейчас?**

<details><summary>Ответ</summary>

`FINAL` или `GROUP BY` ключа с `argMax(…, версия)`.

</details>

**6. Когда `CollapsingMergeTree` лучше `ReplacingMergeTree`?**

<details><summary>Ответ</summary>

Когда нужны быстрые суммы по текущему состоянию без `FINAL`, и писатель знает прежнюю строку.

</details>

**7. Что делать с застрявшей мутацией?**

<details><summary>Ответ</summary>

Прочитать `latest_fail_reason`, устранить причину или выполнить `KILL MUTATION`.

</details>

**8. Как удалить данные пользователя по юридическому требованию?**

<details><summary>Ответ</summary>

`ALTER TABLE DELETE` (или `DELETE FROM` и затем `APPLY DELETED MASK`) с проверкой завершения; не забыть приёмники представлений и резервные копии.

</details>

**9. Зачем колонка `is_deleted`?**

<details><summary>Ответ</summary>

Передать удаление вставкой: `FINAL` скрывает ключ, чья последняя версия помечена удалённой.

</details>

**10. Что такое patch part?**

<details><summary>Ответ</summary>

Маленькая часть с новыми значениями изменённых колонок и адресами строк; накладывается при чтении и позже сливается с данными.

</details>

## Шпаргалка

| Хочу | Как |
|---|---|
| Заменить строку | вставить новую версию в `ReplacingMergeTree` |
| Актуальное состояние | `FINAL` или `argMax` |
| Удалить немного строк | `DELETE FROM` |
| Удалить физически | `ALTER TABLE … DELETE` |
| Удалить период | `DROP PARTITION` |
| Исправить много строк разом | одна мутация |
| Дождаться | `SETTINGS mutations_sync = 2` |
| Отменить | `KILL MUTATION` |

## Связанные материалы

- [Надёжная доставка в Kafka](../../../kafka/modules/05-delivery-semantics/expert.ru.md) — откуда берутся повторы
- [Квиз](quiz.ru.md) и [упражнения](exercises.ru.md)

## Источники

- [ClickHouse: Mutations](https://clickhouse.com/docs/sql-reference/statements/alter#mutations)
- [ClickHouse: Lightweight DELETE](https://clickhouse.com/docs/sql-reference/statements/delete)
- [ClickHouse: Lightweight UPDATE](https://clickhouse.com/docs/sql-reference/statements/update)
- [ClickHouse: ReplacingMergeTree](https://clickhouse.com/docs/engines/table-engines/mergetree-family/replacingmergetree)
- [ClickHouse: CollapsingMergeTree](https://clickhouse.com/docs/engines/table-engines/mergetree-family/collapsingmergetree)
- [ClickHouse: CoalescingMergeTree](https://clickhouse.com/docs/engines/table-engines/mergetree-family/coalescingmergetree)
