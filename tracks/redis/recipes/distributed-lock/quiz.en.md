---
title: "Quiz: a distributed lock on Redis"
lang: en
track: redis
kind: recipe
doc: quiz
slug: distributed-lock
part: 2
tags: [distributed-lock, redis, fencing-token]
status: draft
updated: 2026-12-09
---

# Quiz: a distributed lock on Redis

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first. The mark: 🟢 [basic](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 How do you acquire a lock correctly?

- A) `SETNX key v`, then `EXPIRE key 3`
- B) `SET key token NX PX 3000`
- C) `GET key`, then `SET key token`
- D) `INCR key`

<details><summary>Answer</summary>

**B.** One command: the condition and the lifetime together. In A a failure between the commands leaves the lock without a lifetime; C is a race.
→ [Basic theory](basics.en.md#acquiring-the-lock)

</details>

## 2. 🟢 What does `SET lock x NX PX 3000` return if the lock is busy?

- A) `OK`
- B) `nil`
- C) An error
- D) `0`

<details><summary>Answer</summary>

**B.** In the Python client — `None`.
→ [Basic theory](basics.en.md#acquiring-the-lock)

</details>

## 3. 🟢 What does `DELEX lock IFEQ token` do?

- A) Always deletes the key
- B) Deletes only if the value equals the token
- C) Extends the lifetime
- D) Reads the value

<details><summary>Answer</summary>

**B.** The result `1` — deleted, `0` — not (someone else's token or no key).
→ [Basic theory](basics.en.md#safe-release)

</details>

## 4. 🟢 Why is a plain `DEL` dangerous for release?

- A) It is slow
- B) After the lease expires it deletes the new owner's lock
- C) It requires administrator rights
- D) It does not work on keys with a lifetime

<details><summary>Answer</summary>

**B.** In the experiment B's lock disappeared after a "blind" `DEL` from A.
→ [Basic theory](basics.en.md#why-not-a-plain-del)

</details>

## 5. 🟡 How do you renew the lease of your own lock?

- A) `EXPIRE key 5`
- B) `SET key token IFEQ token PX 5000`
- C) `DEL` and `SET NX` again
- D) You cannot

<details><summary>Answer</summary>

**B.** The `IFEQ` condition will not let you renew someone else's lock (`None`). Option A would renew someone else's lock too.
→ [Advanced theory](advanced.en.md#renewing-the-lease)

</details>

## 6. 🟡 What did the experiment with 8 threads and a counter show?

- A) A lock is not needed
- B) The total is 160 and no violations: no lost updates
- C) The total is less than 160
- D) A deadlock

<details><summary>Answer</summary>

**B.** 8 × 20 = 160.
→ [Advanced theory](advanced.en.md#mutual-exclusion)

</details>

## 7. 🟡 Owner A hung longer than the lease, B got the lock. What does the token do on A's release?

- A) It protects nothing
- B) A's release returns 0 and leaves B's lock alone
- C) B's lock is deleted
- D) The server crashes

<details><summary>Answer</summary>

**B.** But the token does not stop A from writing stale data to the resource — for that you need a fencing token.
→ [Advanced theory](advanced.en.md#lease-expiry)

</details>

## 8. 🟡 What is a fencing token for?

- A) For encryption
- B) So the resource rejects writes with an old token
- C) To renew the lease
- D) For sorting

<details><summary>Answer</summary>

**B.** In the example the write with token 1 after token 2 is rejected.
→ [Advanced theory](advanced.en.md#fencing-tokens)

</details>

## 9. 🔴 What does a lock on a single Redis give when the master fails?

- A) A guarantee that the lock survives
- B) No guarantee: replication is asynchronous, the lock may not have reached the replica
- C) Automatic renewal
- D) Nothing changes

<details><summary>Answer</summary>

**B.** The conclusion follows from asynchronous replication; the failure scenario was not reproduced (see the ⚠️ block).
→ [Expert theory](expert.en.md#replication-is-asynchronous)

</details>

## 10. 🔴 What does `SET k v NX IFEQ v` return?

- A) `OK`
- B) `nil`
- C) `ERR syntax error`
- D) `0`

<details><summary>Answer</summary>

**C.** The `NX` and `IFEQ` conditions are not allowed together.
→ [Expert theory](expert.en.md#8-the-nx-and-ifeq-conditions-do-not-combine)

</details>
