---
title: "SQL в приложениях: продвинутая теория"
lang: ru
track: sql
kind: module
doc: advanced
slug: 16-sql-in-applications
part: 3
tags: [sql-injection, parameterized-queries, prepared-statements, n-plus-one, migrations, connection-pooling, transactions, keyset-pagination, idempotency, orm]
versions: "PostgreSQL 17.5, Python 3.14 (sqlite3), SQL:2023"
status: draft
updated: 2026-12-15
---

# SQL в приложениях: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## N+1 запросов

Классическая проблема доступа к данным: один запрос за списком и по запросу на каждый элемент. База из 100 авторов и 500 книг; счётчик запросов — через `set_trace_callback`:

```python
import sqlite3
conn = sqlite3.connect(":memory:")
conn.executescript('''
CREATE TABLE authors (id INTEGER PRIMARY KEY, name TEXT);
CREATE TABLE books (id INTEGER PRIMARY KEY, author_id INT, title TEXT);
''')
conn.executemany("INSERT INTO authors VALUES (?,?)", [(i, f"author{i}") for i in range(1, 101)])
conn.executemany("INSERT INTO books VALUES (?,?,?)", [(i, (i % 100) + 1, f"book{i}") for i in range(1, 501)])

count = 0
def trace(_sql):
    global count
    count += 1
conn.set_trace_callback(trace)

def measure(label, fn):
    global count
    count = 0
    result = fn()
    print(f"{label}: {count} queries, {result} books")

def n_plus_one():
    total = 0
    for (aid,) in conn.execute("SELECT id FROM authors").fetchall():          # 1 query
        total += len(conn.execute("SELECT title FROM books WHERE author_id = ?", (aid,)).fetchall())  # N queries
    return total

def one_join():
    return len(conn.execute("SELECT a.id, b.title FROM authors a JOIN books b ON b.author_id = a.id").fetchall())

def batched():
    ids = [r[0] for r in conn.execute("SELECT id FROM authors").fetchall()]
    marks = ",".join("?" * len(ids))
    return len(conn.execute(f"SELECT title FROM books WHERE author_id IN ({marks})", ids).fetchall())

measure("N+1   ", n_plus_one)
measure("join  ", one_join)
measure("batch ", batched)
```

```text
N+1   : 101 queries, 500 books
join  : 1 queries, 500 books
batch : 2 queries, 500 books
```

Те же 500 книг: 101 запрос против одного (JOIN) или двух (пакетная загрузка `IN`). На локальной базе разницы почти не видно, по сети каждый запрос — это задержка. Диагностика: считайте запросы на запрос приложения (лог, трассировка, `pg_stat_statements`). Лечение: JOIN, пакетная загрузка по списку идентификаторов, `LATERAL`/JSON-агрегация ([модуль 14](../14-advanced-queries/advanced.ru.md)), а в ORM — явная жадная загрузка.

## Пул соединений

Соединение с PostgreSQL — это отдельный серверный процесс, их число ограничено:

```sql
SHOW plan_cache_mode;
SHOW max_connections;
SELECT count(*) AS my_backends FROM pg_stat_activity WHERE datname = current_database();
```

```text
 plan_cache_mode
-----------------
 auto
(1 row)

 max_connections
-----------------
 100
(1 row)

 my_backends
-------------
           1
(1 row)
```

Открывать соединение на каждый запрос дорого, а лишние соединения упираются в `max_connections`. Пул держит фиксированное число соединений и выдаёт их по очереди. Игрушечный пул, показывающий поведение «выдать, подождать, вернуть, переиспользовать»:

```python
import queue, sqlite3

class Pool:
    # minimal pool: a fixed set of connections handed out and returned
    def __init__(self, size):
        self.q = queue.Queue()
        self.created = 0
        for _ in range(size):
            self.q.put(sqlite3.connect(":memory:"))
            self.created += 1

    def acquire(self, timeout=0.2):
        return self.q.get(timeout=timeout)         # blocks, then raises queue.Empty

    def release(self, conn):
        self.q.put(conn)

pool = Pool(2)
a = pool.acquire(); b = pool.acquire()
try:
    pool.acquire()
except queue.Empty:
    print("third request waited and timed out; connections created:", pool.created)
pool.release(a)
c = pool.acquire()
print("reused the released connection:", c is a)
```

```text
third request waited and timed out; connections created: 2
reused the released connection: True
```

Размер пула подбирают по числу ядер и профилю запросов, а не «побольше»; при множестве экземпляров приложения суммарное число соединений должно укладываться в `max_connections`. Для большого числа клиентов используют внешний пулер (например, PgBouncer); в режиме «транзакционного» пулинга подготовленные запросы и сессионное состояние требуют особого внимания.

> ⚠️ Проверить: поведение PgBouncer и других пулеров не запускалось; сверяйтесь с его документацией для вашей версии.

## Подготовленные запросы и планы

Для подготовленного запроса PostgreSQL выбирает между **индивидуальным** планом (строится под конкретные параметры) и **общим** (generic, один на любые значения). Таблица из 100 000 строк, 99 000 из которых имеют `grp = 1`:

```sql
PREPARE by_grp (int) AS SELECT count(*) FROM items WHERE grp = $1;
SET plan_cache_mode = force_generic_plan;
EXPLAIN (COSTS OFF) EXECUTE by_grp(1);
EXPLAIN (COSTS OFF) EXECUTE by_grp(100000);
SET plan_cache_mode = force_custom_plan;
EXPLAIN (COSTS OFF) EXECUTE by_grp(1);
EXPLAIN (COSTS OFF) EXECUTE by_grp(100000);
RESET plan_cache_mode;
```

```text
                     QUERY PLAN
----------------------------------------------------
 Aggregate
   ->  Index Only Scan using items_grp_idx on items
         Index Cond: (grp = $1)
(3 rows)

                     QUERY PLAN
----------------------------------------------------
 Aggregate
   ->  Index Only Scan using items_grp_idx on items
         Index Cond: (grp = $1)
(3 rows)

        QUERY PLAN
---------------------------
 Aggregate
   ->  Seq Scan on items
         Filter: (grp = 1)
(3 rows)

                     QUERY PLAN
----------------------------------------------------
 Aggregate
   ->  Index Only Scan using items_grp_idx on items
         Index Cond: (grp = 100000)
(3 rows)
```

Общий план одинаков для обоих значений (`grp = $1`), индивидуальный для частого значения — `Seq Scan`, для редкого — индекс. Режим по умолчанию `plan_cache_mode = auto` сам решает, какой план использовать после нескольких выполнений. Перекошенное распределение значений — частая причина «медленных только в приложении» запросов.

## Постраничный вывод в приложении

`OFFSET` читает и отбрасывает пропущенные строки; **keyset-пагинация** продолжает с последнего ключа:

```sql
SELECT id, v FROM items ORDER BY id LIMIT 3 OFFSET 99990;
```

```text
  id   |   v
-------+--------
 99991 | v99991
 99992 | v99992
 99993 | v99993
(3 rows)
```

```sql
SELECT id, v FROM items WHERE id > 99992 ORDER BY id LIMIT 3;
```

```text
  id   |   v
-------+--------
 99993 | v99993
 99994 | v99994
 99995 | v99995
(3 rows)
```

Обе страницы совпадают по смыслу. Разница в работе:

```sql
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT id FROM items ORDER BY id LIMIT 10 OFFSET 90000;
```

```text
                                 QUERY PLAN
-----------------------------------------------------------------------------
 Limit (actual rows=10 loops=1)
   ->  Index Only Scan using items_pkey on items (actual rows=90010 loops=1)
         Heap Fetches: 90010
(3 rows)
```

```sql
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT id FROM items WHERE id > 90000 ORDER BY id LIMIT 10;
```

```text
                                QUERY PLAN
--------------------------------------------------------------------------
 Limit (actual rows=10 loops=1)
   ->  Index Only Scan using items_pkey on items (actual rows=10 loops=1)
         Index Cond: (id > 90000)
         Heap Fetches: 10
(4 rows)
```

С `OFFSET 90000` индекс прочитал 90 010 строк ради десяти, с условием по ключу — десять. Цена: keyset не умеет «прыгнуть на страницу 500» и требует уникального, упорядоченного ключа (при составном порядке — ключ из нескольких столбцов).

## Миграции схемы

Схему версионируют так же, как код: набор пронумерованных скриптов и таблица «что уже применено».

```sql
CREATE TABLE schema_migrations (version int PRIMARY KEY, name text NOT NULL, applied_at timestamptz NOT NULL DEFAULT now());
CREATE TABLE accounts (id int GENERATED ALWAYS AS IDENTITY PRIMARY KEY, email text);
INSERT INTO accounts (email) SELECT 'u'||g||'@x.com' FROM generate_series(1,5) g;
INSERT INTO schema_migrations (version, name) VALUES (1, 'create accounts');
```

Изменение, совместимое с работающим приложением, делают по схеме **expand → backfill → contract**: добавить столбец как nullable, заполнить, затем ужесточить:

```sql
BEGIN;
ALTER TABLE accounts ADD COLUMN status text;                                  -- expand: nullable, no rewrite
UPDATE accounts SET status = 'active' WHERE status IS NULL;                   -- backfill (in batches for big tables)
ALTER TABLE accounts ALTER COLUMN status SET NOT NULL;                        -- contract
INSERT INTO schema_migrations (version, name) VALUES (2, 'accounts.status');
COMMIT;
SELECT version, name FROM schema_migrations ORDER BY version;
```

```text
 version |      name
---------+-----------------
       1 | create accounts
       2 | accounts.status
(2 rows)
```

Миграция атомарна, потому что DDL в PostgreSQL транзакционный ([модуль 06](../06-ddl-and-constraints/basics.ru.md)). Скрипты делают идемпотентными, где это возможно:

```sql
CREATE TABLE IF NOT EXISTS accounts (id int);
CREATE INDEX IF NOT EXISTS accounts_email_idx ON accounts (email);
CREATE INDEX IF NOT EXISTS accounts_email_idx ON accounts (email);
SELECT indexname FROM pg_indexes WHERE schemaname = current_schema() AND tablename = 'accounts' ORDER BY 1;
```

```text
NOTICE:  relation "accounts" already exists, skipping
NOTICE:  relation "accounts_email_idx" already exists, skipping
     indexname
--------------------
 accounts_email_idx
 accounts_pkey
(2 rows)
```

Добавление столбца с константным `DEFAULT` не переписывает таблицу, а с изменчивым (`random()`) переписывает (определено по смене файла отношения):

```sql
SELECT pg_relation_filenode('accounts') AS before \gset
ALTER TABLE accounts ADD COLUMN plan text NOT NULL DEFAULT 'free';
SELECT pg_relation_filenode('accounts') = :before AS same_file_after_const_default;
ALTER TABLE accounts ADD COLUMN token double precision NOT NULL DEFAULT random();
SELECT pg_relation_filenode('accounts') = :before AS same_file_after_volatile_default;
```

```text
 same_file_after_const_default
-------------------------------
 t
(1 row)

 same_file_after_volatile_default
----------------------------------
 f
(1 row)
```

Для больших таблиц это разница между мгновенной миграцией и блокировкой на минуты. Индексы создавайте `CONCURRENTLY` ([модуль 10](../10-indexes/advanced.ru.md)), а крупные обновления — пачками.

## ORM или SQL

ORM ([Entity Framework Core](../../../entity-framework-core/overview.ru.md) и др.) даёт типобезопасность, отслеживание изменений и миграции, но прячет SQL. Практическая схема: ORM для типового CRUD, явный SQL (или представления) для отчётов и сложных запросов; и в любом случае — **смотреть на фактически исполняемый SQL** и считать запросы (см. N+1). ORM параметризует значения сам, но «сырые» строки, которые вы конкатенируете в него, остаются вашей ответственностью.

## Связанные материалы

- [Базовая теория](basics.ru.md), [экспертная](expert.ru.md).

## Источники

- [PostgreSQL: PREPARE](https://www.postgresql.org/docs/17/sql-prepare.html)
- [PostgreSQL: plan_cache_mode](https://www.postgresql.org/docs/17/runtime-config-query.html#GUC-PLAN-CACHE-MODE)
- [PostgreSQL: ALTER TABLE (notes on ADD COLUMN)](https://www.postgresql.org/docs/17/sql-altertable.html)
- [PostgreSQL: INSERT ... ON CONFLICT](https://www.postgresql.org/docs/17/sql-insert.html#SQL-ON-CONFLICT)
- [PostgreSQL: Connection settings (max_connections)](https://www.postgresql.org/docs/17/runtime-config-connection.html)
- [Python: sqlite3 — DB-API 2.0 interface](https://docs.python.org/3/library/sqlite3.html)
- [OWASP: SQL Injection Prevention Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/SQL_Injection_Prevention_Cheat_Sheet.html)
- [Use The Index, Luke: Fetching next page (keyset pagination)](https://use-the-index-luke.com/sql/partial-results/fetch-next-page)
