---
title: "06 · Sagas: basics"
lang: en
track: go-microservices
kind: module
doc: basics
slug: 06-sagas
part: 2
tags: [go, microservices, saga, distributed-transactions, compensation]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 06 · Sagas: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [data and the outbox](../05-data-and-outbox/overview.en.md), [sagas without code](../../../microservices/modules/07-sagas-and-consistency/overview.en.md) · **Time:** ~50 min

## What this module is about

The tea is set aside, the money is taken, and there are no couriers. In one database `ROLLBACK` would help, but the warehouse and the bank are foreign systems, and their changes are already committed. By the end of the module the reader can:

- divide a deed into steps and find an undo for each;
- undo in the right order;
- tell a refusal from a failure.

## Model: a journey

You bought a train ticket, booked a hotel, and the excursion was cancelled. Time cannot be turned back, but the booking can be given up and the ticket returned, sometimes with a deduction. Things are returned in the reverse order. And returning a ticket is not "there was no purchase" but a new record at the ticket office.

```mermaid
flowchart LR
  R["set the tea aside"] --> P["take the money"] --> C["call a courier"]
  C -->|refusal| P2["return the money"] --> R2["return the tea"]
```

## Steps and undoing

The [example from the overview](overview.en.md):

- Every step has `Do` and, if needed, `Undo`.
- The third step refused. The second and the first are undone **from the end**: the money is returned before the tea is given to another.
- `context.WithoutCancel`: the customer closed the page, the original context is cancelled, but undoing has to be finished.
- Undoing may fail too. Then the errors add up, and someone else has to finish the job; how is shown in the [advanced theory](advanced.en.md).

The program keeps everything in memory. If it fell in the middle, the tea would stay set aside for ever. This is a lesson about the principle and not a ready solution.

## Undoing is not a rollback

| Step | Undo | What remains |
|---|---|---|
| set the tea aside | return to the shelf | others did not see it for five minutes |
| take the money | return it | two lines in the statement, a fee |
| send a letter | a letter with an apology | the first letter was read |
| ship | a return by courier | time and money |

Hence the rule of order: first the reversible and cheap, then the **pivot** step (after it one cannot refuse), then what is sure to succeed if repeated. The letter "the order is accepted" is at the very end.

## A refusal and a failure

- **A refusal**: "no money", "no couriers". The answer is clear, there is no point in repeating → undo.
- **A failure**: "the bank did not answer". It is unknown whether it took the money. It is too early to undo and impossible to go on → repeat **with the same key** until it is clear.

They are confused most often: a timeout is taken for a refusal and the tea is returned, while the money was taken.

## When to use

| Way | Consistency | Price |
|---|---|---|
| one database, a transaction | full | the services are not separated |
| a two-phase commit | full | everyone waits for the slowest |
| **a saga** | in time | undoing, intermediate states are visible |
| nothing, sorting out by hand | none | complaints |

**Does not fit:** if the steps can be returned to one service. Frequent sagas between two services are a sign of a wrong border.

## Try it yourself

<details>
<summary>Let the first step refuse. What is undone?</summary>


Nothing: there are no done steps.


</details>

<details>
<summary>Let the `Undo` of the money return an error. Is the tea returned?</summary>


Yes: the loop goes on, and the error of undoing is added to the final one.


</details>

## Beginner mistakes

- ❌ A timeout = a refusal → ✅ find out or repeat.
- ❌ Undoing in the forward order → ✅ from the end.
- ❌ A letter to the customer as the first step → ✅ as the last one.
- ❌ The state in memory → ✅ in a database.

## Summary

- Steps go forward, undoing goes back.
- Undoing is a new action with traces of its own.
- A refusal is undone, a failure is repeated.

**Next:** neighbours are slow and fall, and the service has to stand, see [module 07](../07-resilience/overview.en.md).

## Related materials

- [Data and the outbox](../05-data-and-outbox/overview.en.md)
- [Resilience](../07-resilience/overview.en.md)
- [Sagas and consistency](../../../microservices/modules/07-sagas-and-consistency/overview.en.md)
- [Distributed systems](../../../distributed-systems/overview.en.md)

## Sources

- [Saga pattern](https://microservices.io/patterns/data/saga.html)
- [Azure: Saga design pattern](https://learn.microsoft.com/azure/architecture/patterns/saga)
- [context: WithoutCancel](https://pkg.go.dev/context#WithoutCancel)
