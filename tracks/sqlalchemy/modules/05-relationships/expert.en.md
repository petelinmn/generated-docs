---
title: "05 · Relationships: expert"
lang: en
track: sqlalchemy
kind: module
doc: expert
slug: 05-relationships
part: 1
tags: [sqlalchemy, orm, relationship, many-to-many, cascade]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# 05 · Relationships: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~45 min

## ORM cascades

| Value | What is passed to child objects |
|---|---|
| `save-update` | `add` (default) |
| `merge` | `merge` (default) |
| `delete` | `delete` |
| `delete-orphan` | deletion of one detached from the parent |
| `refresh-expire`, `expunge` | `refresh`/`expire`, `expunge` |
| `all` | everything except `delete-orphan` |

## `lazy` values

| Value | Behaviour |
|---|---|
| `select` | a query on first access (default) |
| `selectin`, `joined` | load at once |
| `raise` | an error on lazy access |
| `write_only` | the collection is never read whole, only added to and queried |
| `dynamic` | a legacy option; use `write_only` instead |

## Gotchas

- Several foreign keys to one table need `foreign_keys=` in the relationship.
- A `secondary` table should not also be mapped as a class and changed both ways: you get conflicting writes.
- `delete-orphan` on the "many-to-one" side needs `single_parent=True` and is usually a design mistake.
- Changing `line.order_id` does not update `line.order` until the object expires.
- An already loaded collection does not learn about rows added by an `insert` query.

## Interview questions

<details>
<summary>How does `ForeignKey` differ from `relationship`?</summary>


A constraint in the database and an object attribute.


</details>

<details>
<summary>What does `back_populates` do?</summary>


Synchronises the two sides of a relationship.


</details>

<details>
<summary>`delete` and `delete-orphan`?</summary>


Deletion with the parent; deletion also on detaching.


</details>

<details>
<summary>How is many-to-many stored?</summary>


Through a junction table.


</details>

<details>
<summary>When is an association object needed?</summary>


When the link has fields of its own.


</details>

<details>
<summary>An ORM cascade and `ondelete`?</summary>


Run by the session; run by the database.


</details>

<details>
<summary>What is `passive_deletes`?</summary>


Do not load a collection just to delete it.


</details>

<details>
<summary>What does `remote_side` mean?</summary>


The direction of a relationship of a model with itself.


</details>

<details>
<summary>Why `any()` and not `join`?</summary>


`EXISTS` does not multiply rows.


</details>

<details>
<summary>What to do with a huge collection?</summary>


`write_only` or a separate query.


</details>

## Code review checklist

- A two-sided relationship has `back_populates`.
- A delete cascade goes only from the whole to the part.
- Large collections are not loaded whole.
- `ondelete` and the ORM cascade do not contradict each other.
- SQLite tests enable foreign key checks.

## Related materials

- [The session](../04-session/overview.en.md)
- [Loading strategies](../06-loading-strategies/overview.en.md)
- [JOIN](../../../sql/modules/03-joins/overview.en.md)

## Sources

- [Relationship API](https://docs.sqlalchemy.org/en/21/orm/relationship_api.html)
- [Working with large collections](https://docs.sqlalchemy.org/en/21/orm/large_collections.html)
- [Configuring how relationship joins](https://docs.sqlalchemy.org/en/21/orm/join_conditions.html)
