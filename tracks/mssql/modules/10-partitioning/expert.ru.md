---
title: "Секционирование: экспертная теория"
lang: ru
track: mssql
kind: module
doc: expert
slug: 10-partitioning
part: 3
tags: [mssql,partitioning,partition-switch,sliding-window]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Секционирование: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Секция — отдельная часть хранения (HoBT) таблицы или индекса; `sys.partitions` содержит по строке на каждую. Оптимизатор отбрасывает ненужные секции (partition elimination), если по ключу секционирования есть подходящее условие.

## Справочник

| Объект или приём | Назначение |
|---|---|
| `sys.partition_functions`, `sys.partition_range_values` | функции и границы |
| `$PARTITION.f(value)` | номер секции для значения |
| `TRUNCATE ... WITH (PARTITIONS (...))` | очистить секции |
| `ALTER INDEX ... REBUILD PARTITION = n` | обслужить одну секцию |
| `LOCK_ESCALATION = AUTO` | эскалация до секции |
| разные файловые группы | разные диски, поэтапное восстановление |

## Подвохи

- Невыровненный уникальный индекс создать можно (`ON [PRIMARY]`), но тогда `SWITCH` не работает (ошибка 7733).
- Запрос без условия по ключу секционирования обходит все секции.
- Функция общая для всех таблиц на её схеме: `SPLIT` затрагивает их все.
- Секционирование не заменяет индексы.

```sql
CREATE UNIQUE INDEX ux_id ON events (id);                  -- error 1908
CREATE UNIQUE INDEX ux_id2 ON events (id) ON [PRIMARY];    -- non-aligned: allowed
ALTER TABLE events SWITCH PARTITION 2 TO archive;          -- error 7733
```

## Компромиссы

| | Секционирование | Отдельные таблицы | Фильтрованный индекс |
|---|---|---|---|
| для приложения | одна таблица | надо выбирать таблицу | одна таблица |
| удаление периода | `SWITCH`/`TRUNCATE` | `DROP` | обычный `DELETE` |
| глобальная уникальность | ограничена | трудна | обычная |

## Вопросы с собеседований

**1. Что нужно для секционирования?**

<details><summary>Ответ</summary>

Функция, схема и таблица на схеме.

</details>

**2. Сколько секций дают три границы?**

<details><summary>Ответ</summary>

Четыре.

</details>

**3. `LEFT` против `RIGHT`?**

<details><summary>Ответ</summary>

К какой секции относится граничное значение.

</details>

**4. Почему первичный ключ содержит дату?**

<details><summary>Ответ</summary>

Уникальный выровненный индекс должен включать ключ секционирования.

</details>

**5. Что делает `SWITCH`?**

<details><summary>Ответ</summary>

Переносит секцию изменением метаданных.

</details>

**6. Подвох: ускорит ли секционирование любой запрос?**

<details><summary>Ответ</summary>

Нет.

</details>

**7. Что такое partition elimination?**

<details><summary>Ответ</summary>

Чтение только нужных секций.

</details>

**8. Почему `SPLIT` может быть долгим?**

<details><summary>Ответ</summary>

Перемещает строки непустой секции.

</details>

**9. Что мешает `SWITCH`?**

<details><summary>Ответ</summary>

Невыровненный индекс, несовместимая структура, непустая приёмная секция.

</details>

**10. Как удалить старые данные быстро?**

<details><summary>Ответ</summary>

`TRUNCATE` секции или `SWITCH` и `DROP`.

</details>

## Шпаргалка

- Для дат — `RANGE RIGHT`.
- Пустые секции по краям.
- Индексы выравнивать.

## Источники

- [Partitioned tables and indexes](https://learn.microsoft.com/sql/relational-databases/partitions/partitioned-tables-and-indexes?view=sql-server-ver16)
- [$PARTITION](https://learn.microsoft.com/sql/t-sql/functions/partition-transact-sql?view=sql-server-ver16)
- [TRUNCATE TABLE](https://learn.microsoft.com/sql/t-sql/statements/truncate-table-transact-sql?view=sql-server-ver16)

## Связанные материалы

- [Эксплуатация](../14-operations/overview.ru.md)
