---
title: "Schema design: expert"
lang: en
track: sql
kind: module
doc: expert
slug: 13-schema-design
part: 3
tags: [schema-design, normalization, denormalization, surrogate-key, many-to-many, soft-delete, temporal-data, jsonb, multi-tenancy, foreign-key]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Schema design: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**Normal forms as a tool.** 1NF — atomic values; 2NF — no partial dependence on part of a composite key; 3NF — no dependence of non-key attributes on each other; BCNF — every dependency is determined by a key. In practice a schema is brought to 3NF and denormalized selectively after measuring queries.

**Cost of foreign keys.** Every insert/update of a child checks the parent exists (a unique index lookup), every parent delete looks for children (an index on the child column is needed). The price is small compared to the price of corrupted data.

**Keys and indexes.** Key size affects the size of all indexes and foreign keys. Random `uuid` (v4) scatters inserts over the B-tree, ordered keys (sequential, time-based) insert at the "right edge" of the tree. A junction table's composite primary key already gives an index by the leftmost prefix; for the reverse direction add an index `(course_id, student_id)`.

**Partitioning.** Declarative partitioning splits a large table by range, list or hash. The partition key must be part of any unique key. It serves data management (dropping old partitions) and sometimes speed (partition pruning).

**jsonb.** Stored in a parsed binary form, supports GIN indexes (`jsonb_ops`, `jsonb_path_ops`), but the planner has poor statistics on keys inside a value: estimates on `attrs->>'color'` are worse than on an ordinary column.

**Schema evolution.** Migrations should be reversible and safe under load: add columns with `NULL`/a constant default, constraints via `NOT VALID` + `VALIDATE`, indexes `CONCURRENTLY` ([module 06](../06-ddl-and-constraints/expert.en.md)).

## Reference

| Task | Solution |
|---|---|
| 1:N | a foreign key on the "many" side + an index |
| M:N | a junction table, composite PK |
| 1:1 | a foreign key with `UNIQUE` (or a shared PK) |
| Value history | a separate table with a period (`daterange` + `EXCLUDE`) |
| Soft deletion | `deleted_at` + a partial unique index |
| Hierarchy | adjacency list + recursive CTE, `ltree`, closure table |
| Value lookup | a table + FK (or `CHECK`, `ENUM`) |
| Sparse attributes | `jsonb` + GIN |
| Tenant isolation | `tenant_id` in keys and composite FKs |
| Mutually exclusive columns | `CHECK (num_nonnulls(a, b) = 1)` |
| A huge table | declarative partitioning |

## Gotchas

### Gotcha 1. Duplication and an update anomaly

After updating one row Ann has two emails (verified).

### Gotcha 2. Price from the reference table

The total of order 1 drifted from 27.00 to 32.00 after a product price change (verified); copy the price into the line item.

### Gotcha 3. `UNIQUE` and soft deletion

A plain `UNIQUE (email)` does not let you re-create a deleted user; a partial index `WHERE deleted_at IS NULL` is needed (verified).

### Gotcha 4. Overlapping periods

Without `EXCLUDE` two prices on one date are possible; with it the second insert is rejected (verified).

### Gotcha 5. `jsonb` without checks

An array `[1,2]` instead of an object would pass without `CHECK`; a missing key is `NULL` (verified).

### Gotcha 6. Cross-tenant references

A plain FK on `project_id` would let a task of tenant 1 reference a project of tenant 2; the composite FK forbade it (verified).

## Code review checklist

- [ ] Each fact is stored once; repeating groups are moved to tables.
- [ ] Primary and foreign keys exist; foreign keys are indexed.
- [ ] Natural unique attributes are protected by `UNIQUE`.
- [ ] Historical values (prices, addresses) are copied into the fact, not taken from the reference.
- [ ] Domain rules are expressed with `CHECK`/`EXCLUDE`/FK, not only code.
- [ ] Denormalization and `jsonb` are justified by measurements and documented.
- [ ] Names are uniform; constraints and indexes are named explicitly.

## Interview questions

**1. What is an update anomaly?**

<details><summary>Answer</summary>

The same value is stored in several rows; not all were updated — the data contradicts itself.

</details>

**2. (Trick) (Trick) Must you always normalize to the maximum?**

<details><summary>Answer</summary>

No: historical snapshots (price in an order) and reporting aggregates are deliberate denormalization.

</details>

**3. How to model many-to-many?**

<details><summary>Answer</summary>

A junction table with foreign keys to both sides and a composite primary key.

</details>

**4. Surrogate or natural key?**

<details><summary>Answer</summary>

A surrogate is stable and compact, but the natural attribute is still protected by `UNIQUE`.

</details>

**5. (Trick) (Trick) Why does `UNIQUE (email)` get in the way of soft deletion?**

<details><summary>Answer</summary>

The deleted row stays and holds the email; a partial index `WHERE deleted_at IS NULL` is needed.

</details>

**6. How to forbid overlapping periods?**

<details><summary>Answer</summary>

`EXCLUDE USING gist (key WITH =, period WITH &&)` (with `btree_gist`).

</details>

**7. When is `jsonb` appropriate?**

<details><summary>Answer</summary>

For sparse and variable attributes; main, frequently filtered data belongs in columns.

</details>

**8. (Trick) (Trick) Why does a composite foreign key with `tenant_id` protect tenants?**

<details><summary>Answer</summary>

A reference must match both `tenant_id` and `id`; a reference to a foreign project is impossible (verified).

</details>

**9. What is wrong with EAV?**

<details><summary>Answer</summary>

Types and constraints are lost, queries are clumsy and slow.

</details>

**10. A lookup table or `ENUM`?**

<details><summary>Answer</summary>

A table is more flexible (adding/removing/metadata as rows); `ENUM` is more compact but changing values is harder.

</details>

**11. (Trick) (Trick) Is an index on `product_id` needed in `order_items(order_id, product_id)`?**

<details><summary>Answer</summary>

Yes for lookup by product: the primary key covers only the leftmost prefix `order_id`.

</details>

## Cheat sheet

```text
1 fact = 1 place   M:N = junction + composite PK
price snapshot in the line   UNIQUE on the natural key
soft delete = partial UNIQUE   periods = EXCLUDE
jsonb for the rare   tenant_id in a composite FK
```

## Related materials

- [Basics](basics.en.md), [advanced](advanced.en.md)

## Sources

- [PostgreSQL: Data Definition](https://www.postgresql.org/docs/17/ddl.html)
- [PostgreSQL: Range Types](https://www.postgresql.org/docs/17/rangetypes.html)
- [PostgreSQL: JSON Types](https://www.postgresql.org/docs/17/datatype-json.html)
- [PostgreSQL: ltree](https://www.postgresql.org/docs/17/ltree.html)
- [PostgreSQL: Partial Indexes](https://www.postgresql.org/docs/17/indexes-partial.html)
