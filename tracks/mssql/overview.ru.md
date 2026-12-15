---
title: "Microsoft SQL Server"
lang: ru
track: mssql
kind: track
doc: overview
slug: mssql
tags: [mssql, sql-server, t-sql, relational-database, transactions, indexes]
versions: "SQL Server 2022 (16.x)"
default_level: 4
status: draft
updated: 2026-12-01
---

# Microsoft SQL Server

🌐 **Русский** · [English](overview.en.md)

## Коротко

Microsoft SQL Server — реляционная СУБД с языком T-SQL, транзакциями ACID, оптимизатором запросов и развитыми средствами администрирования. Работает на Windows и Linux, в облаке есть Azure SQL. Это частый выбор для backend на .NET. Трек идёт от первого запроса к планам, блокировкам и эксплуатации.

**Пререквизиты:** знание SQL не обязательно; нужны Docker и командная строка. Если вы знаете [PostgreSQL](../postgresql/overview.ru.md), обращайте внимание на отличия.

Незнакомые понятия объяснены в [словаре терминов](glossary.ru.md): на сайте они подсвечены в тексте, по клику открывается подсказка.

## Окружение

| Что | Инструмент |
|---|---|
| Сервер | SQL Server 2022 в Docker: `mcr.microsoft.com/mssql/server:2022-latest` |
| Клиент | `sqlcmd` внутри контейнера, SSMS или VS Code |
| Код модуля | на уровнях 5–6: `code/` с решением .NET, `Microsoft.Data.SqlClient` и xUnit v3 |
| Запустить тесты модуля | `dotnet test` в `code/`; тесты с живым сервером пропускаются без `localhost:1433` |

```bash
docker run -d --name learn-mssql -e ACCEPT_EULA=Y -e MSSQL_PID=Developer \
  -e 'MSSQL_SA_PASSWORD=Learn_Passw0rd!' -p 1433:1433 mcr.microsoft.com/mssql/server:2022-latest
docker exec -it learn-mssql /opt/mssql-tools18/bin/sqlcmd -C -I -S localhost -U sa -P 'Learn_Passw0rd!'
```

> `ACCEPT_EULA=Y` означает, что вы принимаете лицензионное соглашение Microsoft; редакция Developer предназначена не для production. Пароль и порт — только для локального одноразового стенда. `-C` доверяет самоподписанному сертификату, `-I` включает `QUOTED_IDENTIFIER`.

## Дорожная карта

Прогресс изучения — в [PROGRESS.md](../../PROGRESS.md). Уровень детализации по умолчанию — **4** (теория и самопроверка).

### Часть 1. Основы

- [01 · Основы SQL Server](modules/01-mssql-basics/overview.ru.md) — экземпляр, базы, схемы, `sqlcmd`, пакеты и `GO`
- [02 · Запросы T-SQL](modules/02-tsql-queries/overview.ru.md) — `SELECT`, `TOP`, пагинация, `NULL`, агрегаты, окна
- [03 · Моделирование данных и DDL](modules/03-data-modeling-ddl/overview.ru.md) — типы, ключи, ограничения, изменение схемы
- [04 · Соединения и подзапросы](modules/04-joins-and-subqueries/overview.ru.md) — JOIN, APPLY, CTE, EXISTS

### Часть 2. Продвинутые темы

- [05 · Индексы](modules/05-indexes/overview.ru.md) — кластерный и некластерные, covering, filtered, columnstore
- [06 · Транзакции и блокировки](modules/06-transactions/overview.ru.md) — уровни изоляции, RCSI, блокировки, взаимные блокировки
- [07 · Процедуры, функции и триггеры](modules/07-programmability/overview.ru.md) — T-SQL-программирование, обработка ошибок
- [08 · JSON и XML](modules/08-json-xml/overview.ru.md) — `OPENJSON`, `FOR JSON`, индексы по JSON
- [09 · Производительность и планы запросов](modules/09-performance-plans/overview.ru.md) — планы, статистика, parameter sniffing, Query Store

### Часть 3. Темы для опытных

- [10 · Секционирование](modules/10-partitioning/overview.ru.md) — функции и схемы секционирования, switch
- [11 · Высокая доступность](modules/11-high-availability/overview.ru.md) — Always On, репликация, log shipping
- [12 · Резервные копии и восстановление](modules/12-backups-and-recovery/overview.ru.md) — модели восстановления, PITR
- [13 · Безопасность](modules/13-security/overview.ru.md) — логины, пользователи, роли, RLS, шифрование
- [14 · Эксплуатация](modules/14-operations/overview.ru.md) — конфигурация, DMV, tempdb, обслуживание

## Библиотеки и инструменты

- [Microsoft.Data.SqlClient](libraries/sqlclient/overview.ru.md) — драйвер .NET
- [Dapper](libraries/dapper/overview.ru.md) — микро-ORM
- [sqlcmd](tools/sqlcmd/overview.ru.md) — консольный клиент
- [SSMS](tools/ssms/overview.ru.md) — графическое администрирование

## Рецепты

- [Пагинация](recipes/pagination/overview.ru.md)
- [Upsert без гонок](recipes/upsert/overview.ru.md)
- [Миграции схемы](recipes/schema-migrations/overview.ru.md)
- [Очередь заданий в таблице](recipes/job-queue/overview.ru.md)

## Проекты

- [Сервис заказов](projects/order-service/overview.ru.md) — схема, транзакции, планы запросов

## Связанные треки

- [PostgreSQL](../postgresql/overview.ru.md) — другая реляционная СУБД
- [C# / .NET](../csharp/overview.ru.md) — EF Core и доступ к данным
- [Устройство баз данных](../databases-internals/overview.ru.md) — страницы, WAL, MVCC, репликация, шардирование изнутри

## Источники

- [SQL Server documentation](https://learn.microsoft.com/sql/sql-server/?view=sql-server-ver16)
- [Run SQL Server Linux containers](https://learn.microsoft.com/sql/linux/quickstart-install-connect-docker?view=sql-server-ver16)
- [Transact-SQL reference](https://learn.microsoft.com/sql/t-sql/language-reference?view=sql-server-ver16)
