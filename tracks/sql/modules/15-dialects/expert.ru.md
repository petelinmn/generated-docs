---
title: "Диалекты SQL: экспертная теория"
lang: ru
track: sql
kind: module
doc: expert
slug: 15-dialects
part: 3
tags: [sql-dialects, portability, postgresql, sql-server, sqlite, mysql, t-sql, standard-sql, null-ordering, upsert]
versions: "PostgreSQL 17.5, SQL Server 2025 (17.0), SQLite 3.50.4, SQL:2023"
status: draft
updated: 2026-12-15
---

# Диалекты SQL: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

**Стандарт и соответствие.** ISO/IEC 9075 состоит из частей (ядро SQL/Foundation, SQL/JSON, SQL/PGQ и др.) и «функций» с идентификаторами (например, T611 — оконные функции). СУБД заявляют соответствие подмножеству; документация PostgreSQL перечисляет поддерживаемые и неподдерживаемые функции в приложении D. Полного соответствия нет ни у кого.

**Почему диалекты расходятся.** Исторически: SQL Server и Sybase (T-SQL) развивали процедурный язык и `TOP`; Oracle — `ROWNUM`, `DUAL`, пустые строки как `NULL`; MySQL — мягкие режимы и неявные приведения; SQLite — встроенная библиотека с динамическими типами. Стандартные формы (`FETCH FIRST`, `COALESCE`, `MERGE`, окна, CTE) позже добавили почти все.

**Collation.** Правила сортировки задают регистр, диакритику и порядок символов; они определяют результат `=`, `ORDER BY`, `UNIQUE`. Различия collation между СУБД и версиями библиотек (glibc/ICU) — частая причина «сломанных» индексов после переноса.

**Режимы строгости.** MySQL управляется `sql_mode` (например, `ONLY_FULL_GROUP_BY`, `STRICT_TRANS_TABLES`, `PIPES_AS_CONCAT`) — один и тот же запрос ведёт себя по-разному в разных конфигурациях. PostgreSQL и SQL Server строги по умолчанию; SQLite — нет, пока не включён `STRICT`.

**Миграция.** Практический подход: изолировать диалектные части, покрыть критичные запросы тестами на целевой СУБД, сравнить планы и производительность, проверить collation и сортировку, а также обработку `NULL` и дат (часовые пояса!).

## Справочник

| Возможность | PostgreSQL 17 | SQL Server 2025 | SQLite 3.50 |
|---|---|---|---|
| Постраничный вывод | `LIMIT/OFFSET`, `FETCH FIRST` | `TOP`, `OFFSET…FETCH` | `LIMIT/OFFSET` |
| Конкатенация | `\|\|`, `concat` | `+`, `CONCAT` | `\|\|` |
| Порядок `NULL` (ASC) | последний | первый | первый |
| `NULLS FIRST/LAST` | да | нет | да |
| Деление на 0 | ошибка | ошибка | `NULL` |
| Регистр в `=` | различает | не различает (по умолч.) | различает |
| Булев тип | `boolean` | нет (`bit`) | 0/1 |
| Алиас в `GROUP BY` | да | нет | да |
| `STRING_AGG` | `string_agg` | `STRING_AGG … WITHIN GROUP` | `group_concat` |
| Типизация | строгая | строгая | динамическая |
| `IS DISTINCT FROM` | да | да (2022+) | `IS` / `IS NOT` |
| Автонумерация | `IDENTITY` | `IDENTITY(1,1)` | `AUTOINCREMENT` |
| `RETURNING` | да | `OUTPUT` | да (3.35+) |
| Upsert | `ON CONFLICT`, `MERGE` | `MERGE` | `ON CONFLICT` |
| `FULL JOIN` | да | да | да (3.39+) |
| `generate_series` | да | да (2022+) | нет (CTE) |
| Транзакционный DDL | да | да | да |

## Подвохи

### Подвох 1. `NULL` и сортировка

`ORDER BY v` поставил `NULL` последним в PostgreSQL и первым в SQL Server (проверено); постраничный вывод по такому столбцу даёт разные страницы.

### Подвох 2. SQLite и `1/0`

SQLite вернул `NULL` вместо ошибки (проверено): скрытая ошибка в данных.

### Подвох 3. `'a' = 'A'` в SQL Server

Истина при collation по умолчанию (проверено); `UNIQUE` тоже не различит `a` и `A`.

### Подвох 4. Хвостовые пробелы

В SQL Server `'a ' = 'a'` истинно (проверено), в PostgreSQL для `text` — ложно.

### Подвох 5. SQLite принимает любое значение

`'abc'` в столбце `INTEGER` сохранилось как `text` (проверено).

### Подвох 6. `+` для строк с `NULL`

В SQL Server `'a' + NULL` — `NULL`, а `CONCAT` пропускает (проверено).

### Подвох 7. Алиас в `GROUP BY` в SQL Server

Ошибка «Invalid column name» (проверено): повторите выражение.

## Чек-лист code review

- [ ] Диалектные конструкции (даты, конкатенация, upsert) собраны в одном слое.
- [ ] Порядок `NULL` и collation заданы явно там, где от них зависит результат.
- [ ] Тесты выполняются на той же СУБД, что и production (или в контейнере с ней).
- [ ] Нет «универсальных» обёрток, которые прячут возможности СУБД без нужды.
- [ ] Нестандартные конструкции задокументированы (комментарием или в руководстве по миграции).
- [ ] Для SQLite в тестах включён `STRICT`/проверка типов либо SQLite не подменяет целевую СУБД.

## Вопросы с собеседований

**1. Как сделать постраничный вывод в SQL Server?**

<details><summary>Ответ</summary>

`TOP n` или `ORDER BY ... OFFSET m ROWS FETCH NEXT n ROWS ONLY`; `LIMIT` не поддерживается (проверено).

</details>

**2. (Подвох) (Подвох) Где `NULL` окажется при `ORDER BY v ASC`?**

<details><summary>Ответ</summary>

PostgreSQL — последним; SQL Server и SQLite — первым (проверено).

</details>

**3. Чем отличается `'a' || NULL` от `concat('a', NULL)`?**

<details><summary>Ответ</summary>

Оператор даёт `NULL`, функция пропускает `NULL` и возвращает `'a'`.

</details>

**4. (Подвох) (Подвох) Что вернёт `SELECT 1/0` в SQLite?**

<details><summary>Ответ</summary>

`NULL`: ошибки нет (проверено); в PostgreSQL и SQL Server — ошибка деления на ноль.

</details>

**5. Как реализован upsert в трёх СУБД?**

<details><summary>Ответ</summary>

PostgreSQL/SQLite — `INSERT ... ON CONFLICT`; SQL Server — `MERGE`; MySQL — `ON DUPLICATE KEY UPDATE`.

</details>

**6. (Подвох) (Подвох) Почему `WHERE flag = true` не переносится на SQL Server?**

<details><summary>Ответ</summary>

В T-SQL нет булева типа: используется `bit` и `flag = 1`; `true` — не ключевое слово в выражении.

</details>

**7. Что такое динамическая типизация SQLite?**

<details><summary>Ответ</summary>

Тип столбца — лишь аффинность; значение любого типа сохраняется как есть (проверено на `'abc'` в `INTEGER`).

</details>

**8. Что такое collation и почему он важен?**

<details><summary>Ответ</summary>

Правила сравнения и сортировки строк; определяют `=`, `ORDER BY`, `UNIQUE` и индексы.

</details>

**9. (Подвох) (Подвох) Откатывается ли DDL в SQL Server и MySQL?**

<details><summary>Ответ</summary>

В SQL Server — да (проверено); в MySQL DDL неявно фиксирует транзакцию (по документации, не проверено запуском).

</details>

**10. Как писать переносимый SQL?**

<details><summary>Ответ</summary>

Стандартные конструкции, явные правила `NULL`/collation, изоляция диалекта, тесты на целевой СУБД.

</details>

## Шпаргалка

```text
LIMIT | TOP / OFFSET…FETCH | FETCH FIRST   || против +
NULL при ASC: PG последний, MSSQL/SQLite первый
1/0: PG,MSSQL ошибка; SQLite NULL   MSSQL = без регистра
ON CONFLICT | MERGE   SQLite динамические типы
```

## Связанные материалы

- [Базовая теория](basics.ru.md), [продвинутая](advanced.ru.md)

## Источники

- [PostgreSQL 17: SQL Syntax and Functions](https://www.postgresql.org/docs/17/sql.html)
- [SQL Server (T-SQL) reference](https://learn.microsoft.com/en-us/sql/t-sql/language-reference)
- [SQLite: SQL as understood by SQLite](https://www.sqlite.org/lang.html)
- [SQLite: Datatypes in SQLite](https://www.sqlite.org/datatype3.html)
- [MySQL 8.4 Reference Manual: SQL Statements](https://dev.mysql.com/doc/refman/8.4/en/sql-statements.html)
- [ISO/IEC 9075 (SQL standard) — overview](https://www.iso.org/standard/76583.html)
