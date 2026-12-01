---
title: "Моделирование и DDL: экспертная теория"
lang: ru
track: mssql
kind: module
doc: expert
slug: 03-data-modeling-ddl
part: 1
tags: [mssql,ddl,data-types,constraints,clustered-index,identity]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-11-30
---

# Моделирование и DDL: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Таблица без кластерного индекса — **куча** (heap); некластерный индекс ссылается на строку кучи по её адресу, а у кластеризованной таблицы — по значению кластерного ключа.

## Справочник

| Элемент | Варианты |
|---|---|
| ограничения | `PRIMARY KEY`, `FOREIGN KEY`, `UNIQUE`, `CHECK`, `DEFAULT`, `NOT NULL` |
| действия внешнего ключа | `NO ACTION` (по умолчанию), `CASCADE`, `SET NULL`, `SET DEFAULT` |
| автономера | `IDENTITY(seed, step)`, `SEQUENCE` |
| временные объекты | `#temp`, `@table` |
| вычисляемые | `AS (expr) [PERSISTED]` |
| прочее | temporal-таблицы (`SYSTEM_VERSIONING`), `rowversion`, схемы |

`NULL` проходит `CHECK`: условие отклоняет только ложь.

```sql
CREATE TABLE chk (x int CHECK (x > 0));
INSERT INTO chk VALUES (NULL);
SELECT COUNT(*) AS null_passes_check FROM chk;
CREATE SEQUENCE seq START WITH 100 INCREMENT BY 10;
SELECT NEXT VALUE FOR seq AS first_value;
SELECT NEXT VALUE FOR seq AS second_value;
```

```text
null_passes_check
1

first_value
100

second_value
110
```

## Подвохи

### ALTER COLUMN без NOT NULL

```sql
CREATE TABLE a (price decimal(12,2) NOT NULL);
ALTER TABLE a ALTER COLUMN price decimal(14,2);
SELECT COLUMNPROPERTY(OBJECT_ID('a'), 'price', 'AllowsNull') AS allows_null;
```

```text
allows_null
1
```

Столбец молча стал допускать `NULL`. Всегда повторяйте `NOT NULL`.

### Табличная переменная не откатывается

```sql
CREATE TABLE #tmp (x int);
INSERT INTO #tmp VALUES (1);
DECLARE @t TABLE (x int);
BEGIN TRAN;
INSERT INTO @t VALUES (1);
INSERT INTO #tmp VALUES (2);
ROLLBACK;
SELECT (SELECT COUNT(*) FROM @t) AS table_variable, (SELECT COUNT(*) FROM #tmp) AS temp_table;
```

```text
table_variable  temp_table
1               1
```

Вставка в `@t` пережила откат, в `#tmp` — нет.

### Несколько путей каскада

```sql
CREATE TABLE m1 (id int PRIMARY KEY);
CREATE TABLE m2 (id int PRIMARY KEY, a int REFERENCES m1 ON DELETE CASCADE, b int REFERENCES m1 ON DELETE CASCADE);
```

```text
Msg 1785 ... Introducing FOREIGN KEY constraint ... may cause cycles or multiple cascade paths. ...
```

SQL Server запрещает такие схемы; действие делают `NO ACTION` и обрабатывают в коде или триггере.

### DEFAULT мешает удалить столбец

`DROP COLUMN` падает с сообщением `The object 'df_active' is dependent on column 'active'`: сначала удалите ограничение.

## Компромиссы и альтернативы

| Выбор | Плюс | Минус |
|---|---|---|
| `IDENTITY int` | узкий, растущий | раскрывает порядок, привязан к базе |
| `uniqueidentifier` случайный | генерируется где угодно | шире, фрагментирует кластерный индекс |
| `NEWSEQUENTIALID()` | меньше фрагментации | только как значение по умолчанию, предсказуем |
| `SEQUENCE` | общий для таблиц | отдельный объект |

## Вопросы с собеседований

**1. Кластерный против некластерного индекса?**

<details><summary>Ответ</summary>

Кластерный задаёт хранение строк и он один; некластерные — отдельные структуры.

</details>

**2. Создаёт ли внешний ключ индекс?**

<details><summary>Ответ</summary>

Нет.

</details>

**3. Сколько `NULL` пропустит `UNIQUE`?**

<details><summary>Ответ</summary>

Один.

</details>

**4. Что такое недоверенное ограничение?**

<details><summary>Ответ</summary>

Не проверенное для всех строк; оптимизатор на него не опирается.

</details>

**5. `#temp` против `@table`?**

<details><summary>Ответ</summary>

Разная статистика, область и поведение при откате.

</details>

**6. Подвох: `ALTER COLUMN` меняет только тип?**

<details><summary>Ответ</summary>

Нет: без `NOT NULL` столбец станет допускать `NULL`.

</details>

**7. Можно ли откатить `CREATE TABLE`?**

<details><summary>Ответ</summary>

Да, DDL транзакционен.

</details>

## Шпаргалка

- Именованные ограничения.
- `decimal` для денег, `datetime2`/`datetimeoffset` для времени.
- Индекс на внешний ключ — вручную.
- `ALTER COLUMN ... NOT NULL`.

## Связанные материалы

- [Запросы T-SQL](../02-tsql-queries/overview.ru.md)

## Источники

- [ALTER TABLE](https://learn.microsoft.com/sql/t-sql/statements/alter-table-transact-sql?view=sql-server-ver16)
- [Clustered and nonclustered indexes](https://learn.microsoft.com/sql/relational-databases/indexes/clustered-and-nonclustered-indexes-described?view=sql-server-ver16)
- [table (variable)](https://learn.microsoft.com/sql/t-sql/data-types/table-transact-sql?view=sql-server-ver16)
- [CREATE SEQUENCE](https://learn.microsoft.com/sql/t-sql/statements/create-sequence-transact-sql?view=sql-server-ver16)
