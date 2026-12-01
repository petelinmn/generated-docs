---
title: "Основы SQL Server: экспертная теория"
lang: ru
track: mssql
kind: module
doc: expert
slug: 01-mssql-basics
part: 1
tags: [mssql,sql-server,sqlcmd,schema,batch]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-11-30
---

# Основы SQL Server: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Клиент отправляет пакет по протоколу TDS. Сервер разбирает его, строит или берёт из кэша план и выполняет. Данные лежат страницами по 8 КБ в файлах `.mdf`/`.ndf`, а изменения сначала пишутся в журнал транзакций (`.ldf`).

```mermaid
flowchart LR
  C["client"] -- TDS --> P["parser"]
  P --> O["optimizer / plan cache"]
  O --> E["execution engine"]
  E --> B["buffer pool"]
  B --> D[("data files")]
  E --> L[("transaction log")]
```

## Справочник

| Что | Значение |
|---|---|
| порт по умолчанию | 1433 |
| схема по умолчанию | `dbo` |
| имя объекта | `server.database.schema.object` |
| кавычки идентификаторов | `[имя]`; `"имя"` при `QUOTED_IDENTIFIER ON` |
| переменные | `@name`, действуют в пакете |
| временные таблицы | `#local`, `##global` в `tempdb` |
| сведения о сеансе | `@@SPID`, `@@TRANCOUNT`, `@@VERSION`, `SERVERPROPERTY` |
| редакции | Express, Standard, Enterprise, Developer (не для production) |

| Каталог | Показывает |
|---|---|
| `sys.databases`, `sys.schemas`, `sys.tables`, `sys.columns` | объекты |
| `sys.indexes`, `sys.check_constraints`, `sys.foreign_keys` | индексы и ограничения |
| `sys.dm_*` | динамические представления о состоянии сервера |

## Подвохи

### QUOTED_IDENTIFIER в sqlcmd

Без ключа `-I` создание фильтрованного индекса или сохраняемого вычисляемого столбца падает:

```text
Msg 1934, Level 16, State 1
CREATE INDEX failed because the following SET options have incorrect settings: 'QUOTED_IDENTIFIER'. ...
```

### Литерал без N

```sql
CREATE TABLE lit (v varchar(10), n nvarchar(10));
INSERT INTO lit VALUES ('Ж', 'Ж');
INSERT INTO lit VALUES (N'Ж', N'Ж');
SELECT * FROM lit;
```

```text
v  n
?  ?
?  Ж
```

Литерал без `N` преобразуется через кодовую страницу и теряет букву даже в `nvarchar`.

### SCOPE_IDENTITY в новом пакете

`SCOPE_IDENTITY()` относится к текущей области: в другом пакете после вставки она вернёт `NULL`. Для получения вставленных значений используйте `OUTPUT`:

```sql
INSERT INTO app.users (name) OUTPUT inserted.id, inserted.name VALUES (N'Barbara');
```

## Компромиссы и альтернативы

| | SQL Server | PostgreSQL |
|---|---|---|
| диалект | T-SQL | SQL + PL/pgSQL |
| лицензия | коммерческая, есть бесплатные редакции | свободная |
| регистр строк по умолчанию | зависит от collation, часто без учёта | с учётом регистра |
| экосистема | .NET, SSMS, Azure SQL | расширения, много платформ |

## Вопросы с собеседований

**1. Что такое `GO`?**

<details><summary>Ответ</summary>

Разделитель пакетов клиента, не оператор T-SQL.

</details>

**2. Чем база отличается от схемы?**

<details><summary>Ответ</summary>

База — изолированное хранилище со своим журналом; схема — пространство имён внутри неё.

</details>

**3. Что такое `tempdb`?**

<details><summary>Ответ</summary>

Общая системная база для временных объектов и промежуточных результатов; пересоздаётся при запуске.

</details>

**4. Подвох: будут ли номера `IDENTITY` без пропусков?**

<details><summary>Ответ</summary>

Нет.

</details>

**5. Зачем `N` перед строкой?**

<details><summary>Ответ</summary>

Чтобы литерал был Unicode.

</details>

**6. Что делает `-b` у `sqlcmd`?**

<details><summary>Ответ</summary>

Прерывает и возвращает ненулевой код при ошибке.

</details>

**7. Что такое collation?**

<details><summary>Ответ</summary>

Правила сравнения и сортировки строк.

</details>

## Шпаргалка

- `USE db; GO`, `schema.object`, `N'...'`.
- `sqlcmd -C -I -b`.
- `sys.*` для метаданных.

## Связанные материалы

- [Запросы T-SQL](../02-tsql-queries/overview.ru.md)

## Источники

- [Database identifiers](https://learn.microsoft.com/sql/relational-databases/databases/database-identifiers?view=sql-server-ver16)
- [OUTPUT clause](https://learn.microsoft.com/sql/t-sql/queries/output-clause-transact-sql?view=sql-server-ver16)
- [Pages and extents](https://learn.microsoft.com/sql/relational-databases/pages-and-extents-architecture-guide?view=sql-server-ver16)
