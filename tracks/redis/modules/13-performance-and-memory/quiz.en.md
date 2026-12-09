---
title: "Quiz: performance and memory"
lang: en
track: redis
kind: module
doc: quiz
slug: 13-performance-and-memory
part: 3
tags: [redis, performance, memory, pipelining, eviction, slowlog, encodings]
status: draft
updated: 2026-12-09
---

# Quiz: performance and memory

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the question level: 🟢 [basic](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Why does a pipeline speed up thousands of commands?

- A) Redis executes pipeline commands faster
- B) Commands are sent as a batch, and the client does not wait for a round trip on each
- C) A pipeline enables multithreading
- D) Pipeline commands do not land in `SLOWLOG`

<details><summary>Answer</summary>

**B.** One command takes microseconds, and most of the time is network waiting. In the measurement 2000 `SET`s one by one took 592 ms, the pipeline 13 ms.
→ [Basic theory](basics.en.md#pipelining)

</details>

## 2. 🟢 What replaces `KEYS *` on a production server?

- A) `SCAN` with a cursor
- B) `DBSIZE`
- C) `MONITOR`
- D) `OBJECT ENCODING`

<details><summary>Answer</summary>

**A.** `KEYS` blocks the single thread while walking all keys (30 ms on 300,000 keys), `SCAN` returns keys in portions.
→ [Basic theory](basics.en.md#do-not-block-the-server-keys-and-scan)

</details>

## 3. 🟢 What does `SLOWLOG` record?

- A) All commands
- B) Commands that ran longer than `slowlog-log-slower-than` (10 ms by default)
- C) Only errors
- D) Only write commands

<details><summary>Answer</summary>

**B.** The default threshold is 10000 microseconds, up to 128 entries are kept. The duration is the command's execution time without the network.
→ [Basic theory](basics.en.md#the-slow-command-log-slowlog)

</details>

## 4. 🟢 What happens with `maxmemory` and the `noeviction` policy when memory is full?

- A) Old keys are deleted
- B) Writes are rejected with an error, reads and `DEL` work
- C) The server stops
- D) Data is flushed to disk

<details><summary>Answer</summary>

**B.** The error is `OOM command not allowed when used memory > 'maxmemory'`. In the measurement even writing a small value was rejected.
→ [Basic theory](basics.en.md#limiting-memory)

</details>

## 5. 🟡 A hash of two small fields: which encoding?

- A) `hashtable`
- B) `listpack`
- C) `intset`
- D) `quicklist`

<details><summary>Answer</summary>

**B.** Small hashes are stored in a `listpack`. `intset` is for sets of integers, `quicklist` for long lists.
→ [Advanced theory](advanced.en.md#encodings-how-redis-saves-memory)

</details>

## 6. 🟡 A field with a 65-byte value moved a hash to `hashtable`. What happens after that field is deleted?

- A) The hash returns to `listpack`
- B) The hash stays `hashtable`
- C) The hash is deleted
- D) Redis recreates the key on the next access

<details><summary>Answer</summary>

**B.** The transition is one-way. The default threshold is `hash-max-listpack-value 64`.
→ [Advanced theory](advanced.en.md#encodings-how-redis-saves-memory)

</details>

## 7. 🟡 Why gather small pairs into hash "buckets"?

- A) So that a TTL works on each field automatically
- B) To cut overhead: in the measurement 64 bytes per key against 15 bytes per field
- C) To speed up `KEYS`
- D) To avoid `SCAN`

<details><summary>Answer</summary>

**B.** The overhead per key is large, while hash fields in a `listpack` are compact. Keep the bucket size below the `hash-max-listpack-entries` threshold.
→ [Advanced theory](advanced.en.md#saving-on-small-keys-hash-buckets)

</details>

## 8. 🟡 The policy is `volatile-lru`, but no key has a TTL and memory is full. What happens?

- A) The oldest keys are evicted
- B) A write returns an error, as with `noeviction`
- C) Redis evicts random keys
- D) The server restarts

<details><summary>Answer</summary>

**B.** `volatile-*` choose only among keys with a TTL; there are none, so there is nothing to evict.
→ [Advanced theory](advanced.en.md#eviction-policies-in-detail)

</details>

## 9. 🟡 Why did `OBJECT FREQ key` return an error?

- A) The key does not exist
- B) An LFU policy is not selected
- C) The command is deprecated
- D) `DEBUG` is needed

<details><summary>Answer</summary>

**B.** The frequency counter is kept only under an LFU policy (`allkeys-lfu`, `volatile-lfu`).
→ [Advanced theory](advanced.en.md#eviction-policies-in-detail)

</details>

## 10. 🟡 How does `UNLINK` differ from `DEL`?

- A) `UNLINK` does not delete data
- B) `UNLINK` removes the key at once and frees memory in the background
- C) `UNLINK` works only with strings
- D) They are completely identical

<details><summary>Answer</summary>

**B.** `DEL` frees memory in the main thread. For big keys this is noticeable.
→ [Advanced theory](advanced.en.md#big-keys-and-unlink)

</details>

## 11. 🔴 `mem_fragmentation_ratio` is 4.47 after a recent peak. What is most likely?

- A) A memory leak
- B) The allocator did not return memory to the system after the peak; it is harmless
- C) Replication is enabled
- D) Too many clients

<details><summary>Answer</summary>

**B.** `used_memory_rss` stays high at a small `used_memory`; `MEMORY DOCTOR` explains it by the peak (645 MB against 7 MB in the measurement). Compare with `used_memory_peak`.
→ [Advanced theory](advanced.en.md#fragmentation)

</details>

## 12. 🔴 The key `hot` was read constantly but written once. What happens on eviction?

- A) It is kept under both `allkeys-lru` and `allkeys-lrm`
- B) It is kept under `allkeys-lru`, evicted under `allkeys-lrm`
- C) It is evicted under both policies
- D) It is evicted under `allkeys-lru`, kept under `allkeys-lrm`

<details><summary>Answer</summary>

**B.** LRU takes reads into account, LRM the time of the last write. In the measurement: `allkeys-lru` kept `hot`, `allkeys-lrm` evicted it.
→ [Advanced theory](advanced.en.md#eviction-policies-in-detail)

</details>
