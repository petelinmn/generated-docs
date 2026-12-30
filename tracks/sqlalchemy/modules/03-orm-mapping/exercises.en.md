---
title: "Exercises: 03 · ORM mapping"
lang: en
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

# Exercises: 03 · ORM mapping

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. Customers and orders

**Task:** `Customer` and `Order` models with a relation and an enum status; select the paid order and print the customer's email.

<details>
<summary>Hint</summary>


`Mapped[Status]` maps to an enum automatically.


</details>

<details>
<summary>Solution</summary>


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

## 2. Change time

**Task:** an `Audited` mixin with `created` (filled by the database) and `updated` (changes on update).

<details>
<summary>Hint</summary>


`server_default` and `onupdate`.


</details>

<details>
<summary>Solution</summary>


```python
class Audited:
    created: Mapped[datetime] = mapped_column(server_default=func.now())
    updated: Mapped[datetime | None] = mapped_column(onupdate=func.now())
```


</details>

## 3. A unique pair

**Task:** a `Review` with the constraint "one review per author and product".

<details>
<summary>Hint</summary>


`__table_args__` and `UniqueConstraint`.


</details>

<details>
<summary>Solution</summary>


```python
class Review(Base):
    __tablename__ = "review"
    __table_args__ = (UniqueConstraint("product_id", "author", name="uq_review_product_author"),)

    id: Mapped[int] = mapped_column(primary_key=True)
    product_id: Mapped[int] = mapped_column(ForeignKey("product.id"))
    author: Mapped[str] = mapped_column(String(50))
```


</details>

## 4. A clean domain class

**Task:** map the dataclass `Supplier(name, id)` imperatively without changing the class.

<details>
<summary>Hint</summary>


`registry().map_imperatively`.


</details>

<details>
<summary>Solution</summary>


```python
mapper_registry = registry()
table = Table("supplier", mapper_registry.metadata,
              Column("id", Integer, primary_key=True), Column("name", String))
mapper_registry.map_imperatively(Supplier, table)
```


</details>
