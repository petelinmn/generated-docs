---
title: "psycopg: продвинутая теория"
lang: ru
track: postgresql
kind: library
doc: advanced
slug: psycopg
part: 1
tags: [psycopg,python,postgresql,connection-pool,sql-injection]
versions: "psycopg 3.3.9, psycopg-pool 3.3.3, PostgreSQL 17"
status: verified
updated: 2026-11-30
---

# psycopg: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры продолжают [базовую теорию](basics.ru.md); `conn` создан с `dict_row`.

## Списки и идентификаторы

`IN %s` с кортежем не работает; передавайте список в `= ANY(%s)`. Имена таблиц и столбцов параметрами не передаются — есть модуль `psycopg.sql`:

```python
from psycopg import sql

conn.execute("SELECT * FROM items WHERE name IN %s", (("pen",),))      # SyntaxError at "$1"
conn.rollback()
conn.execute("SELECT name FROM items WHERE name = ANY(%s)", (["pen"],))
conn.execute(sql.SQL("SELECT count(*) AS n FROM {}").format(sql.Identifier("items")))
print(sql.SQL("SELECT {f} FROM t WHERE x = {v}").format(
    f=sql.Identifier("we ird"), v=sql.Literal("O'Hara")).as_string(conn))
```

```text
SELECT "we ird" FROM t WHERE x = 'O''Hara'
```

## Транзакции

После ошибки транзакция прервана до отката:

```text
UniqueViolation duplicate key value violates unique constraint "items_name_key"
InFailedSqlTransaction current transaction is aborted, commands ignored until end of transaction block
```

`conn.transaction()` оформляет блок; вложенный блок становится точкой сохранения (savepoint):

```python
with conn.transaction():
    conn.execute("INSERT INTO items(name, price) VALUES ('ink', 3)")
    try:
        with conn.transaction():
            conn.execute("INSERT INTO items(name, price) VALUES ('ink', 4)")
    except psycopg.errors.UniqueViolation as e:
        print("savepoint caught", e.sqlstate, e.diag.constraint_name)
conn.commit()
```

```text
savepoint caught 23505 items_name_key
```

Если до `with conn.transaction()` уже открыта транзакция, блок становится в ней точкой сохранения и сам ничего не фиксирует — отсюда `conn.commit()`.

Команды вроде `VACUUM` требуют `autocommit=True`:

```text
ActiveSqlTransaction VACUUM cannot run inside a transaction block
```

## Массовая загрузка

```python
with conn.cursor() as cur:
    cur.executemany("INSERT INTO items(name, price) VALUES (%s, %s)",
                    [(f"n{i}", i) for i in range(3)])
    print(cur.rowcount)
    with cur.copy("COPY items (name, price) FROM STDIN") as copy:
        for i in range(1000):
            copy.write_row((f"c{i}", i % 7))
    print(cur.rowcount)
```

```text
3
1000
```

`COPY` — самый быстрый путь для больших объёмов.

## Большие выборки

Обычный курсор забирает весь результат в память клиента. Серверный (именованный) отдаёт порциями:

```python
with psycopg.connect(os.environ["DATABASE_URL"]) as conn2:
    with conn2.cursor(name="big") as cur:
        cur.itersize = 500
        cur.execute("SELECT generate_series(1, 2000)")
        print(sum(r[0] for r in cur))
```

```text
2001000
```

## JSON

`dict` сам не адаптируется; оберните в `Jsonb`:

```python
from psycopg.types.json import Jsonb

conn.execute("UPDATE items SET tags = %s WHERE name = 'pen'", [Jsonb({"color": "blue"})])
conn.execute("SELECT %s", [{"a": 1}])   # ProgrammingError: cannot adapt type 'dict'
```

## Пул соединений

```python
from psycopg_pool import ConnectionPool

with ConnectionPool(os.environ["DATABASE_URL"], min_size=1, max_size=2, timeout=1) as pool:
    pool.wait()
    with pool.connection() as a, pool.connection() as b:
        with pool.connection():      # PoolTimeout: couldn't get a connection after 1.00 sec
            pass
```

`pool.connection()` фиксирует или откатывает транзакцию и возвращает соединение. Размер пула считайте с учётом `max_connections` и числа процессов приложения.

## Частые ошибки

- ❌ Ловить ошибку и продолжать в той же транзакции → ✅ `rollback` или savepoint.
- ❌ Брать из пула второе соединение, держа первое → ✅ риск взаимной блокировки пула.
- ❌ Долгая транзакция вокруг сетевых вызовов → ✅ короткие транзакции.

## Связанные материалы

- [Эксплуатация: соединения](../../modules/14-operations/overview.ru.md)
- [JSON и операторы](../../modules/08-json-and-operators/overview.ru.md)

## Источники

- [Transactions management](https://www.psycopg.org/psycopg3/docs/basic/transactions.html)
- [Using COPY](https://www.psycopg.org/psycopg3/docs/basic/copy.html)
- [Connection pools](https://www.psycopg.org/psycopg3/docs/advanced/pool.html)
