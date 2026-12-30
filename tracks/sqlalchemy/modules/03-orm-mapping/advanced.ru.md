---
title: "03 · Отображение ORM: продвинутая теория"
lang: ru
track: sqlalchemy
kind: module
doc: advanced
slug: 03-orm-mapping
part: 1
tags: [sqlalchemy, orm, declarative, mapped-column, session]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# 03 · Отображение ORM: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1,5 ч

## Повторно используемые объявления

`Annotated` даёт типу готовую настройку столбца, а **миксин** добавляет столбцы в несколько моделей. Ограничения на несколько столбцов и проверки задают в `__table_args__`.

```python
from datetime import datetime
from typing import Annotated

from sqlalchemy import CheckConstraint, String, UniqueConstraint, create_engine, func
from sqlalchemy.orm import DeclarativeBase, Mapped, Session, mapped_column

intpk = Annotated[int, mapped_column(primary_key=True)]
str50 = Annotated[str, mapped_column(String(50))]


class Base(DeclarativeBase):
    pass


class Timestamped:  # mixin: the column is copied into every subclass
    created: Mapped[datetime] = mapped_column(server_default=func.now())


class Customer(Timestamped, Base):
    __tablename__ = "customer"
    __table_args__ = (UniqueConstraint("email", name="uq_customer_email"),
                      CheckConstraint("bonus >= 0", name="ck_bonus"))

    id: Mapped[intpk]
    email: Mapped[str50]
    bonus: Mapped[int] = mapped_column(default=0)


engine = create_engine("sqlite:///:memory:")
Base.metadata.create_all(engine)

customer = Customer(email="ann@example.com")
print("new object:", customer.bonus, customer.created)
with Session(engine) as session:
    session.add(customer)
    session.flush()
    print("after flush:", customer.bonus, isinstance(customer.created, datetime))
    session.commit()
print([c.name for c in Customer.__table__.columns])
```

```text
new object: None None
after flush: 0 True
['id', 'email', 'bonus', 'created']
```

- `default` применяется при `flush`, а не в конструкторе: у нового объекта `bonus` ещё `None`.
- `server_default` вычисляет база; значение читается после вставки.
- Именованные ограничения нужны миграциям: безымянные трудно изменить.

| Где значение по умолчанию | Когда появляется | Действует при вставке мимо ORM |
|---|---|---|
| `default` | при flush | нет |
| `server_default` | в базе | да |
| `onupdate` | при UPDATE через SQLAlchemy | нет |

## Единые имена ограничений

```python
from sqlalchemy import MetaData


class Base(DeclarativeBase):
    metadata = MetaData(naming_convention={
        "uq": "uq_%(table_name)s_%(column_0_name)s",
        "fk": "fk_%(table_name)s_%(column_0_name)s_%(referred_table_name)s",
        "pk": "pk_%(table_name)s",
    })
```

С соглашением об именах Alembic создаёт и удаляет ограничения предсказуемо.

## Модели как dataclass

`MappedAsDataclass` генерирует `__init__`, `__repr__` и `__eq__`.

```python
from sqlalchemy import create_engine
from sqlalchemy.orm import DeclarativeBase, Mapped, MappedAsDataclass, Session, mapped_column


class Base(MappedAsDataclass, DeclarativeBase):
    pass


class Tea(Base):
    __tablename__ = "tea"

    id: Mapped[int] = mapped_column(primary_key=True, init=False)
    name: Mapped[str]
    price: Mapped[int] = mapped_column(default=100)


print(Tea("Sencha"))
print(Tea("Assam", price=200) == Tea("Assam", price=200))
```

```text
Tea(id=None, name='Sencha', price=100)
True
```

`init=False` убирает ключ из конструктора. Сравнение по значениям удобно в тестах, но объекты с `eq` не хешируются по умолчанию.

## Типичные ошибки

- Миксин с `relationship` или `ForeignKey` обычным атрибутом: нужен `declared_attr`.
- `default=[]` или вызов функции: передают саму функцию (`default=list`).
- Ограничение длины в `String(50)` SQLite не проверяет; PostgreSQL проверяет.

## Связанные материалы

- [01 · Engine и соединения](../01-engine-and-connections/overview.ru.md)
- [02 · Запросы Core](../02-core-queries/overview.ru.md)
- [Модели Django](../../../django/modules/03-models-and-migrations/overview.ru.md)
- [Entity Framework Core](../../../entity-framework-core/overview.ru.md)
- [Базы данных в Python](../../../python/modules/20-databases/overview.ru.md)

## Источники

- [Composing mapped hierarchies with mixins](https://docs.sqlalchemy.org/en/21/orm/declarative_mixins.html)
- [Column INSERT/UPDATE defaults](https://docs.sqlalchemy.org/en/21/core/defaults.html)
- [Declarative Dataclass Mapping](https://docs.sqlalchemy.org/en/21/orm/dataclasses.html)
