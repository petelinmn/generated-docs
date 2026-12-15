---
title: "Quiz: transactions and ACID"
lang: en
track: databases-internals
kind: module
doc: quiz
slug: 06-transactions-and-acid
part: 2
tags: [transactions, acid, atomicity, isolation, serializability, snapshot-isolation, write-skew, savepoint, isolation-levels]
status: draft
updated: 2026-12-15
---

# Quiz: transactions and ACID

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. The icon shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What stays in the table after an error in the middle of a PostgreSQL transaction followed by `COMMIT`?

- A) the changes before the error
- B) nothing of the transaction: `COMMIT` acts as `ROLLBACK`
- C) only the last command
- D) depends on the table size

<details><summary>Answer</summary>

**B.** After an error the transaction is aborted; `COMMIT` rolls it back. The other options contradict the verified result: balances 100 and 0. See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does `ROLLBACK TO s1` do?

- A) ends the transaction
- B) rolls back everything
- C) commits the changes up to `s1`
- D) rolls back changes after `s1`, the transaction continues

<details><summary>Answer</summary>

**D.** A savepoint allows rolling back a part. The result in the example: 90 and 10. See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 3. 🟢 When does the check of a `DEFERRABLE INITIALLY DEFERRED` foreign key run?

- A) at `COMMIT`
- B) right after each command
- C) at `BEGIN`
- D) at `VACUUM`

<details><summary>Answer</summary>

**A.** The check is deferred until commit: the child row was inserted before the parent, and the error with `pid = 99` arrived at `COMMIT`. See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What will `READ UNCOMMITTED` in PostgreSQL read if another transaction wrote 999 but did not commit?

- A) 999
- B) an error
- C) the old value 10: it behaves as `READ COMMITTED`
- D) NULL

<details><summary>Answer</summary>

**C.** PostgreSQL shows uncommitted data at no level. See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Schedule `r1(x) r2(x) w1(x) w2(x)`. What will the check show?

- A) serializable as T1, T2
- B) a cycle: lost update, not serializable
- C) serializable as T2, T1
- D) no conflicts

<details><summary>Answer</summary>

**B.** Edges `T1→T2` and `T2→T1` form a cycle. See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What share of the 20 interleavings of two three-operation transactions is conflict-serializable?

- A) all 20
- B) 10
- C) 15
- D) 6

<details><summary>Answer</summary>

**D.** Enumeration showed 6. The database must prevent the other 14. See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What does `xip` mean in the snapshot `xmin:xmax:xip`?

- A) the list of transactions in progress at the snapshot time (their changes are invisible)
- B) a table index
- C) a page number
- D) a commit count

<details><summary>Answer</summary>

**A.** A transaction in `xip` is invisible even if it commits later (at `REPEATABLE READ`). See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Which anomaly is possible at `REPEATABLE READ` in PostgreSQL?

- A) dirty read
- B) non-repeatable read
- C) write skew
- D) none

<details><summary>Answer</summary>

**C.** This is snapshot isolation: write skew is allowed. `SERIALIZABLE` is needed. See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 What to do on `40001`?

- A) ignore it
- B) retry the whole transaction
- C) retry only the last command
- D) lower the isolation level for good

<details><summary>Answer</summary>

**B.** This is a normal serialization failure; the whole transaction must be retried. See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 10. 🔴 Why is snapshot isolation not serializability?

- A) it is too slow
- B) it does not see its own writes
- C) it allows dirty reads
- D) it allows write skew: no write-write conflicts but a read-write cycle

<details><summary>Answer</summary>

**D.** The transactions write different rows but the graph has a cycle. See [expert](expert.en.md).
→ [Expert](expert.en.md)

</details>

## 11. 🔴 What is 2PL?

- A) two phases: only acquiring locks, then only releasing them
- B) two copies of data
- C) two transactions
- D) two logs

<details><summary>Answer</summary>

**A.** 2PL gives serializability but readers and writers wait for each other. See [expert](expert.en.md).
→ [Expert](expert.en.md)

</details>

## 12. 🔴 Why is conflict serializability checked in practice rather than view serializability?

- A) view is stricter
- B) there is no difference
- C) the view check is NP-complete
- D) conflict allows more schedules

<details><summary>Answer</summary>

**C.** The conflict check is a graph in polynomial time, the view check is NP-complete. See [expert](expert.en.md).
→ [Expert](expert.en.md)

</details>
