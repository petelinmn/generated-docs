---
title: "11 · Inheritance and custom types: advanced"
lang: en
track: sqlalchemy
kind: module
doc: advanced
slug: 11-inheritance-and-custom-types
part: 3
tags: [sqlalchemy, orm, inheritance, custom-types, hybrid-property, json]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-31
---

# 11 · Inheritance and custom types: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md), [loading strategies](../06-loading-strategies/basics.en.md) · **Time:** ~1 h

## A table per class

```python
from sqlalchemy import ForeignKey, create_engine, event, select
from sqlalchemy.orm import DeclarativeBase, Mapped, Session, mapped_column, selectin_polymorphic


class Base(DeclarativeBase):
    pass


class Payment(Base):
    __tablename__ = "payment"

    id: Mapped[int] = mapped_column(primary_key=True)
    kind: Mapped[str]
    amount: Mapped[int]

    __mapper_args__ = {"polymorphic_on": "kind"}


class Card(Payment):
    __tablename__ = "payment_card"

    id: Mapped[int] = mapped_column(ForeignKey("payment.id"), primary_key=True)
    last4: Mapped[str]  # NOT NULL is possible: the table is its own

    __mapper_args__ = {"polymorphic_identity": "card"}


class Cash(Payment):
    __tablename__ = "payment_cash"

    id: Mapped[int] = mapped_column(ForeignKey("payment.id"), primary_key=True)
    given: Mapped[int]

    __mapper_args__ = {"polymorphic_identity": "cash"}


engine = create_engine("sqlite:///:memory:")
Base.metadata.create_all(engine)
with Session(engine) as session, session.begin():
    session.add_all([Card(amount=10, last4=f"000{n}") for n in range(3)] + [Cash(amount=5, given=10)])

queries = []
event.listen(engine, "before_cursor_execute", lambda c, cur, statement, *args: queries.append(statement))
plain = select(Payment).order_by(Payment.id)
for title, statement in (
    ("lazily", plain),
    ("selectin_polymorphic", plain.options(selectin_polymorphic(Payment, [Card, Cash]))),
):
    queries.clear()
    with Session(engine) as session:
        payments = session.scalars(statement).all()
        details = [p.last4 if isinstance(p, Card) else p.given for p in payments]
    print(f"{title}: {len(queries)} queries, {details}")
```

```text
lazily: 5 queries, ['0000', '0001', '0002', 10]
selectin_polymorphic: 3 queries, ['0000', '0001', '0002', 10]
```

- The fields of a kind are in its own table and may be mandatory.
- A query of the base class reads only `payment`; the fields of a kind are loaded one by one, which is N+1.
- `selectin_polymorphic` reads every child table with one query. Another way is `with_polymorphic`: one query with a `LEFT JOIN` of all tables.

## JSON and composite values

```python
from dataclasses import dataclass

from sqlalchemy import JSON, create_engine
from sqlalchemy.ext.mutable import MutableDict
from sqlalchemy.orm import DeclarativeBase, Mapped, Session, composite, mapped_column


@dataclass(frozen=True)
class Address:
    city: str
    street: str


class Base(DeclarativeBase):
    pass


class Shop(Base):
    __tablename__ = "shop"

    id: Mapped[int] = mapped_column(primary_key=True)
    plain: Mapped[dict] = mapped_column(JSON)
    tracked: Mapped[dict] = mapped_column(MutableDict.as_mutable(JSON))
    address: Mapped[Address] = composite(mapped_column("city"), mapped_column("street"))


engine = create_engine("sqlite:///:memory:")
Base.metadata.create_all(engine)
with Session(engine) as session, session.begin():
    session.add(Shop(plain={}, tracked={}, address=Address("Riga", "Tea street")))
with Session(engine) as session, session.begin():
    shop = session.get(Shop, 1)
    shop.plain["open"] = 9
    shop.tracked["open"] = 9
    shop.address = Address(shop.address.city, "Coffee street")
with Session(engine) as session:
    shop = session.get(Shop, 1)
    print("plain:", shop.plain, "tracked:", shop.tracked)
    print(shop.address, "| columns:", Shop.__table__.columns.keys())
```

```text
plain: {} tracked: {'open': 9}
Address(city='Riga', street='Coffee street') | columns: ['id', 'plain', 'tracked', 'city', 'street']
```

- Plain `JSON` notices only a replacement of the whole dictionary: the change inside was lost silently. `MutableDict` watches the top-level keys, nested dictionaries are not watched.
- `composite` assembles several columns into one immutable object: it is changed as a whole.

## Related materials

- [ORM mapping](../03-orm-mapping/overview.en.md)
- [Loading strategies](../06-loading-strategies/overview.en.md)
- [Advanced modeling in EF Core](../../../entity-framework-core/modules/11-advanced-modeling/overview.en.md)

## Sources

- [Selectin polymorphic loading](https://docs.sqlalchemy.org/en/21/orm/queryguide/inheritance.html)
- [Mutation tracking](https://docs.sqlalchemy.org/en/21/orm/extensions/mutable.html)
- [Composite column types](https://docs.sqlalchemy.org/en/21/orm/composites.html)
