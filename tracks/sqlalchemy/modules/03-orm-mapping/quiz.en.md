---
title: "Quiz: 03 · ORM mapping"
lang: en
track: sqlalchemy
kind: module
doc: quiz
slug: 03-orm-mapping
part: 1
tags: [sqlalchemy, orm, declarative, mapped-column, session]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# Quiz: 03 · ORM mapping

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `Mapped[str | None]` set?

- A) an optional function argument
- B) a string column that allows `NULL`
- C) a relation
- D) an index

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 What declares a relation in the database itself?

- A) `relationship`
- B) `ForeignKey`
- C) `back_populates`
- D) `Mapped`

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 When does a new object get an `id`?

- A) in the constructor
- B) after writing to the database (flush or commit)
- C) on `add`
- D) never

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 4. 🟢 How to save a change of an object in a session?

- A) `product.save()`
- B) `session.commit()`
- C) `session.update(product)`
- D) `engine.commit()`

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟡 `mapped_column(default=0)`, right after `Customer()` the attribute is:

- A) `0`
- B) `None`
- C) an error
- D) undefined

<details>
<summary>Answer</summary>


**B.** The value is filled at flush. → [Advanced](advanced.en.md)


</details>

## 6. 🟡 Which default applies to an insert by raw SQL?

- A) `default`
- B) `server_default`
- C) `onupdate`
- D) any

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 What does a mixin with a column do?

- A) creates a separate table
- B) adds the column to every subclass model
- C) relates tables
- D) indexes

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 8. 🔴 `Tea.title == "x"` on the class returns:

<details>
<summary>Answer</summary>


An SQL expression (`tea.name = :name_1`), not a `bool`. → [Expert](expert.en.md)


</details>

## 9. 🔴 Is `__init__` called when an object is loaded from the database?

<details>
<summary>Answer</summary>


No; `@reconstructor` exists for that. → [Expert](expert.en.md)


</details>

## 10. 🔴 `Mapped[str | None] = mapped_column(nullable=False)` gives:

- A) `NULL`
- B) `NOT NULL`
- C) an error
- D) depends on the DBMS

<details>
<summary>Answer</summary>


**B.** The explicit argument is stronger than the annotation. → [Expert](expert.en.md)


</details>
