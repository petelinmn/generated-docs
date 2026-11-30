---
title: "SQLAlchemy: продвинутая теория"
lang: ru
track: postgresql
kind: library
doc: advanced
slug: sqlalchemy
part: 2
tags: [sqlalchemy,orm,python,n-plus-one,unit-of-work]
versions: "SQLAlchemy 2.1.9, psycopg 3.3.9, PostgreSQL 17"
status: verified
updated: 2026-11-30
---

# SQLAlchemy: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Модели и данные — из [базовой теории](basics.ru.md).

## Проблема N+1

Ленивая загрузка (lazy loading) делает запрос на каждый объект. Посчитаем запросы:

```python
queries = []
event.listen(engine, "before_cursor_execute", lambda *args: queries.append(args[2]))

def count(*opts):
    queries.clear()
    with Session(engine) as s:
        authors = s.scalars(select(Author).options(*opts).order_by(Author.name)).unique().all()
        [len(a.books) for a in authors]
    return len(queries)

print("lazy", count())
print("selectin", count(selectinload(Author.books)))
print("joined", count(joinedload(Author.books)))
```

```text
lazy 3
selectin 2
joined 1
```

Ленивая загрузка — 1 + число авторов. `selectinload` делает второй запрос с `IN` и хорош для коллекций; `joinedload` соединяет в один запрос и хорош для связи «многие к одному». Для коллекций с `joinedload` результат нужно пропустить через `unique()`, иначе — `InvalidRequestError`.

## Состояние объектов после commit

По умолчанию `commit` помечает объекты устаревшими (`expire_on_commit=True`): следующее обращение к атрибуту делает запрос. Вне сессии — ошибка:

```python
with Session(engine) as s:
    a = s.scalars(select(Author).where(Author.name == "Ann")).one()
    s.commit()
a.name
```

```text
DetachedInstanceError: Instance <Author at 0x...> is not bound to a Session; attribute refresh operation cannot proceed
```

То же с незагруженной связью после закрытия сессии: `lazy load operation of attribute 'books' cannot proceed`. Решения: загрузить нужное заранее, вернуть из слоя данных простые структуры или `expire_on_commit=False`.

## Ошибка во flush

После неудачного `flush` сессией нельзя пользоваться, пока не сделан `rollback`:

```python
with Session(engine) as s:
    s.add(Author(name="Ann"))
    try:
        s.flush()
    except Exception as e:
        print(type(e).__name__, type(e.orig).__name__)
    try:
        s.execute(text("select 1"))
    except Exception as e:
        print(type(e).__name__)
    s.rollback()
    print(s.execute(text("select :x + 1"), {"x": 1}).scalar())
```

```text
IntegrityError UniqueViolation
PendingRollbackError
2
```

`e.orig` — исходное исключение драйвера.

## Core: соединения и upsert

`engine.connect()` не фиксирует сам; `engine.begin()` фиксирует:

```python
with engine.connect() as c:
    c.execute(insert(Author).values(name="NoCommit"))   # rolled back on exit
with engine.begin() as c:
    c.execute(insert(Author), [{"name": "C1"}, {"name": "C2"}])

from sqlalchemy.dialects.postgresql import insert as pg_insert
with engine.begin() as c:
    c.execute(pg_insert(Author).values(name="Ann").on_conflict_do_nothing(index_elements=["name"]))
```

## Лучшие практики

- Явно выбирайте стратегию загрузки на каждом запросе; в тестах считайте запросы.
- Держите транзакцию короткой.
- Массовые операции — через `insert`/`update` в виде выражений, а не объект за объектом.
- Настраивайте пул под `max_connections`; по умолчанию `pool_size=5`, `max_overflow=10`, ожидание 30 с.

## Частые ошибки

- ❌ Отдавать ORM-объекты за пределы сессии → ✅ загружать или преобразовывать.
- ❌ Склеивать SQL в `text()` → ✅ параметры `:name`.

## Связанные материалы

- [Производительность](../../modules/09-performance-explain/overview.ru.md)
- [Транзакции](../../modules/06-transactions/overview.ru.md)

## Источники

- [Relationship Loading Techniques](https://docs.sqlalchemy.org/en/21/orm/queryguide/relationships.html)
- [Session Basics](https://docs.sqlalchemy.org/en/21/orm/session_basics.html)
