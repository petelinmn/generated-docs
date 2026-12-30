---
title: "02 · Запросы Core: экспертная теория"
lang: ru
track: sqlalchemy
kind: module
doc: expert
slug: 02-core-queries
part: 1
tags: [sqlalchemy, sql-expression-language, select, join, core]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# 02 · Запросы Core: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~1 ч

## Компиляция в SQL

Объект запроса превращается в строку компилятором диалекта.

```python
from sqlalchemy import Column, Integer, MetaData, String, Table, select
from sqlalchemy.dialects import mssql, mysql, postgresql, sqlite

t = Table("product", MetaData(), Column("id", Integer), Column("name", String))
query = select(t.c.name).where(t.c.id == 7).limit(3)

for module in (sqlite, postgresql, mysql, mssql):
    print(module.__name__.split(".")[-1], "|", str(query.compile(dialect=module.dialect())).replace("\n", ""))
print(query.compile().params)
print(str(query.compile(compile_kwargs={"literal_binds": True})).replace("\n", ""))
```

```text
sqlite | SELECT product.name FROM product WHERE product.id = ? LIMIT ? OFFSET ?
postgresql | SELECT product.name FROM product WHERE product.id = %(id_1)s::INTEGER  LIMIT %(param_1)s::INTEGER
mysql | SELECT product.name FROM product WHERE product.id = %s  LIMIT %s
mssql | SELECT TOP __[POSTCOMPILE_param_1] product.name FROM product WHERE product.id = :id_1
{'id_1': 7, 'param_1': 3}
SELECT product.name FROM product WHERE product.id = 7 LIMIT 3
```

Различаются стиль параметров и синтаксис ограничения. `literal_binds` вставляет значения в текст и годится только для отладки: выполнять такую строку нельзя. Результат компиляции кешируется по структуре запроса, поэтому значения на кеш не влияют.

## Подвох: выражения — не булевы значения

```python
from sqlalchemy import Column, Integer, MetaData, String, Table, select

t = Table("product", MetaData(), Column("id", Integer), Column("name", String), Column("price", Integer))


def show(query):
    print(str(query).split("WHERE")[-1].replace("\n", " ").strip() if "WHERE" in str(query) else "(no WHERE)")


show(select(t).where(t.c.price > 1, t.c.price < 5))
show(select(t).where((t.c.price > 1) & (t.c.price < 5)))
show(select(t).where(t.c.name == None))  # noqa: E711
show(select(t).where(t.c.name.is_not(None)))
show(select(t).where(t.c.id.in_([])))
show(select(t).filter_by(name="x", price=1))
try:
    bool(t.c.price > 1)
except TypeError as error:
    print("TypeError:", error)
try:
    if t.c.price > 1 and t.c.price < 5:
        pass
except TypeError:
    print("TypeError: 'and' cannot combine SQL expressions")
```

```text
product.price > :price_1 AND product.price < :price_2
product.price > :price_1 AND product.price < :price_2
product.name IS NULL
product.name IS NOT NULL
product.id IN (__[POSTCOMPILE_id_1])
product.name = :name_1 AND product.price = :price_1
TypeError: Boolean value of this clause is not defined
TypeError: 'and' cannot combine SQL expressions
```

- Несколько аргументов `where` и `&` дают одно и то же.
- `== None` превращается в `IS NULL`.
- Пустой `IN` компилируется в заведомо ложное условие.
- `and` требует `bool` от выражения и падает.

## Подвох: без WHERE и без JOIN

```python
from sqlalchemy import Column, Integer, MetaData, String, Table, create_engine, insert, select, update

metadata = MetaData()
t = Table("item", metadata, Column("id", Integer, primary_key=True), Column("name", String))
engine = create_engine("sqlite:///:memory:")
metadata.create_all(engine)

with engine.begin() as conn:
    result = conn.execute(insert(t).values(name="a"))
    print(result.inserted_primary_key)
    conn.execute(insert(t), [{"name": "b"}, {"name": "c"}])
    print("rows touched without WHERE:", conn.execute(update(t).values(name="x")).rowcount)

    a, b = t.alias(), t.alias()
    print(len(conn.execute(select(a.c.id, b.c.id)).all()), "rows from two tables without a join condition")
```

```text
(1,)
rows touched without WHERE: 3
9 rows from two tables without a join condition
```

Ни `UPDATE` без условия, ни декартово произведение не считаются ошибкой. SQLAlchemy предупреждает о произведении (`SAWarning`), но выполняет запрос.

## Отражение существующей схемы

Описание таблицы можно прочитать из базы.

```python
from sqlalchemy import MetaData, Table, create_engine, select, text

engine = create_engine("sqlite:///:memory:")
with engine.begin() as conn:
    conn.execute(text("CREATE TABLE legacy (code TEXT PRIMARY KEY, total INTEGER)"))
    conn.execute(text("INSERT INTO legacy VALUES ('A', 10)"))

legacy = Table("legacy", MetaData(), autoload_with=engine)
print([(c.name, str(c.type), c.primary_key) for c in legacy.columns])
with engine.connect() as conn:
    print(conn.execute(select(legacy)).all())
```

```text
[('code', 'TEXT', True), ('total', 'INTEGER', False)]
[('A', 10)]
```

Отражение удобно для скриптов над чужой базой. В приложении схему описывают явно: так она проверяется и версионируется.

## Справочник

| Функция | Назначение |
|---|---|
| `select`, `insert`, `update`, `delete` | операторы |
| `and_`, `or_`, `not_` | логика |
| `func.имя(...)` | любая SQL-функция |
| `case`, `cast`, `literal`, `literal_column` | выражения |
| `union`, `union_all`, `intersect`, `except_` | операции над множествами |
| `distinct`, `limit`, `offset` | методы запроса |
| `bindparam` | именованный параметр |
| `type_coerce` | тип на стороне Python |

`literal_column` и `text` вставляют строку в SQL как есть: пользовательские данные туда не передают.

## Вопросы с собеседований

<details>
<summary>Core и ORM: в чём разница?</summary>


Core работает с таблицами и строками, ORM — с объектами, отслеживая изменения. ORM построен на Core.


</details>

<details>
<summary>Почему `column == value` не возвращает `bool`?</summary>


Оператор перегружен и создаёт узел выражения SQL.


</details>

<details>
<summary>Как получить текст запроса?</summary>


`str(query)` или `query.compile(dialect=…)`.


</details>

<details>
<summary>Защищает ли Core от инъекций?</summary>


Значения — да. Строки в `text` и `literal_column` — нет.


</details>

<details>
<summary>Что делает `create_all`?</summary>


Создаёт отсутствующие таблицы, не изменяя существующие.


</details>

<details>
<summary>`where` и `having`?</summary>


Первый фильтрует строки до группировки, второй — группы.


</details>

<details>
<summary>Как вставить строку и получить `id`?</summary>


`result.inserted_primary_key` или `returning`.


</details>

<details>
<summary>Что такое связанный параметр?</summary>


Значение, передаваемое отдельно от текста запроса.


</details>

<details>
<summary>Как избежать N обращений при вставке N строк?</summary>


Передать список словарей одним `execute`.


</details>

<details>
<summary>Что такое CTE и зачем?</summary>


Именованный подзапрос `WITH`: читаемость, повторное использование, рекурсия.


</details>

## Чек-лист code review

- `update` и `delete` имеют `where` или явно объяснены.
- Нет `and`, `or` между выражениями.
- Пользовательские данные не попадают в `text` и `literal_column`.
- Пустой фильтр и отсутствующий различаются.
- Списки вставляются одним вызовом.

## Связанные материалы

- [01 · Engine и соединения](../01-engine-and-connections/overview.ru.md)
- [Трек SQL](../../../sql/overview.ru.md)
- [pandas](../../../pandas/overview.ru.md)

## Источники

- [SQL Statements and Expressions API](https://docs.sqlalchemy.org/en/21/core/expression_api.html)
- [FAQ: rendering SQL with bound parameters](https://docs.sqlalchemy.org/en/21/faq/sqlexpressions.html)
- [Reflecting Database Objects](https://docs.sqlalchemy.org/en/21/core/reflection.html)
