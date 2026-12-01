---
title: "Pagination: scale and alternatives"
lang: en
track: mssql
kind: recipe
doc: expert
slug: pagination
part: 2
tags: [mssql,pagination,keyset-pagination,offset-fetch]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Pagination: scale and alternatives

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Comparison

| | OFFSET | Keyset |
|---|---|---|
| jump to page N | yes | no |
| speed of deep pages | degrades | constant |
| inserts between requests | shift pages | do not shift what was passed |
| complexity | low | higher, especially with changing sort |

## Total count

`COUNT(*)` over a large set is expensive. Options: do not show it, compute separately and cache, show "there is more" by asking for one extra row.

## Gotchas

- A non-unique sort gives unstable pages.
- Changing the sort column's value moves a row between pages.
- Each sort variant wants its own index.
- `NULL` in the key needs its own condition branch.

## Interview questions

**1. Why is a large `OFFSET` slow?**

<details><summary>Answer</summary>

Skipped rows are read.

</details>

**2. What is keyset?**

<details><summary>Answer</summary>

Continuing from the last row's key.

</details>

**3. Why a unique column in the sort?**

<details><summary>Answer</summary>

For an unambiguous order.

</details>

**4. Can you jump to page 57 with keyset?**

<details><summary>Answer</summary>

Not directly.

</details>

**5. Which index is needed?**

<details><summary>Answer</summary>

One matching the sort, preferably covering.

</details>

**6. What about the total count?**

<details><summary>Answer</summary>

Separately, or do not show it.

</details>

**7. Trick: does T-SQL compare tuples?**

<details><summary>Answer</summary>

No.

</details>

**8. How do you know there is a next page?**

<details><summary>Answer</summary>

Ask for one more row.

</details>

**9. Why do pages "drift"?**

<details><summary>Answer</summary>

Inserts and deletes with `OFFSET`.

</details>

**10. Why limit page size?**

<details><summary>Answer</summary>

So a client cannot ask for everything.

</details>

## Cheat sheet

- An unambiguous order.
- Deep pages: keyset.
- An opaque cursor.

## Sources

- [ORDER BY](https://learn.microsoft.com/sql/t-sql/queries/select-order-by-clause-transact-sql?view=sql-server-ver16)

## Related materials

- [Indexes](../../modules/05-indexes/overview.en.md)
