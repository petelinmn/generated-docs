---
title: "Упражнения: 03 · Отображение ORM"
lang: ru
track: sqlalchemy
kind: module
doc: exercises
slug: 03-orm-mapping
part: 1
tags: [sqlalchemy, orm, declarative, mapped-column, session]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# Упражнения: 03 · Отображение ORM

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Клиенты и заказы

**Задача:** модели `Customer` и `Order` со связью и статусом-перечислением; выбрать оплаченный заказ и вывести email клиента.

<details>
<summary>Подсказка</summary>


`Mapped[Status]` отображается на перечисление автоматически.


</details>

<details>
<summary>Решение</summary>


```python
from datetime import datetime
from enum import Enum

from sqlalchemy import ForeignKey, create_engine, func, select
from sqlalchemy.orm import DeclarativeBase, Mapped, Session, mapped_column, relationship


class Base(DeclarativeBase):
    pass


class Status(Enum):
    NEW = "new"
    PAID = "paid"


class Customer(Base):
    __tablename__ = "customer"
    id: Mapped[int] = mapped_column(primary_key=True)
    email: Mapped[str] = mapped_column(unique=True)
    orders: Mapped[list["Order"]] = relationship(back_populates="customer")


class Order(Base):
    __tablename__ = "orders"
    id: Mapped[int] = mapped_column(primary_key=True)
    customer_id: Mapped[int] = mapped_column(ForeignKey("customer.id"))
    status: Mapped[Status] = mapped_column(default=Status.NEW)
    created: Mapped[datetime] = mapped_column(server_default=func.now())
    customer: Mapped[Customer] = relationship(back_populates="orders")


engine = create_engine("sqlite:///:memory:")
Base.metadata.create_all(engine)
with Session(engine) as session:
    session.add(Customer(email="ann@example.com", orders=[Order(), Order(status=Status.PAID)]))
    session.commit()
    paid = session.scalars(select(Order).where(Order.status == Status.PAID)).one()
    print(paid.id, paid.status.value, paid.customer.email)
```

```text
2 paid ann@example.com
```


</details>

## 2. Время изменения

**Задача:** миксин `Audited` с `created` (заполняет база) и `updated` (меняется при обновлении).

<details>
<summary>Подсказка</summary>


`server_default` и `onupdate`.


</details>

<details>
<summary>Решение</summary>


```python
class Audited:
    created: Mapped[datetime] = mapped_column(server_default=func.now())
    updated: Mapped[datetime | None] = mapped_column(onupdate=func.now())
```


</details>

## 3. Уникальная пара

**Задача:** отзыв `Review` с ограничением «один автор — один отзыв на товар».

<details>
<summary>Подсказка</summary>


`__table_args__` и `UniqueConstraint`.


</details>

<details>
<summary>Решение</summary>


```python
class Review(Base):
    __tablename__ = "review"
    __table_args__ = (UniqueConstraint("product_id", "author", name="uq_review_product_author"),)

    id: Mapped[int] = mapped_column(primary_key=True)
    product_id: Mapped[int] = mapped_column(ForeignKey("product.id"))
    author: Mapped[str] = mapped_column(String(50))
```


</details>

## 4. Чистый доменный класс

**Задача:** отобразите dataclass `Supplier(name, id)` императивно, не меняя класс.

<details>
<summary>Подсказка</summary>


`registry().map_imperatively`.


</details>

<details>
<summary>Решение</summary>


```python
mapper_registry = registry()
table = Table("supplier", mapper_registry.metadata,
              Column("id", Integer, primary_key=True), Column("name", String))
mapper_registry.map_imperatively(Supplier, table)
```


</details>
