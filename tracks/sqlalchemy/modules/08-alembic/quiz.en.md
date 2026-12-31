---
title: "Quiz: 08 · Alembic migrations"
lang: en
track: sqlalchemy
kind: module
doc: quiz
slug: 08-alembic
part: 2
tags: [sqlalchemy, alembic, migrations, schema-evolution, zero-downtime]
versions: "Alembic 1.20, SQLAlchemy 2.1; Python 3.12+; SQLite, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Quiz: 08 · Alembic migrations

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 How does Alembic know which revisions are already applied?

- A) by file dates
- B) by the table `alembic_version` in the database
- C) by Git commits
- D) it compares the schema with the models

<details>
<summary>Answer</summary>


**B.** The comparison (D) is needed only for a draft. → [Basics](basics.en.md)


</details>

## 2. 🟢 Why did adding a `NOT NULL` column fail?

<details>
<summary>Answer</summary>


The database does not know what to write into old rows. → [Basics](basics.en.md)


</details>

## 3. 🟢 A draft unexpectedly drops a table. A frequent reason?

<details>
<summary>Answer</summary>


The module with the model is not imported in `env.py`. → [Basics](basics.en.md)


</details>

## 4. 🟢 What do you do with an error in a released revision?

<details>
<summary>Answer</summary>


Write the next one and do not edit the old one. → [Basics](basics.en.md)


</details>

## 5. 🟢 What is `alembic check` in CI useful for?

<details>
<summary>Answer</summary>


It fails if a model was changed without a migration. → [Basics](basics.en.md)


</details>

## 6. 🟡 What does autogeneration turn a column rename into?

<details>
<summary>Answer</summary>


A removal and an addition: the data is lost. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 What is `autocommit_block` for?

<details>
<summary>Answer</summary>


`CREATE INDEX CONCURRENTLY` does not work in a transaction. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 Why is the table described again in a revision?

<details>
<summary>Answer</summary>


The model of the application will change, and the revision must always work. → [Advanced](advanced.en.md)


</details>

## 9. 🔴 After a merge of branches `upgrade head` reports several heads. What do you do?

<details>
<summary>Answer</summary>


`alembic merge heads`. → [Expert](expert.en.md)


</details>

## 10. 🔴 Why is a rename in one migration dangerous for an update without downtime?

<details>
<summary>Answer</summary>


Old code still works and uses the previous name. → [Expert](expert.en.md)


</details>
