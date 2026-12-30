---
title: "03 · Отображение ORM: экспертная теория"
lang: ru
track: sqlalchemy
kind: module
doc: expert
slug: 03-orm-mapping
part: 1
tags: [sqlalchemy, orm, declarative, mapped-column, session]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# 03 · Отображение ORM: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~1 ч

## Что делает декларативный класс

При объявлении класса `DeclarativeBase` разбирает аннотации, строит объект `Table` и **mapper** — описание соответствия атрибутов столбцам. Атрибуты класса заменяются на дескрипторы `InstrumentedAttribute`: на классе они строят SQL, на объекте читают и отслеживают значения.

```python
from sqlalchemy import inspect, select
from sqlalchemy.orm import DeclarativeBase, Mapped, mapped_column


class Base(DeclarativeBase):
    pass


class Tea(Base):
    __tablename__ = "tea"

    id: Mapped[int] = mapped_column(primary_key=True)
    title: Mapped[str] = mapped_column("name")  # attribute title, column name
    note: str = "not a column"


mapper = inspect(Tea)
print([(a.key, a.columns[0].name) for a in mapper.column_attrs])
print(type(Tea.title).__name__, "|", Tea.title == "x")
print(str(select(Tea)).replace("\n", ""))
print(Tea.__table__ is mapper.local_table)
```

```text
[('id', 'id'), ('title', 'name')]
InstrumentedAttribute | tea.name = :name_1
SELECT tea.id, tea.name FROM tea
True
```

- Имя атрибута и столбца могут различаться.
- Атрибут без `Mapped` не отображается.
- `Tea.__table__` — обычный `Table` из Core: модели и Core сочетаются.

## Подвох: обязательность из аннотации

```python
from sqlalchemy.dialects import sqlite
from sqlalchemy.orm import DeclarativeBase, Mapped, mapped_column


class Base(DeclarativeBase):
    pass


class Sample(Base):
    __tablename__ = "sample"

    id: Mapped[int] = mapped_column(primary_key=True)
    a: Mapped[str]
    b: Mapped[str | None]
    c: Mapped[str] = mapped_column(nullable=True)
    d: Mapped[str | None] = mapped_column(nullable=False)


for column in Sample.__table__.columns:
    print(column.name, column.type.compile(sqlite.dialect()), "NULL" if column.nullable else "NOT NULL")
```

```text
id INTEGER NOT NULL
a VARCHAR NOT NULL
b VARCHAR NULL
c VARCHAR NULL
d VARCHAR NOT NULL
```

Явный `nullable` сильнее аннотации: `c` и `d` объявлены противоречиво, и так делать не стоит.

## Подвох: конструктор не вызывается при загрузке

```python
from sqlalchemy import create_engine, event
from sqlalchemy.orm import DeclarativeBase, Mapped, Session, mapped_column, reconstructor


class Base(DeclarativeBase):
    pass


class Order(Base):
    __tablename__ = "orders"

    id: Mapped[int] = mapped_column(primary_key=True)
    total: Mapped[int]

    def __init__(self, total):
        print("__init__")
        self.total = total

    @reconstructor
    def on_load(self):
        print("loaded from the database")


engine = create_engine("sqlite:///:memory:")
Base.metadata.create_all(engine)
with Session(engine) as session:
    session.add(Order(10))
    session.commit()
with Session(engine) as session:
    order = session.get(Order, 1)
    print(order.total)
```

```text
__init__
loaded from the database
10
```

ORM создаёт объект, минуя `__init__`. Инициализацию кешей и непостоянных атрибутов делают в `@reconstructor`.

## Императивное отображение

Класс и таблицу можно описать раздельно: доменный класс тогда не зависит от SQLAlchemy.

```python
from dataclasses import dataclass

from sqlalchemy import Column, Integer, String, Table, create_engine, select
from sqlalchemy.orm import Session, registry

mapper_registry = registry()


@dataclass
class Tea:  # a plain class that knows nothing about the database
    name: str
    id: int | None = None


table = Table("tea", mapper_registry.metadata,
              Column("id", Integer, primary_key=True), Column("name", String))
mapper_registry.map_imperatively(Tea, table)

engine = create_engine("sqlite:///:memory:")
mapper_registry.metadata.create_all(engine)
with Session(engine) as session:
    session.add(Tea("Sencha"))
    session.commit()
    print(session.scalars(select(Tea)).one())
```

```text
Tea(name='Sencha', id=1)
```

## Справочник

| Объект | Назначение |
|---|---|
| `DeclarativeBase` | база декларативных моделей |
| `registry` | реестр отображений, императивный стиль |
| `mapped_column` | столбец |
| `relationship` | связь объектов |
| `column_property` | вычисляемое SQL-выражение как атрибут |
| `deferred` | столбец, загружаемый по обращению |
| `__tablename__`, `__table_args__`, `__mapper_args__` | настройки таблицы и mapper |
| `inspect(obj_or_class)` | состояние объекта или mapper |

`__mapper_args__` задаёт, например, `version_id_col` для оптимистической блокировки и параметры наследования.

## Вопросы с собеседований

<details>
<summary>Data Mapper и Active Record?</summary>


В первом объект не знает о сохранении, этим занимается сессия; во втором объект сохраняет себя сам.


</details>

<details>
<summary>Что такое mapper?</summary>


Объект, связывающий класс с таблицей и атрибуты со столбцами.


</details>

<details>
<summary>Откуда берётся обязательность столбца?</summary>


Из аннотации: `Optional` — `NULL`; явный `nullable` переопределяет.


</details>

<details>
<summary>`default` и `server_default`?</summary>


Первый подставляет Python при flush, второй — база.


</details>

<details>
<summary>Вызывается ли `__init__` при загрузке из базы?</summary>


Нет.


</details>

<details>
<summary>Зачем `back_populates`?</summary>


Чтобы изменение одной стороны связи сразу отражалось на другой в памяти.


</details>

<details>
<summary>Что добавляет `add` кроме самого объекта?</summary>


Связанные объекты по каскаду `save-update`.


</details>

<details>
<summary>Как использовать один класс с Core?</summary>


Через `Model.__table__` или атрибуты в `select`.


</details>

<details>
<summary>Как назвать атрибут иначе, чем столбец?</summary>


Первый аргумент `mapped_column("имя")`.


</details>

<details>
<summary>Когда императивный стиль оправдан?</summary>


Когда доменные классы не должны зависеть от библиотеки доступа к данным.


</details>

## Чек-лист code review

- Аннотации соответствуют обязательности столбцов.
- У строк задана длина там, где её требует база.
- Связи двусторонние через `back_populates`.
- Ограничения именованы.
- Значения по умолчанию, нужные не только этому коду, заданы в базе.

## Связанные материалы

- [01 · Engine и соединения](../01-engine-and-connections/overview.ru.md)
- [02 · Запросы Core](../02-core-queries/overview.ru.md)
- [Модели Django](../../../django/modules/03-models-and-migrations/overview.ru.md)
- [Entity Framework Core](../../../entity-framework-core/overview.ru.md)
- [Базы данных в Python](../../../python/modules/20-databases/overview.ru.md)

## Источники

- [Mapper configuration](https://docs.sqlalchemy.org/en/21/orm/mapping_styles.html)
- [Constructors and Object Initialization](https://docs.sqlalchemy.org/en/21/orm/constructors.html)
- [Mapping API](https://docs.sqlalchemy.org/en/21/orm/mapping_api.html)
