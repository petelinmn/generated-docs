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
status: draft
updated: 2026-11-30
---

# Основы PostgreSQL: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** командная строка и Docker · **Время:** ~2 ч

## О чём этот модуль

Сквозная предметная область трека — интернет-магазин: покупатели, заказы и товары. Модуль отвечает на вопросы, с которых начинается любая работа с реляционной базой данных: как программа получает данные, где хранится таблица и как её найти. К концу модуля читатель умеет:

- объяснить, как клиент и сервер обмениваются SQL-командами;
- запустить локальный сервер в контейнере и подключиться к нему через `psql`;
- различать кластер, базу данных, схему и таблицу;
- создать схему и таблицу магазина, вставить строки и объяснить ошибку `relation does not exist`.

Работа с контейнерами описана в [треке Docker](../../../docker/overview.ru.md); знание SQL не требуется.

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

## Модель: адрес объекта — база, схема, таблица

Сервер PostgreSQL похож на здание с отдельными залами. **Кластер** — всё здание: один процесс сервера, один порт и один каталог данных. **База данных** — зал: подключение открывается ровно к одной базе. **Схема** — стеллаж внутри зала со своими папками (таблицами). **Таблица** — папка со строками одного вида. Полное имя таблицы — `схема.таблица` (`shop.customers`); короткое имя сервер ищет по списку схем `search_path`. **`psql`** — консольный клиент, который отправляет SQL и печатает ответ.

```mermaid
flowchart TD
  C[cluster: one server, port 5432] --> DB1[database learn]
  C --> DB2[database postgres]
  DB1 --> S1[schema shop]
  DB1 --> S2[schema public]
  S1 --> T[table shop.customers]
```

## Сценарий: схема и таблица покупателей магазина

Скрипт создаёт схему `shop` и таблицу `shop.customers`, вставляет двух покупателей и показывает, как короткое имя `customers` не находится, пока схема не добавлена в `search_path`. Команда `psql -a` печатает выполняемые команды вместе с ответами. `SET client_min_messages` скрывает служебные уведомления; результаты получены на PostgreSQL 17.12 в контейнере `postgres:17-alpine`:

`shop.sql`:

```sql
SET client_min_messages = warning;
DROP SCHEMA IF EXISTS shop CASCADE;
CREATE SCHEMA shop;
CREATE TABLE shop.customers (
    id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    name text NOT NULL
);
INSERT INTO shop.customers (name) VALUES ('Ada'), ('Linus') RETURNING *;
SELECT * FROM customers;
SELECT * FROM shop.customers;
SHOW search_path;
SET search_path = shop, public;
SELECT count(*) FROM customers;
\dt shop.*
\d shop.customers
```

```text
SET client_min_messages = warning;
SET
DROP SCHEMA IF EXISTS shop CASCADE;
DROP SCHEMA
CREATE SCHEMA shop;
CREATE SCHEMA
CREATE TABLE shop.customers (
    id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    name text NOT NULL
);
CREATE TABLE
INSERT INTO shop.customers (name) VALUES ('Ada'), ('Linus') RETURNING *;
 id | name  
----+-------
  1 | Ada
  2 | Linus
(2 rows)

INSERT 0 2
SELECT * FROM customers;
ERROR:  relation "customers" does not exist
LINE 1: SELECT * FROM customers;
                      ^
SELECT * FROM shop.customers;
 id | name  
----+-------
  1 | Ada
  2 | Linus
(2 rows)

SHOW search_path;
   search_path   
-----------------
 "$user", public
(1 row)

SET search_path = shop, public;
SET
SELECT count(*) FROM customers;
 count 
-------
     2
(1 row)

\dt shop.*
           List of relations
 Schema |   Name    | Type  |  Owner   
--------+-----------+-------+----------
 shop   | customers | table | postgres
(1 row)

\d shop.customers
                        Table "shop.customers"
 Column |  Type  | Collation | Nullable |           Default            
--------+--------+-----------+----------+------------------------------
 id     | bigint |           | not null | generated always as identity
 name   | text   |           | not null | 
Indexes:
    "customers_pkey" PRIMARY KEY, btree (id)
```

### Разбор

- `INSERT … RETURNING *` вернул строки с номерами 1 и 2: столбец `id` с `GENERATED ALWAYS AS IDENTITY` заполняет сервер.
- `SELECT * FROM customers` дал `relation "customers" does not exist`: путь поиска `"$user", public` не содержит схему `shop`. Таблица на месте, а имя неполное; `SELECT * FROM shop.customers` работает.
- `SET search_path = shop, public` добавил схему в путь, и короткое имя заработало. Настройка действует до конца сеанса; на все новые подключения роли её распространяет `ALTER ROLE … SET search_path` (проверено запуском).
- `\dt` и `\d` — команды `psql`: список таблиц схемы и описание таблицы с типами, ограничением `not null`, значением по умолчанию и индексом первичного ключа.

## Когда использовать PostgreSQL

Подходит: данные со связями и правилами (заказы, платежи, учёт), когда важны транзакции и согласованность, сложные запросы и расширяемость (JSON, полнотекстовый поиск, геоданные). Не подходит, лучше взять другое: огромный поток простых записей и чтений по ключу с горизонтальным масштабированием — хранилища ключ-значение вроде [Redis](../../../redis/overview.ru.md); аналитика по миллиардам строк — колоночные базы вроде [ClickHouse](../../../clickhouse/overview.ru.md); поиск по тексту с ранжированием — [OpenSearch](../../../opensearch/overview.ru.md).

| Критерий | PostgreSQL | MySQL | SQLite | Redis |
|---|---|---|---|---|
| модель | реляционная, расширяемая | реляционная | реляционная, встроенная | ключ-значение |
| сервер | отдельный процесс | отдельный процесс | библиотека в приложении | отдельный процесс |
| транзакции | полные, с изоляцией | полные | полные, один писатель | ограниченные |
| типичное применение | основная база сервиса | веб-приложения | локальные данные, тесты | кэш, очереди |

Базовый SQL разных СУБД и диалекты разбирает [трек SQL](../../../sql/overview.ru.md).

## Попробуйте сами

1. Выполните `SELECT count(*) FROM customers` в новом подключении после `SET search_path` в другом. Найдётся ли таблица?
2. Выполните `ALTER ROLE postgres SET search_path = shop, public` и откройте новое подключение. Как изменится ответ?
3. В какой базе окажется таблица, если подключиться к `postgres` и создать `shop.customers` там?

<details>
<summary>Ответы</summary>

1. Нет: `SET` действует только в своём сеансе, в новом подключении снова `relation "customers" does not exist` (проверено запуском).
2. Новое подключение найдёт таблицу: запрос вернёт `2` (проверено). Настройку снимает `ALTER ROLE postgres RESET search_path`.
3. В базе `postgres`: это другая база кластера, данные базы `learn` в ней не видны; подключение всегда открыто ровно к одной базе.

</details>

## Ошибки новичка

- ❌ Считать базу и схему одним и тем же → ✅ база содержит схемы.
- ❌ Забыть `;` и ждать результата → ✅ завершить команду.
- ❌ Ожидать, что запрос из одной базы увидит таблицу другой → ✅ подключаться к нужной базе или держать данные в разных схемах одной базы.
- ❌ Хранить нужные данные в контейнере без тома → ✅ подключать volume.

## Итоги

- Клиент (`psql`, драйвер приложения) отправляет SQL серверу, который владеет файлами данных, проверяет права и выполняет запросы.
- Кластер — один сервер с портом и каталогом данных; в нём несколько баз, в базе — схемы, в схеме — таблицы.
- Подключение открывается к одной базе; полное имя таблицы — `схема.таблица`, короткое ищется по `search_path`.
- `RETURNING` возвращает вставленные строки, `GENERATED ALWAYS AS IDENTITY` выдаёт номера, `PRIMARY KEY` гарантирует уникальность.
- Команды `psql` с обратной косой чертой (`\dt`, `\d`) работают только в клиенте.

**Дальше:** таблица с покупателями создана, но выбирать из неё данные умеют пока только самые простые запросы. Как фильтровать, сортировать и группировать строки, — в [модуле 02](../02-sql-queries/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- Следующий модуль: [02 · SQL-запросы](../02-sql-queries/overview.ru.md)

## Источники

- [PostgreSQL 17: architectural fundamentals](https://www.postgresql.org/docs/17/tutorial-arch.html)
- [PostgreSQL 17: managing databases](https://www.postgresql.org/docs/17/managing-databases.html)
- [PostgreSQL 17: psql](https://www.postgresql.org/docs/17/app-psql.html)
