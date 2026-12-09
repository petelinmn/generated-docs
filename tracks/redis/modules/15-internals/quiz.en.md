---
title: "Quiz: Redis internals"
lang: en
track: redis
kind: module
doc: quiz
slug: 15-internals
part: 3
tags: [redis, internals, resp, expiry, eviction, io-threads]
status: draft
updated: 2026-12-09
---

# Quiz: Redis internals

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basic](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Where do Redis commands run?

- A) In a separate thread per client
- B) In the main thread, one at a time
- C) In a pool of `io-threads` threads
- D) In separate processes

<details><summary>Answer</summary>

**B.** A multiplexer serves the network, and command execution runs in the main thread.
→ [Basic theory](basics.en.md#the-path-of-a-command)

</details>

## 2. 🟢 What does the reply `$-1` to `GET nokey` mean?

- A) A protocol error
- B) The key does not exist (null in RESP2)
- C) An empty string
- D) The key expired and is being deleted

<details><summary>Answer</summary>

**B.** It is null in RESP2; in RESP3 the same reply is `_`.
→ [Basic theory](basics.en.md#the-resp-protocol)

</details>

## 3. 🟢 What does the request `GET k` look like in RESP?

- A) `GET k`
- B) `*2\r\n$3\r\nGET\r\n$1\r\nk\r\n`
- C) `+GET k\r\n`
- D) `$3\r\nGET\r\n`

<details><summary>Answer</summary>

**B.** An array of two bulks with lengths. Option A also works as an inline command, but the real format is B.
→ [Basic theory](basics.en.md#the-resp-protocol)

</details>

## 4. 🟢 How do keys with a TTL expire?

- A) Only on access
- B) Only by a background cycle
- C) Lazily on access and actively by a background cycle
- D) By an OS signal

<details><summary>Answer</summary>

**C.** In the experiment 200,000 keys were deleted by the background cycle in ~1.5 s without any access.
→ [Basic theory](basics.en.md#key-expiry)

</details>

## 5. 🟡 How does RESP3 differ from RESP2 in the `HGETALL` reply?

- A) It does not
- B) A map (`%`) arrives instead of a flat array
- C) JSON arrives
- D) A set (`~`) arrives

<details><summary>Answer</summary>

**B.** Also `_` instead of `$-1`, and a double `,1.5` instead of a string.
→ [Advanced theory](advanced.en.md#resp2-and-resp3)

</details>

## 6. 🟡 What do `io-threads` do?

- A) Run commands in parallel
- B) Spread socket reads and writes; execution stays in the main thread
- C) Speed up `SAVE`
- D) Enable the cluster

<details><summary>Answer</summary>

**B.** The parameter is immutable: `CONFIG SET` gives an error.
→ [Advanced theory](advanced.en.md#io-threads)

</details>

## 7. 🟡 A client sent a bulk larger than `client-query-buffer-limit`. What happens?

- A) An `-ERR` and work continues
- B) The connection is closed, `client_query_buffer_limit_disconnections` grows
- C) The bulk is truncated
- D) The server stops

<details><summary>Answer</summary>

**B.** In the experiment `recv` returned empty bytes, with no reply.
→ [Advanced theory](advanced.en.md#client-buffers)

</details>

## 8. 🟡 What does raising `maxmemory-samples` from 1 to 5 give?

- A) More memory
- B) Eviction picks old keys more accurately
- C) A faster network
- D) Nothing

<details><summary>Answer</summary>

**B.** With `1` hot keys were evicted too (337 of 712), with `5` only cold ones.
→ [Advanced theory](advanced.en.md#eviction-approximate-lru)

</details>

## 9. 🟡 What is `COMMAND GETKEYS` for?

- A) Lists all keys of the database
- B) Shows which arguments of a given command are keys
- C) Deletes keys
- D) Shows permissions

<details><summary>Answer</summary>

**B.** For example, `ZUNIONSTORE d 2 a b` → `d a b`.
→ [Advanced theory](advanced.en.md#the-command-table-command)

</details>

## 10. 🔴 A 40-byte string under the key `k` is `embstr`. What will the encoding be under a 22-character key?

- A) `embstr`
- B) `raw`
- C) `int`
- D) Depends on `hz`

<details><summary>Answer</summary>

**B.** The encoding is decided by the sum of the key and value lengths (≤ 41 bytes in the measurement).
→ [Expert theory](expert.en.md#1-the-embstr-size-depends-on-the-key)

</details>

## 11. 🔴 You sent `*2000000000\r\n` and got nothing. Why?

- A) The server crashed
- B) The server is waiting for the declared two billion arguments
- C) The reply was lost
- D) `HELLO` is needed

<details><summary>Answer</summary>

**B.** There is no error, the connection simply waits for data.
→ [Expert theory](expert.en.md#4-2000000000-gives-no-error)

</details>

## 12. 🔴 `CONFIG GET io-threads-do-reads` returned an empty result on 8.12.2. Why?

- A) A client error
- B) There is no such parameter in this version
- C) Administrator rights are needed
- D) The parameter is hidden

<details><summary>Answer</summary>

**B.** A parameter from old guides is absent in 8.12.2.
→ [Expert theory](expert.en.md#7-no-io-threads-do-reads)

</details>
