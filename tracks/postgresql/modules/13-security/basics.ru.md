---
title: "Безопасность: базовая теория"
lang: ru
track: postgresql
kind: module
doc: basics
slug: 13-security
part: 3
tags: [security,roles,privileges,row-level-security,tls,sql-injection]
versions: "PostgreSQL 17+"
status: draft
updated: 2026-11-30
---

# Безопасность: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [основы](../01-postgresql-basics/basics.ru.md), [DDL](../03-data-modeling-ddl/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

Копии данных готовы ([модуль 12](../12-backups-and-recovery/basics.ru.md)), но по умолчанию любой, кто подключился суперпользователем, может всё: от чтения чужих заказов до удаления таблиц. В [модуле 03](../03-data-modeling-ddl/basics.ru.md) объекты создавались без учёта того, кто их использует. Теперь у каждого пользователя и приложения появляются границы. К концу модуля читатель умеет:

- создавать роли и группы и выдавать права по уровням (схема, таблица);
- проверять права через `SET ROLE`, не переподключаясь;
- задавать права на будущие таблицы (`ALTER DEFAULT PRIVILEGES`);
- ограничивать строки политикой построчной безопасности (RLS);
- передавать значения параметрами, а не склеивать SQL.

## Модель: здание с пропусками

**Роль (role)** — единая сущность для пользователя и группы. **Привилегия (privilege)** — разрешение на действие над объектом: `USAGE` на схему, `SELECT` на таблицу. Пропуск проверяется на каждой двери: чтобы войти в кабинет, нужно пройти и подъезд (схема), и сам кабинет (таблица). **Построчная безопасность (row-level security, RLS)** добавляет ещё одну проверку: даже имея доступ к таблице, роль видит только строки, разрешённые **политикой (policy)**.

```mermaid
flowchart LR
  U[alice] -->|member of| G[m13_read]
  G -->|USAGE| S[schema m13]
  G -->|SELECT| T[table orders]
  T -->|RLS policy by_tenant| R[only rows of her tenant]
```

## Зачем это нужно

Если приложение подключается суперпользователем, любая ошибка или SQL-инъекция даёт доступ ко всему. Принцип наименьших привилегий: каждая роль получает ровно то, что ей нужно.

Защита состоит из слоёв: кто может подключиться (`pg_hba.conf`), кто он (аутентификация), что ему можно (привилегии), какие строки он видит (RLS), зашифрован ли канал (TLS).

## Роли

В PostgreSQL и пользователи, и группы — роли (role). Роль с `LOGIN` может подключаться; групповая обычно `NOLOGIN`. Пароли в примерах — только для стенда. Выполняйте под суперпользователем.

```sql
CREATE DATABASE app;
\c app
CREATE ROLE app_read NOLOGIN;
CREATE ROLE alice LOGIN PASSWORD 'alice-pass';
GRANT app_read TO alice;

CREATE SCHEMA shop;
CREATE TABLE shop.orders (id int PRIMARY KEY, tenant text NOT NULL, total numeric NOT NULL);
INSERT INTO shop.orders VALUES (1, 'acme', 10), (2, 'globex', 20);
```

## Привилегии по уровням

Чтобы прочитать таблицу, нужны права и на схему, и на таблицу. `SET ROLE` позволяет проверить это, не переподключаясь:

```sql
SET ROLE alice;
SELECT * FROM shop.orders;
RESET ROLE;

GRANT USAGE ON SCHEMA shop TO app_read;
SET ROLE alice;
SELECT * FROM shop.orders;
RESET ROLE;

GRANT SELECT ON ALL TABLES IN SCHEMA shop TO app_read;
SET ROLE alice;
SELECT count(*) FROM shop.orders;
DELETE FROM shop.orders;
RESET ROLE;
```

```text
ERROR:  permission denied for schema shop
ERROR:  permission denied for table orders
 count
-------
     2
ERROR:  permission denied for table orders
```

## Будущие таблицы

`ALL TABLES` действует только на существующие. Для новых задайте привилегии по умолчанию:

```sql
CREATE TABLE shop.later (id int);
SET ROLE alice; SELECT * FROM shop.later; RESET ROLE;

ALTER DEFAULT PRIVILEGES IN SCHEMA shop GRANT SELECT ON TABLES TO app_read;
CREATE TABLE shop.later2 (id int);
SET ROLE alice; SELECT count(*) FROM shop.later2; RESET ROLE;
```

```text
ERROR:  permission denied for table later
 count
-------
     0
```

`ALTER DEFAULT PRIVILEGES` действует на объекты, которые создаст **та роль, что выполнила команду** (или указанная в `FOR ROLE`).

С версии 15 у `PUBLIC` нет права `CREATE` в схеме `public`.

## SQL-инъекции

Никогда не склеивайте SQL из пользовательского ввода: передавайте значения параметрами. Так делают все драйверы, например [psycopg](../../overview.ru.md#библиотеки-и-инструменты).

## Сценарий: заказы двух арендаторов

Скрипт под суперпользователем создаёт схему `m13`, группу `m13_read` и пользователя `m13_alice`, таблицу заказов трёх строк (арендаторы `acme` и `globex`). Он показывает цепочку отказов при отсутствии прав, права на будущие таблицы, политику RLS по значению параметра `app.tenant` и разницу между параметризованным запросом и склеенной строкой. Все объекты получили префикс `m13` и удаляются в конце. Результаты получены на PostgreSQL 17.12:

`sec.sql`:

```sql
SET client_min_messages = warning;
CREATE SCHEMA m13;
CREATE ROLE m13_read NOLOGIN;
CREATE ROLE m13_alice LOGIN PASSWORD 'alice-pass';
GRANT m13_read TO m13_alice;

CREATE TABLE m13.orders (id int PRIMARY KEY, tenant text NOT NULL, total numeric NOT NULL);
INSERT INTO m13.orders VALUES (1, 'acme', 10), (2, 'globex', 20), (3, 'acme', 30);

-- 1. Privileges are checked level by level
SET ROLE m13_alice;
SELECT * FROM m13.orders;
RESET ROLE;

GRANT USAGE ON SCHEMA m13 TO m13_read;
SET ROLE m13_alice;
SELECT * FROM m13.orders;
RESET ROLE;

GRANT SELECT ON ALL TABLES IN SCHEMA m13 TO m13_read;
SET ROLE m13_alice;
SELECT count(*) FROM m13.orders;
DELETE FROM m13.orders;
RESET ROLE;

-- 2. A table created later is not covered
CREATE TABLE m13.later (id int);
SET ROLE m13_alice;
SELECT * FROM m13.later;
RESET ROLE;

ALTER DEFAULT PRIVILEGES IN SCHEMA m13 GRANT SELECT ON TABLES TO m13_read;
CREATE TABLE m13.later2 (id int);
SET ROLE m13_alice;
SELECT count(*) FROM m13.later2;
RESET ROLE;

-- 3. Row-level security: alice sees only her tenant
ALTER TABLE m13.orders ENABLE ROW LEVEL SECURITY;
CREATE POLICY by_tenant ON m13.orders FOR SELECT
    USING (tenant = current_setting('app.tenant', true));

SET ROLE m13_alice;
SELECT count(*) AS no_tenant_set FROM m13.orders;
SET app.tenant = 'acme';
SELECT id, tenant, total FROM m13.orders ORDER BY id;
RESET app.tenant;
RESET ROLE;

-- the owner (here a superuser) is not subject to the policy
SELECT count(*) AS superuser_sees FROM m13.orders;

-- 4. Parameters instead of string concatenation
PREPARE by_tenant_q (text) AS SELECT count(*) FROM m13.orders WHERE tenant = $1;
EXECUTE by_tenant_q('acme'' OR ''1''=''1');
SELECT count(*) AS concatenated FROM m13.orders WHERE tenant = 'acme' OR '1'='1';

DROP OWNED BY m13_read;
DROP SCHEMA m13 CASCADE;
DROP ROLE m13_alice;
DROP ROLE m13_read;
```

```text
SET client_min_messages = warning;
SET
CREATE SCHEMA m13;
CREATE SCHEMA
CREATE ROLE m13_read NOLOGIN;
CREATE ROLE
CREATE ROLE m13_alice LOGIN PASSWORD 'alice-pass';
CREATE ROLE
GRANT m13_read TO m13_alice;
GRANT ROLE
CREATE TABLE m13.orders (id int PRIMARY KEY, tenant text NOT NULL, total numeric NOT NULL);
CREATE TABLE
INSERT INTO m13.orders VALUES (1, 'acme', 10), (2, 'globex', 20), (3, 'acme', 30);
INSERT 0 3
-- 1. Privileges are checked level by level
SET ROLE m13_alice;
SET
SELECT * FROM m13.orders;
ERROR:  permission denied for schema m13
LINE 1: SELECT * FROM m13.orders;
                      ^
RESET ROLE;
RESET
GRANT USAGE ON SCHEMA m13 TO m13_read;
GRANT
SET ROLE m13_alice;
SET
SELECT * FROM m13.orders;
ERROR:  permission denied for table orders
RESET ROLE;
RESET
GRANT SELECT ON ALL TABLES IN SCHEMA m13 TO m13_read;
GRANT
SET ROLE m13_alice;
SET
SELECT count(*) FROM m13.orders;
 count 
-------
     3
(1 row)

DELETE FROM m13.orders;
ERROR:  permission denied for table orders
RESET ROLE;
RESET
-- 2. A table created later is not covered
CREATE TABLE m13.later (id int);
CREATE TABLE
SET ROLE m13_alice;
SET
SELECT * FROM m13.later;
ERROR:  permission denied for table later
RESET ROLE;
RESET
ALTER DEFAULT PRIVILEGES IN SCHEMA m13 GRANT SELECT ON TABLES TO m13_read;
ALTER DEFAULT PRIVILEGES
CREATE TABLE m13.later2 (id int);
CREATE TABLE
SET ROLE m13_alice;
SET
SELECT count(*) FROM m13.later2;
 count 
-------
     0
(1 row)

RESET ROLE;
RESET
-- 3. Row-level security: alice sees only her tenant
ALTER TABLE m13.orders ENABLE ROW LEVEL SECURITY;
ALTER TABLE
CREATE POLICY by_tenant ON m13.orders FOR SELECT
    USING (tenant = current_setting('app.tenant', true));
CREATE POLICY
SET ROLE m13_alice;
SET
SELECT count(*) AS no_tenant_set FROM m13.orders;
 no_tenant_set 
---------------
             0
(1 row)

SET app.tenant = 'acme';
SET
SELECT id, tenant, total FROM m13.orders ORDER BY id;
 id | tenant | total 
----+--------+-------
  1 | acme   |    10
  3 | acme   |    30
(2 rows)

RESET app.tenant;
RESET
RESET ROLE;
RESET
-- the owner (here a superuser) is not subject to the policy
SELECT count(*) AS superuser_sees FROM m13.orders;
 superuser_sees 
----------------
              3
(1 row)

-- 4. Parameters instead of string concatenation
PREPARE by_tenant_q (text) AS SELECT count(*) FROM m13.orders WHERE tenant = $1;
PREPARE
EXECUTE by_tenant_q('acme'' OR ''1''=''1');
 count 
-------
     0
(1 row)

SELECT count(*) AS concatenated FROM m13.orders WHERE tenant = 'acme' OR '1'='1';
 concatenated 
--------------
            3
(1 row)

DROP OWNED BY m13_read;
DROP OWNED
DROP SCHEMA m13 CASCADE;
DROP SCHEMA
DROP ROLE m13_alice;
DROP ROLE
DROP ROLE m13_read;
DROP ROLE
```

### Разбор

- Права проверяются по уровням: сначала `permission denied for schema m13`, после `GRANT USAGE` — `permission denied for table orders`, после `GRANT SELECT` — чтение работает (`count` равен 3), а `DELETE` по-прежнему запрещён: выдано только чтение.
- `GRANT … ON ALL TABLES` действует на существующие таблицы: `later` недоступна. После `ALTER DEFAULT PRIVILEGES` новая таблица `later2` читается сразу.
- С включённым RLS и политикой `by_tenant` роль `m13_alice` без `app.tenant` видит 0 строк (`current_setting(…, true)` вернул `NULL`, сравнение не истинно), а при `app.tenant = 'acme'` — две строки арендатора `acme`.
- Суперпользователь политику обходит (`superuser_sees` — 3), как и владелец таблицы, пока для неё не включено `FORCE ROW LEVEL SECURITY`. Приложение должно подключаться отдельной ролью.
- Параметризованный запрос с текстом `acme' OR '1'='1` ищет арендатора с таким именем и находит 0 строк; склеенная строка превращает то же значение в часть SQL и возвращает все 3 строки.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| приложению нужно читать часть таблиц | отдельная роль + `GRANT` на нужные объекты | подключение под `postgres` |
| много пользователей с одинаковыми правами | групповая роль (`NOLOGIN`) и членство | права каждому вручную |
| таблицы создаются часто | `ALTER DEFAULT PRIVILEGES` | выдавать права после каждого `CREATE TABLE` |
| данные нескольких клиентов в одной таблице | RLS по столбцу клиента | только условие в запросе приложения (ошибка забывается) |
| значения приходят от пользователя | параметры драйвера | склейка строки SQL |

Сравнение с аналогами: на уровне приложения тот же принцип наименьших привилегий описан в [безопасности приложений](../../../application-security/overview.ru.md), а аутентификация пользователей — в [identity](../../../infrastructure-security/overview.ru.md). RLS заменяет проверку арендатора в каждом запросе одним правилом в базе, но не заменяет её отдельную роль приложения.

## Попробуйте сами

1. Уберите второй аргумент `true` из `current_setting('app.tenant', true)` и выполните запрос от имени роли без заданного `app.tenant`. Что вернёт сервер?
2. Выдайте `m13_read` `SELECT` на таблицу, но не `USAGE` на схему. Прочитает ли `m13_alice` таблицу?
3. Подключается ли `m13_alice` к серверу, если роль `m13_read` объявлена `NOLOGIN`?

<details>
<summary>Ответы</summary>

1. Ошибка `unrecognized configuration parameter "app.tenant"` (проверено запуском): с `true` отсутствующий параметр даёт `NULL` и пустой результат, без него — ошибку запроса.
2. Нет: `permission denied for schema m13`, как в первом шаге сценария. Права нужны на оба уровня.
3. Да: `NOLOGIN` относится к самой роли `m13_read`, а вход определяет атрибут `LOGIN` у `m13_alice`. Права группы она получает как её член.

</details>

## Ошибки новичка

- ❌ Приложение под `postgres` → ✅ отдельная роль без лишних прав.
- ❌ Права напрямую пользователям → ✅ групповые роли.
- ❌ Пароль в коде или репозитории → ✅ переменные окружения, хранилище секретов.

## Итоги

- Роль — и пользователь, и группа; права выдают групповым ролям, пользователей включают в группы.
- Чтобы прочитать таблицу, нужны `USAGE` на схему и `SELECT` на таблицу; `SET ROLE` проверяет права без переподключения.
- `GRANT … ON ALL TABLES` не охватывает будущие таблицы: для них задают `ALTER DEFAULT PRIVILEGES`.
- RLS ограничивает строки политикой, но суперпользователь и владелец её обходят.
- Значения передают параметрами, а не склеивают в SQL.

**Дальше:** безопасность — часть эксплуатации: мониторинг, обслуживание и обновления разбираются в [модуле 14](../14-operations/basics.ru.md).

## Связанные материалы

- [Идентификация и безопасность: system design](../../../system-design/modules/15-security-architecture/overview.ru.md)
- [DDL](../03-data-modeling-ddl/overview.ru.md)

## Источники

- [Database Roles](https://www.postgresql.org/docs/17/user-manag.html)
- [Privileges](https://www.postgresql.org/docs/17/ddl-priv.html)
