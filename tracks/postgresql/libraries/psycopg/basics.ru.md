---
title: "psycopg: базовая теория"
lang: ru
track: postgresql
kind: library
doc: basics
slug: psycopg
part: 1
tags: [psycopg,python,postgresql,connection-pool,sql-injection]
versions: "psycopg 3.3.9, psycopg-pool 3.3.3, PostgreSQL 17"
status: verified
updated: 2026-11-30
---

# psycopg: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [SQL-запросы](../../modules/02-sql-queries/basics.ru.md), Python · **Время:** ~2 ч

psycopg 3 — драйвер PostgreSQL для Python: соединения, параметры, транзакции, `COPY`, асинхронность.

## Установка

```bash
pip install "psycopg[binary,pool]"
export DATABASE_URL=postgresql://postgres:learn@127.0.0.1:5432/learn
```

`binary` ставит готовую сборку libpq, `pool` — пакет `psycopg_pool`. Строку подключения берите из окружения, не из кода.

## Быстрый старт

```python
import os
from decimal import Decimal
import psycopg

with psycopg.connect(os.environ["DATABASE_URL"]) as conn:
    conn.execute("DROP TABLE IF EXISTS items")
    conn.execute("""CREATE TABLE items (id serial PRIMARY KEY, name text UNIQUE NOT NULL,
                    price numeric(10,2) NOT NULL, tags jsonb)""")
    cur = conn.execute("INSERT INTO items (name, price) VALUES (%s, %s) RETURNING id",
                       ("pen", Decimal("1.50")))
    print(cur.fetchone())
    print(conn.execute("SELECT name, price FROM items WHERE price > %(min)s", {"min": 1}).fetchall())
print(conn.closed)
```

```text
(1,)
[('pen', Decimal('1.50'))]
True
```

Выход из блока `with` **фиксирует транзакцию** (при исключении — откатывает) и закрывает соединение. `numeric` приходит как `Decimal`.

## Параметры

Следующие строки выполняются внутри открытого соединения. Значения передаются отдельно от SQL. Плейсхолдер всегда `%s` (или `%(name)s`) для любого типа и **без кавычек**:

```python
conn.execute("SELECT %s", "abc")          # TypeError: parameters must be a sequence or a mapping
conn.execute("SELECT '%s'", (1,))         # returns the text '$1', not 1
conn.execute("SELECT 10 % 3, %s", (1,))   # ProgrammingError: incomplete placeholder
conn.execute("SELECT 10 %% 3, %s", (1,))  # a literal % is doubled
```

Один параметр — это `(value,)` или `[value]`.

## Строки результата

```python
from psycopg.rows import dict_row

with psycopg.connect(os.environ["DATABASE_URL"], row_factory=dict_row) as conn:
    print(conn.execute("SELECT * FROM items").fetchall())
```

```text
[{'id': 1, 'name': 'pen', 'price': Decimal('1.50'), 'tags': None}]
```

## Ошибки новичка

- ❌ f-строки в SQL → ✅ параметры.
- ❌ Соединение на каждый запрос веб-приложения → ✅ пул.
- ❌ Забыть, что без `autocommit` первый же запрос открывает транзакцию → ✅ фиксируйте или используйте `with`.

## Связанные материалы

- [Транзакции](../../modules/06-transactions/overview.ru.md)
- [Безопасность](../../modules/13-security/overview.ru.md)
- [Python](../../../python/overview.ru.md)

## Источники

- [Basic module usage](https://www.psycopg.org/psycopg3/docs/basic/usage.html)
- [Passing parameters](https://www.psycopg.org/psycopg3/docs/basic/params.html)
