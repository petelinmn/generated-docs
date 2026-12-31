---
title: "06 · Loading strategies: advanced"
lang: en
track: sqlalchemy
kind: module
doc: advanced
slug: 06-loading-strategies
part: 2
tags: [sqlalchemy, orm, n-plus-one, selectinload, joinedload]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# 06 · Loading strategies: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1 h

## `contains_eager`, nesting and pages

If a `JOIN` is needed for a filter anyway, `contains_eager` fills the relationship from its rows — with no second join. Nested relationships are given as a chain: `selectinload(Order.lines).selectinload(...)`; `load_only` limits columns.

```python
from sqlalchemy import select
from sqlalchemy.orm import Session, contains_eager, joinedload, load_only, selectinload

from data import Customer, Line, Order, engine, queries

with Session(engine) as session:
    queries.clear()
    statement = (
        select(Order)
        .join(Order.customer)
        .where(Customer.name == "c2")
        .options(contains_eager(Order.customer), selectinload(Order.lines).load_only(Line.product))
    )
    order = session.scalars(statement).one()
    print(order.customer.name, len(order.lines), "queries:", len(queries))

with Session(engine) as session:
    page = select(Order).options(joinedload(Order.lines)).order_by(Order.id).limit(2)
    queries.clear()
    print([(o.id, len(o.lines)) for o in session.scalars(page).unique()])
    print("subquery used:", queries[0].count("SELECT") > 1)
```

```bash
python contains.py
```

```text
c2 2 queries: 2
[(1, 2), (2, 2)]
subquery used: True
```

- The order and the customer came in one query, the lines in a second.
- `joinedload` of a collection together with `limit` makes SQLAlchemy wrap the query in a subquery so that `LIMIT` counts orders rather than join rows. For pages with collections `selectinload` is simpler.

`contains_eager` fills a collection with what the query returned: with a filter on lines, `order.lines` will hold only the matching ones.

## Related materials

- [Relationships](../05-relationships/overview.en.md)
- [QuerySets and N+1 in Django](../../../django/modules/04-querysets/overview.en.md)
- [Loading related data in EF Core](../../../entity-framework-core/modules/07-loading-related-data/overview.en.md)

## Sources

- [contains_eager](https://docs.sqlalchemy.org/en/21/orm/queryguide/relationships.html#routing-explicit-joins-statements-into-eagerly-loaded-collections)
- [Column loading options](https://docs.sqlalchemy.org/en/21/orm/queryguide/columns.html)
- [The zen of joined eager loading](https://docs.sqlalchemy.org/en/21/orm/queryguide/relationships.html#the-zen-of-joined-eager-loading)
