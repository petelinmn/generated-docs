---
title: "Quiz: Databases"
lang: en
track: python
kind: module
doc: quiz
slug: 20-databases
part: 3
tags: [databases,sql,sqlite,sqlalchemy,orm,alembic,migrations,transactions]
versions: "SQLAlchemy 2.1, Alembic 1.20, Python 3.15"
status: draft
updated: 2026-12-04
---

# Quiz: Databases

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 How do you safely put user input into an `sqlite3` query?

- A) `execute("..." % name)`
- B) `execute("... WHERE name = ?", (name,))`
- C) `execute(f"... WHERE name = '{name}'")`
- D) Escape quotes by hand

<details><summary>Answer</summary>

**B.** The parameter is sent separately from the SQL.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What does `with conn:` do for an `sqlite3` connection?

- A) Opens a new connection
- B) Nothing
- C) Commits or rolls back the transaction but does not close the connection
- D) Closes the connection

<details><summary>Answer</summary>

**C.** Closing is `conn.close()`.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 How do you declare a nullable column in SQLAlchemy 2.x?

- A) `name: Mapped[str]`
- B) `name = Column(Nullable)`
- C) `name: str = None`
- D) `name: Mapped[str | None]`

<details><summary>Answer</summary>

**D.** The `Mapped` type sets NULL.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 When do ORM object changes reach the DB?

- A) On the session's `flush`/`commit`
- B) Immediately on assignment
- C) At program exit
- D) Only on `session.add`

<details><summary>Answer</summary>

**A.** Unit of Work.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 How do you get a list of `User` objects in 2.x style?

- A) `select(User).all()`
- B) `session.scalars(select(User)).all()`
- C) `session.query(User).all()` — the only way
- D) `User.objects.all()`

<details><summary>Answer</summary>

**B.** `objects` is Django.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 A loop over 100 users accesses `user.posts`. How many queries with lazy loading?

- A) 2
- B) 100
- C) 101
- D) 1

<details><summary>Answer</summary>

**C.** N+1; `selectinload` gives 2.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Which strategy suits loading a collection?

- A) `raiseload`
- B) `lazyload`
- C) `noload`
- D) `selectinload`

<details><summary>Answer</summary>

**D.** A second query with `IN`.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What do you do with a migration created by `--autogenerate`?

- A) Read and fix it before applying
- B) Apply it to production right away
- C) Delete it
- D) Nothing, it is always correct

<details><summary>Answer</summary>

**A.** Renames look like drops.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 Why does accessing `user.posts` in an `AsyncSession` without eager loading fail?

- A) It does not fail
- B) Lazy loading is implicit I/O outside `await`
- C) Relationships are not supported in async
- D) A `commit` is needed

<details><summary>Answer</summary>

**B.** `selectinload` or `awaitable_attrs`.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 How do you isolate tests if the code calls `commit()`?

- A) Forbid `commit` in the code
- B) There is no way
- C) An outer transaction rolled back and a session with savepoints
- D) Drop tables by hand

<details><summary>Answer</summary>

**C.** `join_transaction_mode="create_savepoint"`.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 Two fetches of the same `User` in one session. `a is b`?

- A) `False`
- B) It depends on the driver
- C) An error
- D) `True` — the identity map

<details><summary>Answer</summary>

**D.** One object per row in a session.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 Why does `user.email` raise `DetachedInstanceError` after the session is closed?

- A) `expire_on_commit=True` marked the attributes stale
- B) The object was deleted from the DB
- C) The connection pool is closed
- D) A wrong type

<details><summary>Answer</summary>

**A.** There is nothing to reload them.
→ [Expert theory](expert.en.md)

</details>

## 13. 🔴 What do you use for "insert or update" in PostgreSQL via SQLAlchemy?

- A) Two queries without a transaction
- B) `postgresql.insert(...).on_conflict_do_update(...)`
- C) Always `session.merge`
- D) `session.upsert`

<details><summary>Answer</summary>

**B.** A dialect construct.
→ [Expert theory](expert.en.md)

</details>
