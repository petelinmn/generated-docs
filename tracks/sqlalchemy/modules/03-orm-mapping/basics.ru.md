---
title: "03 · Отображение ORM: базовая теория"
lang: ru
track: sqlalchemy
kind: module
doc: basics
slug: 03-orm-mapping
part: 1
tags: [sqlalchemy, orm, declarative, mapped-column, session]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# 03 · Отображение ORM: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 02](../02-core-queries/basics.ru.md); Python: [ООП](../../../python/modules/05-oop/basics.ru.md), [аннотации типов](../../../python/modules/09-type-hints/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

В [модуле 02](../02-core-queries/basics.ru.md) запрос возвращал строки. Коду магазина удобнее работать с товаром как с объектом: у него есть поля, методы и категория. **ORM** (object-relational mapping) отображает таблицы на классы. К концу модуля читатель умеет:

- описать модели с типами и связью;
- создать объекты и сохранить их;
- найти объекты запросом и по ключу;
- изменить объект и записать изменения.

## Модель: карточки и картотека

**Модель** — класс, чьи атрибуты соответствуют столбцам. Объект — одна карточка, таблица — картотека. **Сессия** (`Session`) — стол, на котором лежат карточки в работе: она помнит, что изменили, и при `commit` переносит изменения в картотеку.

```mermaid
flowchart LR
  P["Product objects"] <--> S["Session"]
  S -->|"INSERT / UPDATE / SELECT"| DB[("database")]
  M["class Product(Base)"] -.->|"describes"| T["table product"]
```

## Описание моделей

`models.py`:

```python
from decimal import Decimal

from sqlalchemy import ForeignKey, Numeric, String
from sqlalchemy.orm import DeclarativeBase, Mapped, mapped_column, relationship


class Base(DeclarativeBase):
    pass


class Category(Base):
    __tablename__ = "category"

    id: Mapped[int] = mapped_column(primary_key=True)
    name: Mapped[str] = mapped_column(String(50), unique=True)
    products: Mapped[list["Product"]] = relationship(back_populates="category")


class Product(Base):
    __tablename__ = "product"

    id: Mapped[int] = mapped_column(primary_key=True)
    category_id: Mapped[int] = mapped_column(ForeignKey("category.id"))
    name: Mapped[str] = mapped_column(String(100))
    price: Mapped[Decimal] = mapped_column(Numeric(8, 2))
    description: Mapped[str | None]
    category: Mapped[Category] = relationship(back_populates="products")

    def __repr__(self) -> str:
        return f"Product({self.id}, {self.name!r})"
```

| Объявление | Столбец |
|---|---|
| `Mapped[int]` + `primary_key=True` | первичный ключ |
| `Mapped[str]` | `NOT NULL` строка |
| `Mapped[str \| None]` | строка, допускающая `NULL` |
| `mapped_column(String(100))` | задаёт длину |
| `relationship(...)` | не столбец: связь между объектами |

`ForeignKey` — это связь в базе, `relationship` — удобный доступ в Python. `back_populates` связывает две стороны: изменение одной отражается в другой.

Какая таблица получится из класса `Product`:

```python
from sqlalchemy.dialects import sqlite
from sqlalchemy.schema import CreateTable

from models import Product

print(str(CreateTable(Product.__table__).compile(dialect=sqlite.dialect())).strip().replace("\t", "    "))
```

```text
CREATE TABLE product (
    id INTEGER NOT NULL, 
    category_id INTEGER NOT NULL, 
    name VARCHAR(100) NOT NULL, 
    price NUMERIC(8, 2) NOT NULL, 
    description VARCHAR, 
    PRIMARY KEY (id), 
    FOREIGN KEY(category_id) REFERENCES category (id)
)
```

## Объекты и сессия

`main.py`:

```python
from decimal import Decimal

from sqlalchemy import create_engine, select
from sqlalchemy.orm import Session

from models import Base, Category, Product

engine = create_engine("sqlite:///:memory:")
Base.metadata.create_all(engine)

green = Category(name="green")
sencha = Product(name="Sencha", price=Decimal("500"))
green.products.append(sencha)
print("before:", sencha.id, sencha.category.name)

with Session(engine) as session:
    session.add(green)  # the product is added through the relationship
    session.commit()
    print("after:", sencha.id, sencha.category_id)

with Session(engine) as session:
    cheap = session.scalars(select(Product).where(Product.price < 600)).all()
    print(cheap, cheap[0].category.name)
    product = session.get(Product, 1)
    print(product is cheap[0], product.price, product.description)
    product.price = Decimal("550")
    session.commit()

with Session(engine) as session:
    print(session.scalar(select(Product.price).where(Product.name == "Sencha")))
```

```text
before: None green
after: 1 1
[Product(1, 'Sencha')] green
True 500.00 None
550.00
```

Разбор:

- До сохранения `id` равен `None`, но связь уже работает: `sencha.category` заполнен через `back_populates`.
- `session.add(green)` добавил и товар: он доступен по связи (каскад).
- `commit()` выполнил два `INSERT` и проставил ключи.
- `scalars(select(Product))` возвращает объекты, а не строки.
- `session.get` нашёл тот же объект, что уже был в сессии: один ключ — один объект.
- Присвоение `price` и `commit()` дали `UPDATE`; отдельного метода `save` нет.

## Когда использовать

**Подходит:** приложения с доменной логикой, где объекты читают, меняют и сохраняют.

**Не подходит:** загрузка миллионов строк или пересчёт всей таблицы: объекты дороже строк.

| Подход | Где живёт сохранение | Пример |
|---|---|---|
| Data Mapper | отдельная сессия | SQLAlchemy |
| Active Record | метод объекта `save()` | [Django ORM](../../../django/modules/03-models-and-migrations/overview.ru.md) |
| Без ORM | SQL в коде | `text()`, Core |

## Попробуйте сами

<details>
<summary>Что выведет `print(product.price)` после `commit()` в той же сессии?</summary>


`550.00`: по умолчанию после `commit` объекты помечаются устаревшими и перечитываются при обращении.


</details>

<details>
<summary>Что будет, если убрать `session.add(green)`?</summary>


Ничего не сохранится: сессия не знает об объектах, `commit` пустой, а `sencha.id` останется `None`.


</details>

## Ошибки новичка

- ❌ `ForeignKey` без `relationship` и ожидание `product.category` → ✅ объявить связь.
- ❌ `Mapped[str]` для необязательного поля → ✅ `Mapped[str | None]`.
- ❌ Деньги в `float` → ✅ `Numeric` и `Decimal`.
- ❌ Одна сессия на всё приложение → ✅ на запрос или задачу.

## Итоги

- Класс описывает таблицу через `Mapped` и `mapped_column`.
- `relationship` даёт доступ к связанным объектам.
- Сессия сохраняет изменения при `commit()`.
- Один объект на один ключ в пределах сессии.

**Дальше:** когда именно сессия пишет в базу и что такое состояния объекта — модуль 04 в [дорожной карте](../../overview.ru.md).

## Связанные материалы

- [01 · Engine и соединения](../01-engine-and-connections/overview.ru.md)
- [02 · Запросы Core](../02-core-queries/overview.ru.md)
- [Модели Django](../../../django/modules/03-models-and-migrations/overview.ru.md)
- [Entity Framework Core](../../../entity-framework-core/overview.ru.md)
- [Базы данных в Python](../../../python/modules/20-databases/overview.ru.md)

## Источники

- [ORM Quick Start](https://docs.sqlalchemy.org/en/21/orm/quickstart.html)
- [Declarative Mapping](https://docs.sqlalchemy.org/en/21/orm/declarative_mapping.html)
- [Mapped column](https://docs.sqlalchemy.org/en/21/orm/declarative_tables.html)
