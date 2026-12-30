---
title: "Основы PostgreSQL"
lang: ru
track: postgresql
kind: module
doc: overview
slug: 01-postgresql-basics
part: 1
levels: [1, 2, 3, 4]
tags: [postgresql, architecture, client-server, database, schema, table, psql]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-12-30
---

# Основы PostgreSQL

🌐 **Русский** · [English](overview.en.md)

## Коротко

PostgreSQL — реляционная СУБД с моделью клиент/сервер. Программы подключаются к серверу и отправляют SQL, а сервер проверяет права, планирует запросы, читает и изменяет данные. Один экземпляр сервера управляет кластером из нескольких баз; внутри базы объекты разложены по схемам. Этот модуль про устройство стенда и первые действия: запустить сервер, подключиться, создать таблицу и понять, где она оказалась.

## Ключевые идеи

- **Клиент и сервер разделены.** `psql` и драйверы только отправляют SQL и получают результат.
- **Кластер, база, схема, таблица** — четыре уровня. Соединение открывается ровно с одной базой.
- **Неуточнённые имена ищутся по `search_path`**, по умолчанию `"$user", public`.
- **Имена без кавычек приводятся к нижнему регистру**, поэтому удобен `snake_case`.
- **Большая часть DDL транзакционна**: создание таблицы можно откатить.
- **Ошибка прерывает транзакцию** целиком, если не поставлена точка сохранения.
- **Каждое соединение — отдельный процесс**, поэтому приложения используют пул.

## Минимальный пример

```sql
CREATE SCHEMA app;
CREATE TABLE app.users (
    id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    name text NOT NULL
);
INSERT INTO app.users (name) VALUES ('Ada'), ('Linus') RETURNING *;
```

```text
 id | name
----+-------
  1 | Ada
  2 | Linus
(2 rows)
```

## Когда применять

- ✅ Нескольким клиентам нужен общий доступ к данным с транзакциями и ограничениями.
- ✅ Нужны SQL-запросы по связанным таблицам.
- ❌ Встроенному однопользовательскому приложению без сервера проще SQLite.
- ❌ Не открывайте порт сервера наружу без настроенных паролей, TLS и сетевых ограничений.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | запуск стенда, кластер/база/схема, первая таблица, psql |
| [2. Продвинутая теория](advanced.ru.md) | идентификаторы, search_path, identity, транзакционный DDL, метаданные |
| [3. Экспертная теория](expert.ru.md) | процессы и WAL, параметры, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn postgresql 01-postgresql-basics level 5` |
| 6. Тесты | ещё не создан — `/learn postgresql 01-postgresql-basics level 6` |
| [Практикум](practice.ru.md) | все команды модуля подряд: от пустого терминала до очистки |

## Связанные материалы

- Пререквизиты: нет.
- Дальше: [02 · SQL-запросы](../02-sql-queries/overview.ru.md).
- Связанный трек: [Python](../../../python/overview.ru.md).
- [Репликация PostgreSQL](../11-replication/overview.ru.md)
- [Резервные копии PostgreSQL](../12-backups-and-recovery/overview.ru.md)
- [Безопасность PostgreSQL](../13-security/overview.ru.md)
- [psql](../../tools/psql/overview.ru.md)
- [pgAdmin](../../tools/pgadmin/overview.ru.md)
- [SQL Server: основы](../../../mssql/modules/01-mssql-basics/overview.ru.md)
- Колоночная альтернатива для аналитики: [Основы ClickHouse](../../../clickhouse/modules/01-clickhouse-basics/overview.ru.md)
- [Oracle: архитектура](../../../oracle/modules/01-architecture/overview.ru.md)

## Источники

- [PostgreSQL 17: what is PostgreSQL](https://www.postgresql.org/docs/17/intro-whatis.html)
- [PostgreSQL 17: architectural fundamentals](https://www.postgresql.org/docs/17/tutorial-arch.html)
- [PostgreSQL 17: schemas](https://www.postgresql.org/docs/17/ddl-schemas.html)
