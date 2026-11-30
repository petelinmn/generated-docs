---
title: "Quiz: SQLAlchemy"
lang: en
track: postgresql
kind: library
doc: quiz
slug: sqlalchemy
part: 2
tags: [sqlalchemy,orm,python,n-plus-one,unit-of-work]
versions: "SQLAlchemy 2.1.9, psycopg 3.3.9, PostgreSQL 17"
status: verified
updated: 2026-11-30
---

# Quiz: SQLAlchemy

🌐 [Русский](quiz.ru.md) · **English**

> Mark: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does `create_all` do?

- A) Migrates the schema
- B) Creates missing tables
- C) Deletes everything
- D) Seeds data

<details><summary>Answer</summary>

**B.** → [Basics](basics.en.md)

</details>

## 2. 🟢 What does `with s.begin()` do?

- A) Read only
- B) Commits on success, rolls back on error
- C) Always rolls back
- D) Creates an engine

<details><summary>Answer</summary>

**B.** → [Basics](basics.en.md)

</details>

## 3. 🟢 Which URL explicitly names psycopg 3?

- A) `postgresql+asyncpg://`
- B) `postgresql+psycopg://`
- C) `postgresql+psycopg2://`
- D) `pg://`

<details><summary>Answer</summary>

**B.** → [Basics](basics.en.md)

</details>

## 4. 🟡 Three authors, lazy loading of books. How many queries?

- A) 1
- B) 2
- C) 4
- D) 3

<details><summary>Answer</summary>

**C.** One for authors and one for each. → [Advanced](advanced.en.md)

</details>

## 5. 🟡 `joinedload` of a collection without `unique()`

- A) Silent duplicates
- B) `InvalidRequestError`
- C) Empty result
- D) N+1

<details><summary>Answer</summary>

**B.** → [Advanced](advanced.en.md)

</details>

## 6. 🟡 After a `flush` error the next query

- A) Runs
- B) `PendingRollbackError`
- C) Closes the engine
- D) Commits

<details><summary>Answer</summary>

**B.** → [Advanced](advanced.en.md)

</details>

## 7. 🟡 Find the bug

```python
with engine.connect() as c:
    c.execute(insert(Author).values(name="x"))
```

<details><summary>Answer</summary>

No `commit`: the insert is rolled back. Use `engine.begin()`. → [Advanced](advanced.en.md)

</details>

## 8. 🟡 Default of `expire_on_commit`

- A) `True`
- B) `False`
- C) Depends on the database
- D) No such thing

<details><summary>Answer</summary>

**A.** → [Advanced](advanced.en.md)

</details>

## 9. 🔴 `flush` is

- A) A commit
- B) Sending SQL in the open transaction
- C) Clearing a cache without SQL
- D) A rollback

<details><summary>Answer</summary>

**B.** → [Expert](expert.en.md)

</details>

## 10. 🔴 Open question: `delete(Author)` did not remove books as expected. Why?

<details><summary>Key points of a good answer</summary>

- A bulk statement runs no ORM cascades.
- Use `ON DELETE CASCADE` in the database or delete objects through the session.

→ [Expert](expert.en.md)

</details>
