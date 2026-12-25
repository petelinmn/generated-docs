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
updated: 2026-12-24
---

# SQL в приложениях: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [SELECT](../02-select/basics.ru.md), [изменение данных](../05-data-modification/basics.ru.md), [транзакции](../12-transactions-and-isolation/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

В [модуле 05](../05-data-modification/basics.ru.md) команды вводились вручную в `psql`, а в [модуле 12](../12-transactions-and-isolation/basics.ru.md) транзакции были набором команд. Приложение же собирает запросы из значений, пришедших извне. К концу модуля читатель умеет:

- передавать значения параметрами и понимать, почему конкатенация открывает SQL-инъекцию;
- выбирать имена столбцов из белого списка;
- оформлять транзакции в коде и делать повторяемые операции идемпотентными.

## Модель: шов между кодом и базой

Запрос — это текст на языке SQL, а значения, которые в него попадают, — данные. Опасность возникает, когда данные становятся частью текста: тогда пользователь может изменить смысл запроса. Аналогия — анкета с полями: ответ записывается в поле, и даже если там написано «удалите все записи», это остаётся ответом, а не указанием. **Параметризованный запрос** (parameterized query) работает так же: текст запроса и значения передаются отдельно, и значение никогда не разбирается как SQL. Из этого следуют остальные правила: транзакция совпадает с бизнес-операцией, а повторный запрос после сбоя не должен удваивать эффект (**идемпотентность**).

```mermaid
flowchart LR
  A["application"] -->|"SQL text with ?"| D["driver"]
  A -->|"values"| D
  D --> DB["database: parse, then bind values"]
```

## Подготовка

Клиентские примеры написаны на Python с модулем `sqlite3` из стандартной библиотеки: сервер не нужен, каждый пример выполняется целиком (`py -3 файл.py` или `python3 файл.py`). Серверные примеры (`PREPARE`, `ON CONFLICT`) выполняются в PostgreSQL 17 через `psql`.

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

## Сценарий: слой доступа к данным

Небольшой слой доступа к таблице заказов на `sqlite3`: список идентификаторов в `IN`, постраничный вывод по ключу и идемпотентная оплата. Все значения передаются параметрами; динамически собирается только число заполнителей `?`.

```python
import sqlite3

conn = sqlite3.connect(":memory:")
conn.executescript('''
CREATE TABLE orders (id INTEGER PRIMARY KEY, customer TEXT NOT NULL, amount INTEGER NOT NULL);
CREATE TABLE payments (idem_key TEXT PRIMARY KEY, order_id INTEGER NOT NULL, amount INTEGER NOT NULL);
''')
conn.executemany("INSERT INTO orders (customer, amount) VALUES (?, ?)",
                 [("ann", 10), ("bob", 20), ("ann", 30), ("eve", 40), ("bob", 50)])
conn.commit()

def orders_by_ids(ids):
    marks = ", ".join("?" * len(ids))          # one placeholder per value, never the values themselves
    return conn.execute(f"SELECT id, customer FROM orders WHERE id IN ({marks}) ORDER BY id", ids).fetchall()

def page_after(last_id, size):                 # keyset pagination: no OFFSET to skip
    return conn.execute("SELECT id, customer, amount FROM orders WHERE id > ? ORDER BY id LIMIT ?",
                        (last_id, size)).fetchall()

def pay(key, order_id, amount):
    with conn:                                 # commit on success, rollback on exception
        cur = conn.execute("INSERT INTO payments VALUES (?, ?, ?) ON CONFLICT (idem_key) DO NOTHING",
                           (key, order_id, amount))
        return cur.rowcount                    # 1 = new payment, 0 = a repeat of a known request

print("1.", orders_by_ids([2, 4, 5]))

last, page_no = 0, 1
while True:
    rows = page_after(last, 2)
    if not rows:
        break
    print(f"2. page {page_no}:", rows)
    last, page_no = rows[-1][0], page_no + 1

print("3.", pay("req-77", 2, 20), pay("req-77", 2, 20), pay("req-78", 3, 30))
print("4.", conn.execute("SELECT idem_key, order_id, amount FROM payments ORDER BY idem_key").fetchall())
```

```text
1. [(2, 'bob'), (4, 'eve'), (5, 'bob')]
2. page 1: [(1, 'ann', 10), (2, 'bob', 20)]
2. page 2: [(3, 'ann', 30), (4, 'eve', 40)]
2. page 3: [(5, 'bob', 50)]
3. 1 0 1
4. [('req-77', 2, 20), ('req-78', 3, 30)]
```

### Разбор

- Строка 1: для списка значений строится ровно столько заполнителей, сколько элементов, а сами значения передаются отдельно. Динамический текст запроса состоит только из знаков `?` и поэтому безопасен.
- Строки 2: постраничный вывод по ключу (`WHERE id > ? ... LIMIT ?`) продолжает с последнего показанного идентификатора. Каждая страница читает только свои строки, а `OFFSET` пришлось бы пропускать. Если между запросами добавятся записи, пропусков и повторов не будет.
- Строка 3: первый вызов `pay('req-77', ...)` вернул 1 (платёж создан), повтор того же запроса — 0 (ключ уже есть, `ON CONFLICT DO NOTHING`), новый ключ `req-78` — снова 1. Повтор после сбоя не удвоил платёж.
- Строка 4: в таблице по одной записи на ключ. Счётчик `rowcount` позволяет отличить новый платёж от повтора без отдельного запроса.

## Когда что использовать

| Ситуация | Подходит | Не подходит, лучше |
|---|---|---|
| значение из формы, URL, файла | параметр `?` / `%s` / `$1` | f-строка и конкатенация |
| имя столбца или направление сортировки из запроса | белый список имён | параметр: он подставляет значение, а не идентификатор |
| список значений в `IN` | заполнители по числу элементов | значения, склеенные в текст |
| повторяемый запрос в цикле | подготовленный запрос или `executemany` | новая строка запроса на каждую итерацию |
| несколько связанных изменений | одна транзакция (`with conn:`) | отдельные автокоммиты |
| повтор запроса после сбоя | ключ идемпотентности и `ON CONFLICT DO NOTHING` | «проверить, потом вставить»: гонка |
| длинная операция с внешним вызовом | вызов вне транзакции | сетевой запрос внутри транзакции |

Сравнение с аналогами: Сырой SQL с параметрами даёт полный контроль над запросом, но требует ручного сопоставления строк и объектов. ORM ([Entity Framework Core](../../../entity-framework-core/overview.ru.md), SQLAlchemy) генерирует запросы и параметры сама и убирает целый класс ошибок, но скрывает план выполнения и может породить лишние запросы; в сложных отчётах всё равно пишут SQL вручную. Хранимые процедуры переносят логику на сторону базы. Принципы защиты от инъекций разобраны в треке [безопасности приложений](../../../application-security/modules/02-injection/basics.ru.md), особенности драйверов разных СУБД — в [диалектах](../15-dialects/basics.ru.md).

## Попробуйте сами

1. Почему `ORDER BY ?` с параметром `"name"` не сортирует по столбцу `name`?
2. Что произойдёт с балансами, если второе `UPDATE` в `transfer` завершится ошибкой внутри `with conn:`?
3. Как отличить новый платёж от повторного запроса с тем же ключом?

<details>
<summary>Ответы</summary>

1. Параметр — значение, а не идентификатор: база сортирует по константной строке `'name'`, и порядок остаётся исходным (раздел «Параметры»).
2. Исключение откатит всю транзакцию, включая первое `UPDATE`; балансы останутся прежними (раздел «Транзакции в коде»).
3. По числу изменённых строк (`rowcount`): 1 — платёж создан, 0 — ключ уже был (строка 3 сценария).

</details>

## Итоги

- Значения передаются параметрами, а не склеиваются в текст запроса: так данные не становятся кодом.
- Параметр заменяет значение; имена таблиц и столбцов выбирают из белого списка.
- Транзакция в коде охватывает ровно одну бизнес-операцию и остаётся короткой.
- Операции, которые повторяют после сбоя, делают идемпотентными: уникальный ключ плюс `ON CONFLICT DO NOTHING`.
- Параметры защищают от инъекции, но не заменяют проверку прав; учётная запись приложения получает минимальные привилегии.

**Дальше:** базовая часть трека закончена. Углублённые темы — планы запросов, блокировки, секционирование — в [продвинутом уровне](advanced.ru.md) этого модуля и в [экспертном](expert.ru.md).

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
