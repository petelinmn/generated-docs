---
title: "SQL в приложениях: базовая теория"
lang: ru
track: sql
kind: module
doc: basics
slug: 16-sql-in-applications
part: 3
tags: [sql-injection, parameterized-queries, prepared-statements, n-plus-one, migrations, connection-pooling, transactions, keyset-pagination, idempotency, orm]
versions: "PostgreSQL 17.5, Python 3.14 (sqlite3), SQL:2023"
status: draft
updated: 2026-12-15
---

# SQL в приложениях: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [SELECT](../02-select/basics.ru.md), [изменение данных](../05-data-modification/basics.ru.md), [транзакции](../12-transactions-and-isolation/basics.ru.md) · **Время:** ~2 ч

Приложение не вводит SQL руками: оно собирает запросы из значений, пришедших извне. Этот модуль — о стыке кода и базы. Клиентские примеры написаны на Python со встроенным `sqlite3` (стандартная библиотека, запускаются без сервера), серверные — на PostgreSQL 17.5. Вывод скопирован из запуска.

## SQL-инъекция

Если значение подставляется в текст запроса, пользователь может изменить смысл запроса. Таблица `users` из трёх строк; поиск по имени с конкатенацией:

```python
import sqlite3
conn = sqlite3.connect(":memory:")
conn.executescript('''
CREATE TABLE users (id INTEGER PRIMARY KEY, name TEXT, role TEXT);
INSERT INTO users VALUES (1,'ann','admin'),(2,'bob','user'),(3,'eve','user');
''')

def find_user(name):
    sql = f"SELECT id, name FROM users WHERE name = '{name}'"   # string concatenation: unsafe
    return sql, conn.execute(sql).fetchall()

print(find_user("bob"))
print(find_user("x' OR '1'='1"))
```

```text
("SELECT id, name FROM users WHERE name = 'bob'", [(2, 'bob')])
("SELECT id, name FROM users WHERE name = 'x' OR '1'='1'", [(1, 'ann'), (2, 'bob'), (3, 'eve')])
```

Ввод `x' OR '1'='1` превратил условие в `name = 'x' OR '1'='1'` — вернулись **все** строки. Это основа [инъекций](../../../application-security/modules/02-injection/basics.ru.md): данные стали кодом.

## Параметры

Решение — **параметризованный запрос**: текст запроса и значения передаются раздельно, и значение никогда не разбирается как SQL:

```python
import sqlite3
conn = sqlite3.connect(":memory:")
conn.executescript('''
CREATE TABLE users (id INTEGER PRIMARY KEY, name TEXT, role TEXT);
INSERT INTO users VALUES (1,'ann','admin'),(2,'bob','user'),(3,'eve','user');
''')

def find_user(name):
    return conn.execute("SELECT id, name FROM users WHERE name = ?", (name,)).fetchall()   # parameter

print(find_user("bob"))
print(find_user("x' OR '1'='1"))
```

```text
[(2, 'bob')]
[]
```

Та же вредоносная строка теперь просто ищется как имя, и совпадений нет. Параметры — это правило для **всех** значений, даже «доверенных»: экранирование вручную ненадёжно.

Параметр — это **значение**, а не имя таблицы, столбца или направление сортировки. Плейсхолдер в `ORDER BY` сортирует по константе — то есть не сортирует:

```python
import sqlite3
conn = sqlite3.connect(":memory:")
conn.executescript('''
CREATE TABLE users (id INTEGER PRIMARY KEY, name TEXT, role TEXT);
INSERT INTO users VALUES (1,'ann','admin'),(2,'bob','user'),(3,'eve','user');
''')

# a placeholder is a value, not an identifier: this sorts by the constant string 'name'
print(conn.execute("SELECT id, name FROM users ORDER BY ? DESC", ("name",)).fetchall())
```

```text
[(1, 'ann'), (2, 'bob'), (3, 'eve')]
```

Порядок вернулся как у вставки, а не по имени. Если имя столбца приходит извне, выбирайте его из **белого списка**:

```python
import sqlite3
conn = sqlite3.connect(":memory:")
conn.executescript('''
CREATE TABLE users (id INTEGER PRIMARY KEY, name TEXT, role TEXT);
INSERT INTO users VALUES (1,'ann','admin'),(2,'bob','user'),(3,'eve','user');
''')

ALLOWED = {"name": "name", "id": "id"}             # whitelist of identifiers

def list_users(order_by):
    col = ALLOWED[order_by]                        # KeyError for anything else
    return conn.execute(f"SELECT id, name FROM users ORDER BY {col} DESC").fetchall()

print(list_users("name"))
try:
    list_users("name; DROP TABLE users")
except KeyError as e:
    print("rejected:", e)
```

```text
[(3, 'eve'), (2, 'bob'), (1, 'ann')]
rejected: 'name; DROP TABLE users'
```

## Подготовленные запросы (prepared statements)

В PostgreSQL запрос с параметрами можно разобрать один раз и выполнять много раз с разными значениями:

```sql
PREPARE by_id (int) AS SELECT id, v FROM items WHERE id = $1;
EXECUTE by_id(42);
SELECT name, parameter_types FROM pg_prepared_statements;
DEALLOCATE by_id;
```

```text
 id |  v
----+-----
 42 | v42
(1 row)

 name  | parameter_types
-------+-----------------
 by_id | {integer}
(1 row)
```

Драйверы обычно делают то же самое автоматически. Подготовленный запрос действует в рамках соединения, поэтому с пулом соединений его нужно учитывать (см. ниже).

> ⚠️ Проверить: синтаксис плейсхолдеров зависит от драйвера (`?` в sqlite3; `%s` в psycopg; `$1` в Npgsql/`pg` и т. п.), а в некоторых драйверах параметры подставляются на клиенте, а не отправляются на сервер отдельно. Здесь запускался только sqlite3; для остальных драйверов сверяйтесь с их документацией.

## Транзакции в коде

Транзакция должна совпадать с бизнес-операцией. Контекст `with conn:` в sqlite3 фиксирует изменения при успехе и откатывает при исключении:

```python
import sqlite3
conn = sqlite3.connect(":memory:")
conn.execute("CREATE TABLE acc (id INTEGER PRIMARY KEY, balance INT CHECK (balance >= 0))")
conn.execute("INSERT INTO acc VALUES (1, 100), (2, 0)")
conn.commit()

def transfer(src, dst, amount):
    with conn:                                   # commit on success, rollback on exception
        conn.execute("UPDATE acc SET balance = balance - ? WHERE id = ?", (amount, src))
        conn.execute("UPDATE acc SET balance = balance + ? WHERE id = ?", (amount, dst))

transfer(1, 2, 30)
print(conn.execute("SELECT id, balance FROM acc ORDER BY id").fetchall())
try:
    transfer(1, 2, 500)                          # the first UPDATE violates CHECK
except sqlite3.IntegrityError as e:
    print("failed:", e)
print(conn.execute("SELECT id, balance FROM acc ORDER BY id").fetchall())
```

```text
[(1, 70), (2, 30)]
failed: CHECK constraint failed: balance >= 0
[(1, 70), (2, 30)]
```

Перевод 500 нарушил `CHECK` на первом `UPDATE`: исключение откатило транзакцию, и балансы остались как были. Без общей транзакции деньги могли бы «исчезнуть» между двумя `UPDATE`. Правила: транзакции короткие, внутри них нет сетевых вызовов и ожиданий пользователя.

## Идемпотентность

Запрос, который повторится после сбоя (retry), не должен удваивать эффект. Ключ идемпотентности с уникальным ограничением и `ON CONFLICT DO NOTHING`:

```sql
CREATE TABLE payments (idem_key text PRIMARY KEY, amount int NOT NULL);
INSERT INTO payments VALUES ('k-1', 100) ON CONFLICT (idem_key) DO NOTHING;
INSERT INTO payments VALUES ('k-1', 100) ON CONFLICT (idem_key) DO NOTHING;
SELECT * FROM payments;
```

```text
 idem_key | amount
----------+--------
 k-1      |    100
(1 row)
```

Второй `INSERT` с тем же ключом не создал дубль и не вызвал ошибку.

## Ограничения безопасности

- Параметры защищают от инъекций, но не от логических ошибок доступа: проверка прав — отдельная задача.
- Учётная запись приложения должна иметь **минимальные права** (без `DROP`, без прав суперпользователя): даже при ошибке ущерб будет ограничен.
- Не логируйте значения параметров с секретами.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).

## Источники

- [PostgreSQL: PREPARE](https://www.postgresql.org/docs/17/sql-prepare.html)
- [PostgreSQL: plan_cache_mode](https://www.postgresql.org/docs/17/runtime-config-query.html#GUC-PLAN-CACHE-MODE)
- [PostgreSQL: ALTER TABLE (notes on ADD COLUMN)](https://www.postgresql.org/docs/17/sql-altertable.html)
- [PostgreSQL: INSERT ... ON CONFLICT](https://www.postgresql.org/docs/17/sql-insert.html#SQL-ON-CONFLICT)
- [PostgreSQL: Connection settings (max_connections)](https://www.postgresql.org/docs/17/runtime-config-connection.html)
- [Python: sqlite3 — DB-API 2.0 interface](https://docs.python.org/3/library/sqlite3.html)
- [OWASP: SQL Injection Prevention Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/SQL_Injection_Prevention_Cheat_Sheet.html)
- [Use The Index, Luke: Fetching next page (keyset pagination)](https://use-the-index-luke.com/sql/partial-results/fetch-next-page)
