---
title: "12 · Concurrency: advanced"
lang: en
track: sqlalchemy
kind: module
doc: advanced
slug: 12-concurrency
part: 3
tags: [sqlalchemy, concurrency, locking, isolation-levels, optimistic-locking, transactions]
versions: "SQLAlchemy 2.1, psycopg 3.3; Python 3.12+; PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 12 · Concurrency: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1.5 h

## SERIALIZABLE and a retry

The stall's rule: at least five packs must remain in the shop in total. The sellers change **different** rows, so a row lock does not help, and neither breaks the rule separately:

```python
import random
import time
from threading import Barrier

from sqlalchemy import func, select
from sqlalchemy.exc import OperationalError
from sqlalchemy.orm import Session

from db import Stock, engine, prepare, run_together

serializable = engine.execution_options(isolation_level="SERIALIZABLE")
barrier = Barrier(2)


def retry(function, attempts=5):
    for attempt in range(attempts):
        try:
            with Session(serializable) as session, session.begin():
                return function(session, attempt)
        except OperationalError as error:
            if error.orig.sqlstate not in ("40001", "40P01"):  # serialization failure, deadlock
                raise
            print("again after", error.orig.sqlstate)
            time.sleep(random.uniform(0, 0.05) * 2**attempt)
    raise RuntimeError("too many attempts")


def take(tea):
    def step(session, attempt):
        total = session.scalar(select(func.sum(Stock.count)))
        if attempt == 0:
            barrier.wait()  # both transactions have seen the total
        if total < 6:  # the rule: at least 5 packs must remain in the shop
            print(tea, "is refused, total", total)
            return
        session.get(Stock, tea).count -= 1

    retry(step)


prepare(Sencha=3, Assam=3)
run_together(take, "Sencha", "Assam")
with Session(engine) as session:
    print("total:", session.scalar(select(func.sum(Stock.count))))
```

```bash
python serial.py
```

```text
again after 40001
Sencha is refused, total 5
total: 5
```

- At the `SERIALIZABLE` level PostgreSQL noticed that the two transactions cannot be lined up one after another and cancelled one with the code `40001`.
- The **whole** transaction is repeated together with the read: at the second read the total is different, and the sale is refused.
- The pause grows and is random, so that the rivals do not collide again.

Letters must not be sent and money must not be charged inside a repeated function: it may run several times.

## A queue of jobs

```python
import time

from sqlalchemy import select
from sqlalchemy.orm import Mapped, Session, mapped_column

from db import Base, engine, prepare, run_together


class Job(Base):
    __tablename__ = "job"

    id: Mapped[int] = mapped_column(primary_key=True)
    done_by: Mapped[str | None]


def worker(name):
    while True:
        with Session(engine) as session, session.begin():
            job = session.scalar(
                select(Job).where(Job.done_by.is_(None)).order_by(Job.id).limit(1).with_for_update(skip_locked=True)
            )
            if job is None:
                return
            time.sleep(0.05)  # the work; the row is locked all this time
            job.done_by = name


prepare()
with Session(engine) as session, session.begin():
    session.add_all(Job(id=n) for n in range(1, 13))
started = time.perf_counter()
run_together(worker, "a", "b", "c", "d")
spent = time.perf_counter() - started
with Session(engine) as session:
    names = session.scalars(select(Job.done_by)).all()
print(f"{len(names)} jobs of 0.05 s by {len(set(names))} workers in {spent:.1f} s, none twice:", None not in names)
```

```bash
python jobs.py
```

```text
12 jobs of 0.05 s by 4 workers in 0.3 s, none twice: True
```

`skip_locked` skips rows taken by others: four workers took different jobs, nobody waited. If a worker crashes, the transaction is rolled back and the job returns to the queue.

## Related materials

- [The session](../04-session/overview.en.md)
- [Testing](../10-testing/overview.en.md)
- [PostgreSQL transactions](../../../postgresql/modules/06-transactions/overview.en.md)
- [MVCC and VACUUM](../../../postgresql/modules/06a-mvcc-and-vacuum/overview.en.md)
- [Concurrency in EF Core](../../../entity-framework-core/modules/09-concurrency/overview.en.md)

## Sources

- [Setting transaction isolation levels](https://docs.sqlalchemy.org/en/21/orm/session_transaction.html#setting-transaction-isolation-levels-dbapi-autocommit)
- [PostgreSQL: serializable isolation level](https://www.postgresql.org/docs/17/transaction-iso.html#XACT-SERIALIZABLE)
