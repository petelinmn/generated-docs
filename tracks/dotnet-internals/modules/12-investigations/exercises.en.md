---
title: "Exercises: 12 · Investigations"
lang: en
track: dotnet-internals
kind: module
doc: exercises
slug: 12-investigations
part: 3
tags: [dotnet, clr, diagnostics, performance, incident-response]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# Exercises: 12 · Investigations

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. Make a diagnosis

**Task:** name the kind of trouble and the next command.

| | 12:00 | 12:10 | 12:20 |
|---|---|---|---|
| processor, cores of 4 | 0.8 | 1.9 | 3.8 |
| heap after a collection, MB | 300 | 900 | 1,900 |
| collection pauses | 1% | 9% | 41% |
| pool queue | 0 | 0 | 12 |

<details>
<summary>Hint</summary>


What grew first and what is a consequence?


</details>

<details>
<summary>Solution</summary>

A memory leak. The heap grows without stopping, the collector works more and more often and takes the processor; the queue is the last consequence. The high processor load is a false trail here.

Next: `dotnet-gcdump` twice with a minute between, compare the growth by types; then a dump and `gcroot` of one of the objects. Until the fix, restart servers one by one.

</details>

## 2. Read stacks

**Task:** two snapshots 10 seconds apart show the same. What happened?

```text
Thread 11: Monitor.Enter ← Stock.Reserve ← Orders.Create
Thread 12: Monitor.Enter ← Stock.Reserve ← Orders.Create
   … 60 more of the same
Thread 37: Socket.Receive ← SqlCommand.ExecuteReader ← Stock.Reserve ← Orders.Create
```

<details>
<summary>Hint</summary>


Who holds the lock and what does it wait for itself?


</details>

<details>
<summary>Solution</summary>

Thread 37 entered the `lock` inside `Stock.Reserve` and waits for an answer of the database. The others wait for it. One slow command stopped all orders.

The fix: do not go to the database under a `lock`. Decrease the stock with one command `UPDATE … WHERE left >= @count`; the database provides consistency. Plus a command timeout. Why the query is slow is a separate question, now to the database.

</details>

## 3. A note for the person on duty

**Task:** make a one-page note for someone on duty for the first time.

<details>
<summary>Hint</summary>


The person is tired, there is little time: commands must be copyable.


</details>

<details>
<summary>Solution</summary>

1. **Do customers suffer?** If there was a release in the last hour, roll it back.
2. One server or all? If one, take it out of the load, do not switch it off.
3. Write down the time it began and the sign.
4. `dotnet-counters collect …` for 10 seconds, save the file.
5. The processor is high → a trace of 15 seconds. Low → stacks twice. Memory → a snapshot twice.
6. A dump if there is space. The folder is closed to outsiders.
7. Restart. Make sure by the response time that it became better.
8. If it did not in 15 minutes, call the next person on the list.

The note is checked on a training accident once a quarter.

</details>
