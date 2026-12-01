---
title: "Секционирование: продвинутая теория"
lang: ru
track: mssql
kind: module
doc: advanced
slug: 10-partitioning
part: 3
tags: [mssql,partitioning,partition-switch,sliding-window]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Секционирование: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Уникальные индексы

Ключ уникального **выровненного** индекса должен содержать столбец секционирования. Поэтому `PRIMARY KEY (id)` на такой схеме не создать (ошибка 1908) — только `(day, id)`.

## SWITCH: мгновенный перенос секции

Меняются только метаданные. Приёмная таблица должна иметь совместимую структуру и индексы, быть в той же файловой группе и пустой.

```sql
CREATE TABLE archive (id int NOT NULL, day date NOT NULL, v int,
    CONSTRAINT pk_arch PRIMARY KEY (day, id));
ALTER TABLE events SWITCH PARTITION 2 TO archive;
SELECT (SELECT COUNT(*) FROM archive), (SELECT COUNT(*) FROM events);   -- 2, 3
```

## SPLIT, MERGE и TRUNCATE

```sql
ALTER PARTITION SCHEME ps_month NEXT USED [PRIMARY];
ALTER PARTITION FUNCTION pf_month() SPLIT RANGE ('2026-04-01');   -- adds a boundary
ALTER PARTITION FUNCTION pf_month() MERGE RANGE ('2026-01-01');   -- removes a boundary
TRUNCATE TABLE events WITH (PARTITIONS (1));
```

`SPLIT` и `MERGE` по непустым секциям переносят данные и могут быть долгими. Держите пустые секции по краям.

## Скользящее окно

1. Добавить границу будущего периода (`SPLIT` пустой секции).
2. Переключить самую старую секцию в архивную таблицу (`SWITCH`).
3. Убрать лишнюю границу (`MERGE` пустой).

## Источники

- [ALTER TABLE SWITCH](https://learn.microsoft.com/sql/t-sql/statements/alter-table-transact-sql?view=sql-server-ver16)
- [ALTER PARTITION FUNCTION](https://learn.microsoft.com/sql/t-sql/statements/alter-partition-function-transact-sql?view=sql-server-ver16)

## Связанные материалы

- [Резервные копии](../12-backups-and-recovery/overview.ru.md)
