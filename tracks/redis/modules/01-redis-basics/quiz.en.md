---
title: "Quiz: Redis basics"
lang: en
track: redis
kind: module
doc: quiz
slug: 01-redis-basics
part: 1
tags: [redis, expiration, atomicity, keyspace, security]
status: draft
updated: 2026-12-09
---

# Quiz: Redis basics

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The label shows the question level: 🟢 [basic](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does `GET missing` return for a key that does not exist?

- A) An error
- B) An empty string
- C) `(nil)`
- D) `0`

<details><summary>Answer</summary>

**C.** A missing key is `(nil)`. It is not an error, and it differs from an empty string, which is a real value.
→ [Basic theory](basics.en.md#strings-set-and-get)

</details>

## 2. 🟢 What does `TTL counter` return for an existing key that has no expiration?

- A) `0`
- B) `-1`
- C) `-2`
- D) `(nil)`

<details><summary>Answer</summary>

**B.** `-1` means the key exists without a time limit; `-2` means the key does not exist.
→ [Basic theory](basics.en.md#expiration)

</details>

## 3. 🟢 A key holds a list. What does `GET jobs` do?

- A) Returns the first element
- B) Returns all elements
- C) Fails with `WRONGTYPE`
- D) Returns `(nil)`

<details><summary>Answer</summary>

**C.** Commands are type-specific; `GET` works only with strings. For a list use `LRANGE`, `LPOP` and similar.
→ [Basic theory](basics.en.md#data-types)

</details>

## 4. 🟢 Which statements about the Redis data model are true? Choose all.

- A) A key points to one value of one type
- B) A value can be a list, a hash or a set
- C) A key can point to a string and a list at the same time
- D) Keys are binary-safe strings

<details><summary>Answer</summary>

**A, B, D.** A key has exactly one value, and its type is one of the data types. C is wrong: one key, one type.
→ [Basic theory](basics.en.md#data-types)

</details>

## 5. 🟡 Two clients run `GET stock` and then `SET stock` with the value minus one. What can go wrong?

- A) Nothing: Redis queues them
- B) Both read 5 and both write 4, losing an update
- C) Redis rejects the second `SET`
- D) The key is deleted

<details><summary>Answer</summary>

**B.** Each command is atomic but the pair is not. Use `DECR`, a transaction with `WATCH`, or a script.
→ [Advanced theory](advanced.en.md#the-single-thread-model)

</details>

## 6. 🟡 What does this print?

```text
> SET t v EX 100
> SET t v2
> TTL t
```

- A) `100`
- B) `99`
- C) `-1`
- D) `-2`

<details><summary>Answer</summary>

**C.** A plain `SET` removes the time to live. Use `KEEPTTL` or a new `EX` to keep the limit.
→ [Advanced theory](advanced.en.md#expiration-pitfalls)

</details>

## 7. 🟡 Why is `KEYS *` dangerous on a production server?

- A) It returns keys in random order
- B) It walks every key in one command and blocks the single thread
- C) It deletes expired keys
- D) It requires a password

<details><summary>Answer</summary>

**B.** One long command stalls all clients. Use `SCAN` (or `redis-cli --scan`).
→ [Advanced theory](advanced.en.md#the-single-thread-model)

</details>

## 8. 🟡 `maxmemory` is `0` and `maxmemory-policy` is `noeviction` (the defaults). What happens as a cache fills RAM?

- A) The oldest keys are evicted
- B) Redis never uses more than half of RAM
- C) There is no Redis limit; the operating system may eventually run out of memory
- D) Writes fail immediately

<details><summary>Answer</summary>

**C.** `maxmemory 0` means no limit. `noeviction` applies once a limit is set: writes then return errors instead of evicting keys. Configure both for a cache (module 05).
→ [Advanced theory](advanced.en.md#best-practices)

</details>

## 9. 🔴 What happens here?

```text
> SET nt v
> EXPIRE nt 50 GT
```

- A) The key gets a TTL of 50
- B) The reply is `0`: no TTL is set
- C) An error
- D) The key is deleted

<details><summary>Answer</summary>

**B.** A key without expiration counts as infinitely long-lived, so `GT` ("only if later") never sets a time. `LT` would set it.
→ [Expert theory](expert.en.md#3-gt-and-lt-on-a-key-without-ttl)

</details>

## 10. 🔴 What is the difference between `DEL` and `UNLINK`?

- A) `UNLINK` also deletes the TTL
- B) `DEL` frees memory synchronously; `UNLINK` frees it in a background thread
- C) `UNLINK` only works on lists
- D) There is none

<details><summary>Answer</summary>

**B.** Both remove the key immediately. `DEL` frees a big value in the main thread, which can stall; `UNLINK` hands that work to a background thread.
→ [Expert theory](expert.en.md#keyspace-commands)

</details>

## 11. 🔴 After `RENAME b a`, where `a` had a TTL of 100 and `b` had none, what is `TTL a`?

- A) `100`
- B) `-1`
- C) `-2`
- D) `(nil)`

<details><summary>Answer</summary>

**B.** `RENAME` overwrites the target together with its TTL; the key now carries `b`'s state, which has no expiration.
→ [Expert theory](expert.en.md#4-rename-overwrites-and-replaces-the-ttl)

</details>

## 12. 🔴 A default `redis:8` container is published with `-p 6379:6379`. Which statement is true?

- A) It is safe: Redis rejects remote clients without a password
- B) Anyone who can reach the port can run commands, because there is no password and `protected-mode` is off in the image
- C) Only localhost can connect
- D) `DEBUG` is open, which is the only risk

<details><summary>Answer</summary>

**B.** `requirepass` is empty and `protected-mode` is `no` in the image. Set a password or ACL, bind to a private interface and restrict the network.
→ [Expert theory](expert.en.md#8-fresh-images-are-open)

</details>
