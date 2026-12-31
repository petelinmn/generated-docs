---
title: "10 · The data access layer: expert"
lang: en
track: go-databases
kind: module
doc: expert
slug: 10-design
part: 3
tags: [go, repository-pattern, transactions, outbox, clean-architecture]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 10 · The data access layer: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~1 h

## How to pass a transaction

| Way | For | Against |
|---|---|---|
| a function `InTx(ctx, func(Store))` | visible in types, cannot be forgotten | nesting |
| a transaction inside `context` | signatures do not change | a hidden link: if not put there, the query silently goes past |
| `store.WithTx(tx)` (sqlc) | simple | a driver type gets out |
| a unit of work with accumulation | one save at the end | in Go you have to write it yourself |

## A long operation

External services are not called inside a transaction: rows are locked, the connection is busy, and someone else's call cannot be undone. A payment is split: the order "waits for payment" → `COMMIT` → a call to the bank with an idempotency key → a second transaction with the result. Several services are connected by a [saga](../../../microservices/overview.en.md).

## Repeating an operation

With `SERIALIZABLE` or a deadlock the operation is repeated as a whole. `InTx` is a convenient place, but then the function may run twice: it must not send letters or change outer variables.

## When a layer is extra

- A store method repeats an sqlc query one to one, and a service repeats the store method.
- An interface has one implementation, and there is no fake in tests.
- There are no rules: a form is saved into a table.

Adding a border later is easy: Go does not require declaring that a type implements an interface.

## Gotchas

- Return a structure, accept an interface: `New` returns `*DB`.
- A `nil` pointer in an interface is not equal to `nil`: return `error(nil)` explicitly.
- A generic `Repository[T]` with `Get/List/Save` does not express "take if there is enough".
- An error of `COMMIT` is an error of the operation too: `BeginFunc` returns it, do not lose it.
- Pass time and random numbers as parameters: otherwise a rule cannot be checked.

## Interview questions

<details>
<summary>Where do you declare an interface?</summary>


At the consumer, with the methods it needs.


</details>

<details>
<summary>Who controls a transaction?</summary>


The operation (a service) and not a separate store method.


</details>

<details>
<summary>Why translate errors?</summary>


So that rules and handlers do not depend on the driver.


</details>

<details>
<summary>What is a transactional outbox?</summary>


A message saved in one transaction with the data and sent later.


</details>

<details>
<summary>What is bad about a transaction in `context`?</summary>


The dependency is not visible in types, it is easy to lose.


</details>

<details>
<summary>Is a repository needed on top of sqlc?</summary>


If there are rules and fakes in tests; for simple reading, no.


</details>

<details>
<summary>Why must the bank not be called inside a transaction?</summary>


Long locks and the impossibility of undoing an external call.


</details>

<details>
<summary>How do you not overwrite someone else's change?</summary>


A version column in the condition of `UPDATE`.


</details>

<details>
<summary>How do you check a rollback?</summary>


On a real database; a fake does not show it.


</details>

<details>
<summary>How do you pass a sort order safely?</summary>


By choosing from a list of allowed columns.


</details>

## Code review checklist

- The package with rules does not import the driver.
- All steps of an operation go through the passed `Store`.
- There are no network calls inside a transaction.
- Driver errors are translated.
- A layer is justified by rules or tests.

## Related materials

- [Transactions](../04-transactions/overview.en.md)
- [sqlc](../05-sqlc/overview.en.md)
- [Repositories in Rust](../../../rust-databases/modules/07-repositories/overview.en.md)
- [Software design](../../../software-design/overview.en.md)

## Sources

- [Organizing database access in Go](https://www.alexedwards.net/blog/organising-database-access)
- [Go: Organizing a module](https://go.dev/doc/modules/layout)
