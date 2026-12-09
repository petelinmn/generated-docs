---
title: "Quiz: transactions and scripting"
lang: en
track: redis
kind: module
doc: quiz
slug: 07-transactions-and-scripting
part: 2
tags: [redis, transactions, watch, lua]
status: draft
updated: 2026-12-09
---

# Quiz: transactions and scripting

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The label shows the question level: 🟢 [basic](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does a command return between `MULTI` and `EXEC`?

- A) Its result
- B) `QUEUED`
- C) `OK`
- D) Nothing

<details><summary>Answer</summary>

**B.** Commands are only queued; their results arrive together as the reply of `EXEC`.
→ [Basic theory](basics.en.md#multi-and-exec)

</details>

## 2. 🟢 One command in a transaction fails at run time (wrong type). What happens to the others?

- A) All are rolled back
- B) The others still run
- C) `EXEC` is retried
- D) The server closes the connection

<details><summary>Answer</summary>

**B.** Redis has no rollback; only the failing command returns an error.
→ [Basic theory](basics.en.md#errors-there-is-no-rollback)

</details>

## 3. 🟢 What does `EXEC` return when a watched key was changed by another client?

- A) The results as usual
- B) `(nil)`
- C) An error `WATCHERROR`
- D) `0`

<details><summary>Answer</summary>

**B.** Nothing is executed; the client should retry.
→ [Basic theory](basics.en.md#watch-optimistic-locking)

</details>

## 4. 🟢 Which statement about a Lua script run with `EVAL` is true?

- A) Other clients' commands may run in the middle
- B) It runs atomically
- C) It can use any Redis key without declaring it
- D) It is rolled back on error

<details><summary>Answer</summary>

**B.** It blocks other commands until it ends. Keys should be declared in `KEYS` (especially for Cluster), and there is no rollback.
→ [Basic theory](basics.en.md#a-first-lua-script)

</details>

## 5. 🟡 Why is a `GET` inside `MULTI` useless for "read, then write based on the value"?

- A) `GET` is not allowed in `MULTI`
- B) It returns `QUEUED`, so the value is unknown until `EXEC`
- C) It locks the key
- D) It always returns `nil`

<details><summary>Answer</summary>

**B.** Use `WATCH` and read before `MULTI`, or a script.
→ [Advanced theory](advanced.en.md#optimistic-locking-with-a-retry-loop)

</details>

## 6. 🟡 What does a script return for `return {1, 2, nil, 4}`?

- A) An array of four elements
- B) An array `1, 2`
- C) An error
- D) `nil`

<details><summary>Answer</summary>

**B.** Conversion of a Lua array stops at the first `nil`.
→ [Advanced theory](advanced.en.md#return-values-and-conversion)

</details>

## 7. 🟡 How do you return `2.5` from a script so that the client gets it?

- A) `return 2.5`
- B) `return tostring(2.5)`
- C) `return {2.5}`
- D) Impossible

<details><summary>Answer</summary>

**B.** A Lua number becomes a truncated integer (`2`); a string keeps the decimals.
→ [Advanced theory](advanced.en.md#return-values-and-conversion)

</details>

## 8. 🟡 What is the difference between `EVAL` and `EVALSHA`?

- A) `EVALSHA` runs a script by its SHA1 digest from the cache and fails with `NOSCRIPT` if absent
- B) `EVALSHA` is read-only
- C) `EVAL` cannot take keys
- D) No difference

<details><summary>Answer</summary>

**A.** The cache is in memory: it is emptied by `SCRIPT FLUSH` and a restart.
→ [Advanced theory](advanced.en.md#evalsha-and-the-script-cache)

</details>

## 9. 🔴 A watched key expires by itself before `EXEC`. Does `EXEC` abort?

- A) Yes, always
- B) No: natural expiry does not invalidate the watch (an explicit `EXPIRE` or write does)
- C) Only for strings
- D) Only in Cluster

<details><summary>Answer</summary>

**B.** In the test, `EXEC` ran after the key had expired, but aborted with `nil` after an explicit `EXPIRE` on a watched key.
→ [Expert theory](expert.en.md#internals)

</details>

## 10. 🔴 A script has run for more than five seconds. What can other clients do?

- A) Everything as usual
- B) They get `BUSY`; only `SCRIPT KILL` and `SHUTDOWN NOSAVE` are accepted
- C) They wait without error forever
- D) The script is killed automatically

<details><summary>Answer</summary>

**B.** After `busy-reply-threshold` the server replies `BUSY`. `SCRIPT KILL` works only for a script that has not written.
→ [Advanced theory](advanced.en.md#a-runaway-script)

</details>
