---
title: "Основы PostgreSQL: базовая теория"
lang: ru
track: postgresql
kind: module
doc: basics
slug: 01-postgresql-basics
part: 1
tags: [postgresql, architecture, client-server, database, schema, table, psql]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Основы PostgreSQL: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** командная строка и Docker · **Время:** ~2 ч

## Зачем это нужно

PostgreSQL — реляционная СУБД: она хранит данные в таблицах, проверяет их по объявленным правилам и позволяет многим программам работать с ними одновременно. Приложение не открывает файлы базы само — оно подключается к серверу и отправляет SQL.

## Клиент и сервер

Сервер владеет файлами данных, проверяет права, планирует и выполняет запросы. Клиент (`psql`, драйвер приложения, графическая утилита) устанавливает соединение, отправляет SQL и получает результат. По умолчанию сервер слушает порт 5432.

```mermaid
flowchart LR
    A[psql] -->|SQL| S[PostgreSQL server]
    B[application] -->|SQL| S
    S --> D[(data directory)]
```

## Запуск локального сервера

```bash
docker run -d --name learn-postgres \
  -e POSTGRES_PASSWORD=learn -e POSTGRES_DB=learn \
  -p 127.0.0.1:5432:5432 postgres:17-alpine
docker exec -it learn-postgres psql -U postgres -d learn
```

Не открывайте сервер наружу без паролей, TLS и сетевых ограничений. Порт опубликован только на `127.0.0.1`, поэтому из локальной сети контейнер не виден. Пароль `learn` годится лишь для одноразового стенда. Остановить и удалить его: `docker rm -f learn-postgres` (данные пропадут вместе с контейнером).

Результаты в модуле получены на PostgreSQL 17.11.

## Кластер, база, схема, таблица

| Уровень | Что это |
|---|---|
| Кластер (database cluster) | всё, чем управляет один экземпляр сервера: несколько баз, общие роли, один каталог данных и один порт |
| База данных | изолированный набор объектов; соединение открывается ровно с одной базой |
| Схема (schema) | пространство имён внутри базы |
| Таблица | строки с именованными типизированными столбцами |

Слово «кластер» здесь не означает группу серверов.

Свежий кластер уже содержит базы `postgres` (для подключения по умолчанию), `template1` (из неё копируются новые базы) и `template0` (чистый эталон). Образ Docker дополнительно создал `learn` по переменной `POSTGRES_DB`.

## Первая таблица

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

- `GENERATED ALWAYS AS IDENTITY` — номера выдаёт сервер.
- `PRIMARY KEY` — значение уникально и не `NULL`.
- `RETURNING` — вернуть вставленные строки без отдельного `SELECT`.

По умолчанию неуточнённое имя ищется по `search_path`, равному `"$user", public`. Схема `app` туда не входит:

```sql
SELECT * FROM users;
-- ERROR:  relation "users" does not exist
SELECT * FROM app.users;   -- работает
```

## Работа в psql

| Команда | Действие |
|---|---|
| `\l` | список баз |
| `\c name` | подключиться к другой базе |
| `\dn` | список схем |
| `\dt app.*` | таблицы схемы |
| `\d app.users` | структура объекта |
| `\conninfo` | куда и кем подключены |
| `\i file.sql` | выполнить файл |
| `\x` | развёрнутый вывод |
| `\?`, `\h SELECT` | справка по psql и по SQL |
| `\q` | выход |

SQL-команда отправляется, когда встречена `;`. Если приглашение сменилось с `learn=#` на `learn-#`, `psql` ждёт продолжения. Метакоманды с `\` обрабатывает сам `psql`, точка с запятой им не нужна, и в коде приложения они не работают.

## Группы команд SQL

| Группа | Команды |
|---|---|
| Определение структуры (DDL) | `CREATE`, `ALTER`, `DROP`, `TRUNCATE` |
| Изменение данных (DML) | `INSERT`, `UPDATE`, `DELETE`, `MERGE` |
| Запросы | `SELECT`, `TABLE`, `VALUES` |
| Транзакции | `BEGIN`, `COMMIT`, `ROLLBACK`, `SAVEPOINT` |
| Права | `GRANT`, `REVOKE` |

## Ошибки новичка

- ❌ Считать базу и схему одним и тем же → ✅ база содержит схемы.
- ❌ Забыть `;` и ждать результата → ✅ завершить команду.
- ❌ Ожидать, что запрос из одной базы увидит таблицу другой → ✅ подключаться к нужной базе или держать данные в разных схемах одной базы.
- ❌ Хранить нужные данные в контейнере без тома → ✅ подключать volume.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- Следующий модуль: [02 · SQL-запросы](../02-sql-queries/overview.ru.md)

## Источники

- [PostgreSQL 17: architectural fundamentals](https://www.postgresql.org/docs/17/tutorial-arch.html)
- [PostgreSQL 17: managing databases](https://www.postgresql.org/docs/17/managing-databases.html)
- [PostgreSQL 17: psql](https://www.postgresql.org/docs/17/app-psql.html)
