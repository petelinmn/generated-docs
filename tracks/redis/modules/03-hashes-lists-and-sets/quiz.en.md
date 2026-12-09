---
title: "Quiz: hashes, lists and sets"
lang: en
track: redis
kind: module
doc: quiz
slug: 03-hashes-lists-and-sets
part: 1
tags: [redis, hash, list, set, queue]
status: draft
updated: 2026-12-09
---

# Quiz: hashes, lists and sets

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The label shows the question level: 🟢 [basic](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 `HSET user:1 age 31 email a@x.io` when `age` exists and `email` does not. What is the reply?

- A) `2`
- B) `1`
- C) `OK`
- D) `0`

<details><summary>Answer</summary>

**B.** `HSET` returns the number of **new** fields. `age` was updated (not counted), `email` was created.
→ [Basic theory](basics.en.md#hashes)

</details>

## 2. 🟢 After `RPUSH q a b c` and `LPUSH q z`, what does `LRANGE q 0 -1` return?

- A) `a b c z`
- B) `z a b c`
- C) `c b a z`
- D) `z c b a`

<details><summary>Answer</summary>

**B.** `LPUSH` adds to the head, `RPUSH` to the tail; `-1` means the last element, so the whole list is returned.
→ [Basic theory](basics.en.md#lists)

</details>

## 3. 🟢 Which combination makes a first-in-first-out queue?

- A) `LPUSH` + `LPOP`
- B) `RPUSH` + `LPOP`
- C) `SADD` + `SPOP`
- D) `HSET` + `HDEL`

<details><summary>Answer</summary>

**B.** Push at one end, pop at the other. A is a stack, C returns a random member, D is not a queue.
→ [Basic theory](basics.en.md#lists)

</details>

## 4. 🟢 Given `a = {1,2,3,4}` and `b = {3,4,5}`, what is `SDIFF a b`?

- A) `3 4`
- B) `5`
- C) `1 2`
- D) `1 2 5`

<details><summary>Answer</summary>

**C.** The members of `a` that are not in `b`. `SDIFF b a` would give `5`.
→ [Basic theory](basics.en.md#sets)

</details>

## 5. 🟡 Why is `LPOP` risky for a job queue, and what is the usual fix?

- A) It is slow; use `LRANGE`
- B) A job popped by a worker that then crashes is lost; move it with `LMOVE` to a processing list
- C) It blocks the server; use `BLPOP`
- D) It returns jobs in the wrong order; use `LPUSH`

<details><summary>Answer</summary>

**B.** After `LPOP` the job exists only in the worker's memory. `LMOVE` keeps a copy in a processing list until the worker removes it. C is wrong: `BLPOP` blocks the client, not the server, and does not fix the loss.
→ [Advanced theory](advanced.en.md#reliable-queue-with-lmove)

</details>

## 6. 🟡 A hash field has a TTL. You overwrite the field with `HSET`. What happens to the TTL?

- A) It is kept
- B) It is reset to the key's TTL
- C) It is cleared
- D) An error is returned

<details><summary>Answer</summary>

**C.** Overwriting a field with `HSET` removes its TTL (`HTTL` then returns `-1`). To write a value and keep or set a lifetime, use `HSETEX`.
→ [Advanced theory](advanced.en.md#hash-fields-with-their-own-lifetime)

</details>

## 7. 🟡 Which statements about `SINTERCARD 2 a b LIMIT 100` are true? Choose all.

- A) It returns the number of common members
- B) It returns the common members
- C) It can stop counting once the limit is reached
- D) It writes the result to a new key

<details><summary>Answer</summary>

**A, C.** It returns only the size, and `LIMIT` caps the work. B is `SINTER`, D is `SINTERSTORE`.
→ [Advanced theory](advanced.en.md#set-algebra-for-real-tasks)

</details>

## 8. 🟡 Which tasks suit a hash better than a JSON string?

- A) Updating one field of a profile many times a second
- B) Caching a whole API response that is read as one unit
- C) Giving a one-time code in the object its own expiry
- D) Storing a deeply nested document

<details><summary>Answer</summary>

**A, C.** Fields update atomically and can have their own TTL. B fits a string, D fits a string or the JSON type, since hash values are flat strings.
→ [Advanced theory](advanced.en.md#choosing-between-a-hash-and-a-json-string)

</details>

## 9. 🔴 You run `RPUSH t a`, `EXPIRE t 100`, pop all the elements, and then `RPUSH t c`. What does `TTL t` return?

- A) `100`
- B) `-2`
- C) `-1`
- D) `0`

<details><summary>Answer</summary>

**C.** The empty list was deleted together with its TTL, and the new push created a key with no expiration.
→ [Expert theory](expert.en.md#3-an-empty-collection-vanishes-together-with-its-ttl)

</details>

## 10. 🔴 A hash with 600 fields is reduced to 10 fields. What does `OBJECT ENCODING` show, and what about a list that shrank in the same way?

- A) `listpack` for both
- B) `hashtable` for the hash, `listpack` for the list
- C) `hashtable` for both
- D) `listpack` for the hash, `quicklist` for the list

<details><summary>Answer</summary>

**B.** Hashes and sets do not convert back to the compact form after shrinking; lists do (a 200-element `quicklist` trimmed to 3 became `listpack`).
→ [Expert theory](expert.en.md#internals)

</details>
