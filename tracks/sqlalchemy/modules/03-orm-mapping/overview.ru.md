---
title: "03 · Отображение ORM"
lang: ru
track: sqlalchemy
kind: module
doc: overview
slug: 03-orm-mapping
part: 1
levels: [1, 2, 3, 4]
tags: [sqlalchemy, orm, declarative, mapped-column, session]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# 03 · Отображение ORM

🌐 **Русский** · [English](overview.en.md)

> ORM связывает класс с таблицей: объект соответствует строке, а сессия следит за изменениями и записывает их в базу.

## Коротко

Модуль про декларативное отображение SQLAlchemy 2.x: `DeclarativeBase`, аннотации `Mapped`, `mapped_column`, связь двух классов и первые операции через `Session`.

## Ключевые идеи

- Аннотация `Mapped[T]` задаёт тип столбца и его обязательность.
- `Mapped[str | None]` — столбец допускает `NULL`.
- `relationship` связывает объекты, `ForeignKey` — строки.
- Атрибут класса строит выражение, атрибут объекта хранит значение.
- Изменения записываются при `commit()`.

## Минимальный пример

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

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| Доменные объекты со связями | ORM |
| Массовые изменения, отчёты | [Core](../02-core-queries/overview.ru.md) |
| Чужая схема, разовый скрипт | `text()` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `DeclarativeBase`, `Mapped`, `mapped_column`, первые объекты |
| [2. Продвинутая теория](advanced.ru.md) | типы и значения по умолчанию, миксины, ограничения, `Annotated` |
| [3. Экспертная теория](expert.ru.md) | как устроено отображение, императивный стиль, подвохи |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn sqlalchemy 03-orm-mapping level 5` |
| 6. Тесты | пока не создан — `/learn sqlalchemy 03-orm-mapping level 6` |

## Связанные материалы

- [01 · Engine и соединения](../01-engine-and-connections/overview.ru.md)
- [02 · Запросы Core](../02-core-queries/overview.ru.md)
- [Модели Django](../../../django/modules/03-models-and-migrations/overview.ru.md)
- [Entity Framework Core](../../../entity-framework-core/overview.ru.md)
- [Базы данных в Python](../../../python/modules/20-databases/overview.ru.md)
- [08 · Миграции Alembic (SQLAlchemy)](../08-alembic/overview.ru.md)
- [11 · Наследование и свои типы (SQLAlchemy)](../11-inheritance-and-custom-types/overview.ru.md)
