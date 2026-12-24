---
title: "Резервные копии: базовая теория"
lang: ru
track: postgresql
kind: module
doc: basics
slug: 12-backups-and-recovery
part: 3
tags: [backup,pg-dump,pg-basebackup,point-in-time-recovery,wal]
versions: "PostgreSQL 17+"
status: draft
updated: 2026-11-30
---

# Резервные копии: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [основы PostgreSQL](../01-postgresql-basics/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

[Реплика](../11-replication/basics.ru.md) переносит на второй сервер и ошибочный `DELETE`, поэтому от человеческих ошибок защищают только отдельные копии данных. Модуль о логических резервных копиях: как снять копию одной базы, проверить её содержимое, восстановить целиком и по одной таблице. К концу читатель умеет:

- создавать дамп в текстовом и в custom-форматах (`pg_dump`);
- восстанавливать дамп (`psql`, `pg_restore`) и читать оглавление дампа;
- восстановить одну таблицу после ошибочного удаления;
- объяснять, что не попадает в дамп (роли) и чем дамп отличается от физической копии.

## Модель: фотография и страховой полис

**Резервная копия (backup)** — набор данных, из которого можно восстановить информацию на другом сервере или после сбоя. **Логическая копия** описывает базу в виде объектов и данных: команд `CREATE TABLE` и строк для `COPY`. **Физическая копия** повторяет файлы кластера. Аналогия: логическая копия — чертёж здания с описанием обстановки, по нему можно построить здание заново и даже в другом городе; физическая — слепок самого здания. Копия, из которой ни разу не восстанавливались, — только предположение.

```mermaid
flowchart LR
  DB[(shop12)] -->|pg_dump| SQL["plain .sql: psql"]
  DB -->|"pg_dump -Fc"| CUS["custom .dump: pg_restore"]
  SQL --> NEW[(new database)]
  CUS --> NEW
  CUS -->|"--table=orders"| ONE[one table back]
```

## Зачем это нужно

Диск ломается, миграция удаляет не то, приложение портит данные. [Реплика](../11-replication/basics.ru.md) повторяет ошибку, а резервная копия (backup) позволяет вернуться назад. Копия, из которой ни разу не восстанавливались, — это предположение.

| Вид | Инструмент | Что копирует | Восстановление |
|---|---|---|---|
| Логическая | `pg_dump` | одну базу в виде объектов и данных | выборочно, в другую версию |
| Физическая | `pg_basebackup` | весь кластер файлами | целиком, та же мажорная версия |
| Непрерывная | физическая + архив WAL | кластер и все изменения | на любой момент времени |

## Первый дамп

Внутри контейнера (`docker exec -it learn-postgres sh`):

```bash
createdb -U postgres shop
psql -U postgres -d shop -c "CREATE TABLE c (id int PRIMARY KEY, name text);
  CREATE TABLE o (id int PRIMARY KEY, c int REFERENCES c);
  INSERT INTO c VALUES (1,'a'),(2,'b'); INSERT INTO o VALUES (1,1)"

pg_dump -U postgres -d shop -f /tmp/shop.sql        # plain SQL
pg_dump -U postgres -Fc -d shop -f /tmp/shop.dump   # custom format

createdb -U postgres restored
pg_restore -U postgres -d restored /tmp/shop.dump
psql -U postgres -d restored -c "SELECT count(*) FROM c"
```

```text
 count
-------
     2
```

Обычный SQL восстанавливают `psql`, остальные форматы — `pg_restore`:

```bash
createdb -U postgres restored_sql
psql -U postgres -d restored_sql -X -v ON_ERROR_STOP=1 --single-transaction -f /tmp/shop.sql
```

`ON_ERROR_STOP` останавливает на первой ошибке, `--single-transaction` не оставляет половину результата.

Дамп — это согласованный снимок на момент старта: он не блокирует чтение и запись, но мешает операциям с исключительной блокировкой, например многим формам `ALTER TABLE`.

## Что не попадает в дамп

`pg_dump` копирует **одну базу**. Роли и табличные пространства общие для кластера:

```bash
pg_dumpall -U postgres --globals-only -f /tmp/globals.sql
```

Этот файл содержит хэши паролей — храните его как секрет. Статистики планировщика в дампе нет: после восстановления выполните `ANALYZE`.

## Сценарий: дамп, восстановление и потерянная таблица

Скрипт работает в контейнере PostgreSQL (в примере — `learn-pgrw`; подставьте имя своего контейнера с PostgreSQL 17, пользователь `postgres`). Он создаёт базу `shop12` с двумя связанными таблицами, снимает дамп в двух форматах, читает оглавление, восстанавливает в новую базу, пробует восстановить обычный SQL поверх готовой схемы, затем стирает заказы и возвращает их из дампа и проверяет, что роли в дамп не входят. Результаты получены на PostgreSQL 17.12:

`dump.sh`:

```bash
#!/usr/bin/env bash
# Logical backup and restore inside a throwaway PostgreSQL container.
set -u
exec 2>&1
export MSYS_NO_PATHCONV=1
C=learn-pgrw
x() { docker exec "$C" "$@"; }
P="psql -U postgres -X"
x dropdb -U postgres --if-exists shop12 >/dev/null 2>&1; x dropdb -U postgres --if-exists restored12 >/dev/null 2>&1

x createdb -U postgres shop12
x $P -d shop12 -c "CREATE TABLE customers (id int PRIMARY KEY, name text);
                   CREATE TABLE orders (id int PRIMARY KEY, customer_id int REFERENCES customers);
                   INSERT INTO customers VALUES (1,'Ann'),(2,'Bob'),(3,'Eve');
                   INSERT INTO orders VALUES (1,1),(2,2)"

echo "--- two formats"
x pg_dump -U postgres -d shop12 -f /tmp/shop12.sql
x pg_dump -U postgres -Fc -d shop12 -f /tmp/shop12.dump
echo "COPY blocks in the plain file:"; x grep -c '^COPY' /tmp/shop12.sql

echo "--- table of contents of the custom format"
x pg_restore -l /tmp/shop12.dump | grep -E 'TABLE|CONSTRAINT' | sed 's/^[0-9]*; [0-9]* [0-9]* //'

echo "--- restore into a new database"
x createdb -U postgres restored12
x pg_restore -U postgres -d restored12 /tmp/shop12.dump
x $P -d restored12 -c "SELECT count(*) AS customers FROM customers" -c "SELECT count(*) AS orders FROM orders"

echo "--- plain SQL: restore into a database that already has the objects"
x $P -d restored12 -v ON_ERROR_STOP=1 --single-transaction -f /tmp/shop12.sql 2>&1 | grep -E 'ERROR|already'

echo "--- a mistake, then recovery of one table"
x $P -d shop12 -c "DELETE FROM orders"
x $P -d shop12 -c "SELECT count(*) AS orders FROM orders"
x pg_restore -U postgres -d shop12 --data-only --table=orders --disable-triggers /tmp/shop12.dump
x $P -d shop12 -c "SELECT count(*) AS orders FROM orders"

echo "--- roles are not in the dump"
x $P -c "CREATE ROLE shopper12 LOGIN"
x pg_dumpall -U postgres --globals-only | grep -c 'shopper12'
x $P -c "DROP ROLE shopper12"

x dropdb -U postgres shop12; x dropdb -U postgres restored12
x rm -f /tmp/shop12.sql /tmp/shop12.dump
```

```text
CREATE TABLE
CREATE TABLE
INSERT 0 3
INSERT 0 2
--- two formats
COPY blocks in the plain file:
2
--- table of contents of the custom format
TABLE public customers postgres
TABLE public orders postgres
TABLE DATA public customers postgres
TABLE DATA public orders postgres
CONSTRAINT public customers customers_pkey postgres
CONSTRAINT public orders orders_pkey postgres
FK CONSTRAINT public orders orders_customer_id_fkey postgres
--- restore into a new database
 customers 
-----------
         3
(1 row)

 orders 
--------
      2
(1 row)

--- plain SQL: restore into a database that already has the objects
psql:/tmp/shop12.sql:33: ERROR:  relation "customers" already exists
--- a mistake, then recovery of one table
DELETE 2
 orders 
--------
      0
(1 row)

 orders 
--------
      2
(1 row)

--- roles are not in the dump
CREATE ROLE
2
DROP ROLE
```

### Разбор

- В обычном SQL-файле два блока `COPY` — по одному на таблицу; custom-формат содержит те же объекты, а `pg_restore -l` печатает оглавление: таблицы, данные (`TABLE DATA`), ограничения и внешний ключ. Оглавление позволяет выбирать, что восстанавливать.
- В новой базе `restored12` оказалось 3 клиента и 2 заказа: восстановление целиком работает.
- Повторное применение обычного SQL к базе с готовой схемой остановилось на первой ошибке `relation "customers" already exists`: `ON_ERROR_STOP` и `--single-transaction` не оставили ничего наполовину.
- После `DELETE FROM orders` заказов 0; `pg_restore --data-only --table=orders --disable-triggers` вернул 2. Ключ `--disable-triggers` отключает проверку внешних ключей на время загрузки и требует прав суперпользователя.
- `pg_dumpall --globals-only` нашёл роль `shopper12` (две строки в файле: создание и параметры), хотя в дамп базы она не входит.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| копия одной базы, перенос на другую версию | `pg_dump` | физическая копия: только та же мажорная версия |
| выбрать таблицу при восстановлении | custom-формат + `pg_restore --table` | обычный SQL-файл |
| копия всего кластера, большие объёмы | `pg_basebackup` + архив WAL | дамп: долго восстанавливается |
| вернуться на момент до ошибки | физическая копия + архив WAL (восстановление на момент времени) | только дамп: он на момент старта |
| роли и табличные пространства | `pg_dumpall --globals-only` | `pg_dump` одной базы |

Сравнение с аналогами: схему и данные с версионированием обычно ведут миграциями ([EF Core](../../../entity-framework-core/overview.ru.md)), но миграции не заменяют копию данных. Хранение копий и план восстановления после аварии — тема [проектирования систем](../../../system-design/modules/16-multi-region-and-dr/overview.ru.md).

## Попробуйте сами

1. Выполните `pg_restore` одного и того же дампа дважды в одну базу. Сколько ошибок и какой код возврата?
2. Повторите восстановление с ключами `--clean --if-exists`. Что изменится?
3. Почему после восстановления дампа полезно выполнить `ANALYZE`?

<details>
<summary>Ответы</summary>

1. Три ошибки (таблица уже существует, дубликат ключа при `COPY`, второй первичный ключ), итог `errors ignored on restore: 3` и код возврата 1 (проверено запуском).
2. Перед созданием объекты удаляются, и восстановление проходит без ошибок (код 0, в таблице те же строки).
3. Статистика планировщика в дамп не входит, и пока автоанализ её не соберёт, планы строятся по неточным оценкам (см. [модуль 09](../09-performance-explain/basics.ru.md)).

</details>

## Ошибки новичка

- ❌ Считать реплику копией → ✅ отдельные копии.
- ❌ Копия на том же диске → ✅ другое хранилище.
- ❌ Не проверять восстановление → ✅ регулярные тестовые восстановления.
- ❌ Копировать каталог данных работающего сервера через `cp` → ✅ `pg_basebackup`.

## Итоги

- Логическая копия (`pg_dump`) — снимок одной базы на момент старта; физическая (`pg_basebackup`) копирует весь кластер.
- Обычный SQL восстанавливается `psql`, остальные форматы — `pg_restore`; custom-формат позволяет выбрать объекты.
- `ON_ERROR_STOP` и `--single-transaction` не оставляют наполовину восстановленную базу.
- Роли и табличные пространства входят в `pg_dumpall --globals-only`, а не в дамп базы; файл с хэшами паролей хранят как секрет.
- Копия, из которой не проверяли восстановление, — предположение: тестовое восстановление нужно делать регулярно.

**Дальше:** кто и что имеет право делать в базе — роли, права и защита соединений в [модуле 13](../13-security/basics.ru.md).

## Связанные материалы

- [Репликация](../11-replication/overview.ru.md)
- [Мультирегион и восстановление](../../../system-design/modules/16-multi-region-and-dr/overview.ru.md)

## Источники

- [SQL Dump](https://www.postgresql.org/docs/17/backup-dump.html)
- [pg_dump](https://www.postgresql.org/docs/17/app-pgdump.html)
