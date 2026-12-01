---
title: "Процедуры, функции и триггеры: экспертная теория"
lang: ru
track: mssql
kind: module
doc: expert
slug: 07-programmability
part: 2
tags: [mssql,stored-procedure,function,trigger,error-handling,sql-injection]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Процедуры, функции и триггеры: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

При первом выполнении процедура компилируется, и план кэшируется — с учётом значений параметров этого вызова (parameter sniffing, см. [модуль 09](../09-performance-plans/overview.ru.md)).

Скалярные функции долго выполнялись построчно. С уровня совместимости 150 многие из них встраиваются в запрос (inlining). Признак: `sys.sql_modules.is_inlineable`.

## Временные таблицы и табличные переменные

| | `#temp` | `@table` |
|---|---|---|
| где живёт | `tempdb` | `tempdb` |
| статистика по столбцам | есть | нет |
| реагирует на `ROLLBACK` | да | **нет** |
| видимость | сессия и вложенные вызовы | пакет, процедура |

```sql
DECLARE @t TABLE (x int);
BEGIN TRAN;
INSERT @t VALUES (1);
CREATE TABLE #t (x int); INSERT #t VALUES (1);
SAVE TRAN s;
INSERT @t VALUES (2); INSERT #t VALUES (2);
ROLLBACK TRAN s;
COMMIT;
SELECT COUNT(*) FROM @t;   -- 2
SELECT COUNT(*) FROM #t;   -- 1
```

## Подвохи

### OUTPUT без INTO и триггеры

Если на таблице есть включённый триггер, `UPDATE ... OUTPUT` без `INTO` даёт ошибку **334**. Это ломает, в частности, некоторые приложения после добавления триггера.

### Отложенное разрешение имён

Процедура, читающая несуществующую таблицу, создаётся без ошибки; ошибка появится при выполнении.

### Триггер на несколько строк

`DECLARE @id int = (SELECT id FROM inserted)` ломается при массовом изменении.

## Виды триггеров

| Тип | Когда |
|---|---|
| `AFTER` | после изменения таблицы |
| `INSTEAD OF` | вместо операции, в том числе над представлением |
| DDL | на `CREATE`, `ALTER`, `DROP` |
| logon | при входе |

## Компромиссы

| Логика в базе | Логика в приложении |
|---|---|
| меньше обращений по сети, права на процедуры | проще версионировать и тестировать |
| единые правила для всех клиентов | масштабируется вместе с приложением |

Триггеры скрывают поведение; сначала рассмотрите ограничения и явный код.

## Вопросы с собеседований

**1. Чем процедура отличается от функции?**

<details><summary>Ответ</summary>

Функция используется в запросе и ограничена в побочных эффектах; процедура вызывается `EXEC` и может менять данные.

</details>

**2. Сколько раз сработает триггер при обновлении 100 строк?**

<details><summary>Ответ</summary>

Один.

</details>

**3. Что в `inserted` и `deleted`?**

<details><summary>Ответ</summary>

Новые и старые версии строк.

</details>

**4. `#temp` или `@table`?**

<details><summary>Ответ</summary>

Для больших наборов обычно `#temp`: есть статистика.

</details>

**5. Подвох: откатывается ли табличная переменная?**

<details><summary>Ответ</summary>

Нет.

</details>

**6. Как защититься от инъекции в динамическом SQL?**

<details><summary>Ответ</summary>

Параметры `sp_executesql` и `QUOTENAME` для имён.

</details>

**7. Чем `SCOPE_IDENTITY` лучше `@@IDENTITY`?**

<details><summary>Ответ</summary>

`@@IDENTITY` может вернуть значение, созданное триггером.

</details>

**8. Что такое inline TVF и чем хороша?**

<details><summary>Ответ</summary>

Один `SELECT`, который оптимизатор разворачивает в запрос.

</details>

**9. Зачем `SET NOCOUNT ON`?**

<details><summary>Ответ</summary>

Убирает сообщения о числе строк.

</details>

**10. Как передать список идентификаторов?**

<details><summary>Ответ</summary>

Табличным параметром.

</details>

## Шпаргалка

- Inline TVF вместо многоинструкционной.
- Триггеры — на множествах.
- Динамический SQL — только с параметрами.
- `THROW` в `CATCH` сохраняет исходную ошибку.

## Источники

- [Scalar UDF inlining](https://learn.microsoft.com/sql/relational-databases/user-defined-functions/scalar-udf-inlining?view=sql-server-ver16)
- [table variables](https://learn.microsoft.com/sql/t-sql/data-types/table-transact-sql?view=sql-server-ver16)
- [OUTPUT clause](https://learn.microsoft.com/sql/t-sql/queries/output-clause-transact-sql?view=sql-server-ver16)

## Связанные материалы

- [Производительность](../09-performance-plans/overview.ru.md)
