---
title: "01 · Engine и соединения: базовая теория"
lang: ru
track: sqlalchemy
kind: module
doc: basics
slug: 01-engine-and-connections
part: 1
tags: [sqlalchemy, engine, connection, transactions, sql-injection]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# 01 · Engine и соединения: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** Python: [исключения и контекстные менеджеры](../../../python/modules/06-exceptions-and-context-managers/basics.ru.md); [SQL](../../../sql/overview.ru.md): таблицы, `SELECT`, `INSERT`, транзакции · **Время:** ~1,5 ч

## О чём этот модуль

«Лавке чая» нужна база товаров. Между программой на Python и базой стоит **драйвер** — библиотека, говорящая по протоколу конкретной СУБД. У разных драйверов свои способы передавать параметры и свои ошибки. **SQLAlchemy** даёт над ними единый интерфейс. К концу модуля читатель умеет:

- подключаться к базе;
- выполнять запросы с параметрами и читать строки;
- управлять транзакцией;
- не допускать SQL-инъекций.

## Модель: диспетчерская и такси

**Engine** — объект, представляющий базу в программе: адрес, **диалект** (особенности конкретной СУБД) и **пул** соединений. Открыть соединение дорого, поэтому пул держит их готовыми и выдаёт по очереди, как диспетчерская — машины. **Соединение** (connection) берут на время работы и возвращают. **Транзакция** — группа изменений, которая применяется целиком или не применяется вовсе.

```mermaid
flowchart LR
  A["application"] --> E["Engine"]
  E --> P["pool"] --> C["Connection"]
  C --> D["dialect + driver"] --> DB[("database")]
```

## Подготовка

```bash
python -m venv venv
source venv/bin/activate          # Windows PowerShell: venv\Scripts\Activate.ps1
python -m pip install "sqlalchemy==2.1.*"
```

SQLite входит в Python, поэтому для опытов сервер не нужен.

## Адрес базы

Строка подключения имеет вид `dialect+driver://user:password@host:port/database`.

| База | Пример |
|---|---|
| SQLite в памяти | `sqlite:///:memory:` |
| SQLite в файле | `sqlite:///shop.db` |
| PostgreSQL, psycopg 3 | `postgresql+psycopg://user:secret@localhost:5432/shop` |

Пароль не пишут в коде: адрес берут из переменной окружения.

## Первый запрос

```python
from sqlalchemy import create_engine, text

engine = create_engine("sqlite:///:memory:")

with engine.begin() as conn:  # commits on success, rolls back on error
    conn.execute(text("CREATE TABLE product (id INTEGER PRIMARY KEY, name TEXT, price INTEGER)"))
    conn.execute(text("INSERT INTO product (name, price) VALUES (:name, :price)"),
                 [{"name": "Sencha", "price": 500}, {"name": "Assam", "price": 400}])

with engine.connect() as conn:
    result = conn.execute(text("SELECT id, name, price FROM product WHERE price < :limit"),
                          {"limit": 450})
    for row in result:
        print(row.id, row.name, row.price)
```

```text
2 Assam 400
```

Разбор:

- `text()` оборачивает SQL; `:name` и `:price` — **параметры**.
- Список словарей выполняет один оператор несколько раз.
- `engine.begin()` открыл транзакцию и зафиксировал её в конце блока.
- Строка результата даёт доступ по именам столбцов.

## Транзакции

Заказ списывает два товара. Если второго не хватает, первый тоже не должен списаться.

```python
from sqlalchemy import create_engine, text

engine = create_engine("sqlite:///:memory:")
with engine.begin() as conn:
    conn.execute(text("CREATE TABLE stock (name TEXT PRIMARY KEY, qty INTEGER CHECK (qty >= 0))"))
    conn.execute(text("INSERT INTO stock VALUES ('Sencha', 5), ('Assam', 1)"))

take = text("UPDATE stock SET qty = qty - :n WHERE name = :name")
try:
    with engine.begin() as conn:
        conn.execute(take, {"name": "Sencha", "n": 2})
        conn.execute(take, {"name": "Assam", "n": 2})  # violates the CHECK
except Exception as error:
    print(type(error).__name__)

with engine.connect() as conn:
    print(conn.execute(text("SELECT * FROM stock ORDER BY name")).all())
    conn.execute(take, {"name": "Sencha", "n": 1})
    # leaving the block without commit()
with engine.connect() as conn:
    print(conn.execute(text("SELECT qty FROM stock WHERE name = 'Sencha'")).scalar_one())
    conn.execute(take, {"name": "Sencha", "n": 1})
    conn.commit()
    print(conn.execute(text("SELECT qty FROM stock WHERE name = 'Sencha'")).scalar_one())
```

```text
IntegrityError
[('Assam', 1), ('Sencha', 5)]
5
4
```

- Первый блок: нарушение `CHECK` отменило оба изменения.
- `connect()` без `commit()`: изменение пропало при выходе из блока.
- После `commit()` остаток уменьшился.

## Параметры и инъекция

```python
from sqlalchemy import create_engine, text

engine = create_engine("sqlite:///:memory:")
with engine.begin() as conn:
    conn.execute(text("CREATE TABLE customer (name TEXT)"))
    conn.execute(text("INSERT INTO customer VALUES ('Ann'), ('Bob')"))

evil = "x' OR '1'='1"
with engine.connect() as conn:
    unsafe = conn.execute(text(f"SELECT name FROM customer WHERE name = '{evil}'")).all()
    safe = conn.execute(text("SELECT name FROM customer WHERE name = :name"), {"name": evil}).all()
print("f-string:", unsafe)
print("parameter:", safe)
```

```text
f-string: [('Ann',), ('Bob',)]
parameter: []
```

Подставленная в строку кавычка изменила сам запрос, и он вернул всех покупателей. Параметр передаётся отдельно от текста SQL и всегда остаётся значением. Правило не имеет исключений для пользовательских данных.

## Когда использовать

**Подходит:** готовый SQL, отчёты, служебные скрипты, код, которому не нужны объекты.

**Не подходит:** динамически собираемые фильтры — их удобнее строить выражениями Core.

| Средство | Плюс | Минус |
|---|---|---|
| драйвер (`sqlite3`, psycopg) | без зависимостей | свой на каждую СУБД |
| SQLAlchemy `text()` | единый интерфейс, пул | SQL пишется вручную |
| SQLAlchemy Core и ORM | запросы из объектов Python | больше изучать |

## Попробуйте сами

<details>
<summary>Что выведет пример транзакций, если убрать последний `conn.commit()`?</summary>


Последняя строка всё равно будет `4`: чтение идёт в той же транзакции. Но после выхода из блока изменение откатится, и новое соединение увидит `5`.


</details>

<details>
<summary>Можно ли параметром передать имя таблицы?</summary>


Нет. Параметры подставляют только значения. Имя таблицы выбирают из заранее известного списка.


</details>

## Ошибки новичка

- ❌ f-строка в SQL → ✅ параметры.
- ❌ Забытый `commit()` → ✅ `engine.begin()`.
- ❌ Новый `create_engine` на каждый запрос → ✅ один на приложение.
- ❌ Соединение без `with` → ✅ контекстный менеджер, иначе пул исчерпается.

## Итоги

- Engine — один на приложение, соединения берут из пула.
- `begin()` — транзакция с автоматической фиксацией, `connect()` — с ручной.
- Параметры отделяют данные от SQL.

**Дальше:** писать SQL строками неудобно, когда фильтры собираются на ходу. [Модуль 02](../02-core-queries/overview.ru.md) строит запросы выражениями.

## Связанные материалы

- [Трек SQL](../../../sql/overview.ru.md)
- [Базы данных в Python](../../../python/modules/20-databases/overview.ru.md)
- [Entity Framework Core](../../../entity-framework-core/overview.ru.md)
- [Модели Django](../../../django/modules/03-models-and-migrations/overview.ru.md)
- [Безопасность приложений](../../../application-security/overview.ru.md)

## Источники

- [Establishing Connectivity](https://docs.sqlalchemy.org/en/21/tutorial/engine.html)
- [Working with Transactions](https://docs.sqlalchemy.org/en/21/tutorial/dbapi_transactions.html)
- [Database URLs](https://docs.sqlalchemy.org/en/21/core/engines.html#database-urls)
