---
title: "Quiz: caching"
lang: en
track: redis
kind: module
doc: quiz
slug: 05-caching
part: 1
tags: [redis, caching, eviction, cache-stampede]
status: draft
updated: 2026-12-09
---

# Quiz: caching

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The label shows the question level: 🟢 [basic](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 In cache-aside, who loads the data from the database on a miss?

- A) Redis, automatically
- B) The application
- C) The Redis client library without any code
- D) The database pushes it into Redis

<details><summary>Answer</summary>

**B.** Redis only stores what it is given; on a miss `GET` returns `nil` and the application loads the value and writes it back.
→ [Basic theory](basics.en.md#the-cache-aside-pattern)

</details>

## 2. 🟢 Why should every cached key have a TTL?

- A) Redis refuses keys without one
- B) It bounds staleness and lets forgotten keys disappear
- C) It makes reads faster
- D) It enables persistence

<details><summary>Answer</summary>

**B.** Without a TTL, stale data lives forever and unused keys fill memory.
→ [Basic theory](basics.en.md#choose-a-ttl)

</details>

## 3. 🟢 `keyspace_hits:2` and `keyspace_misses:2`. What is the hit ratio?

- A) 100%
- B) 50%
- C) 25%
- D) 0%

<details><summary>Answer</summary>

**B.** 2 / (2 + 2) = 0.5.
→ [Basic theory](basics.en.md#measure-the-hit-ratio)

</details>

## 4. 🟡 A thousand keys were all written with `EX 60`. What is the risk and the usual fix?

- A) They never expire; use `PERSIST`
- B) They expire together and cause a burst of misses; add random jitter to the TTL
- C) Redis rejects them; lower the TTL
- D) No risk

<details><summary>Answer</summary>

**B.** Keys written at once expire at once. A spread of 5–20% of the TTL separates them.
→ [Advanced theory](advanced.en.md#ttl-jitter)

</details>

## 5. 🟡 Ten requests miss the same hot key at the same moment. Which approach makes only one query the database?

- A) A longer TTL
- B) `SET lock:key 1 NX PX 5000`: the winner loads, the others wait and re-read
- C) `KEYS *`
- D) `FLUSHALL`

<details><summary>Answer</summary>

**B.** `SET NX` succeeds for one caller; the PX expiry stops a crashed loader from blocking the key. In the measured example the database calls dropped from 10 to 1.
→ [Advanced theory](advanced.en.md#cache-stampede)

</details>

## 6. 🟡 Which policy suits a Redis instance used only as a cache?

- A) `noeviction`
- B) `allkeys-lru` or `allkeys-lfu`
- C) `volatile-ttl` with keys that have no TTL
- D) none: caches never reach the limit

<details><summary>Answer</summary>

**B.** They evict any key to make room. `noeviction` rejects writes, and `volatile-*` evicts only keys with a TTL.
→ [Advanced theory](advanced.en.md#what-redis-does-when-memory-is-full)

</details>

## 7. 🟡 What is negative caching for?

- A) Caching only failed requests to the cache
- B) Remembering "not found" briefly so missing records do not hit the database each time
- C) Storing negative numbers
- D) Deleting expired keys

<details><summary>Answer</summary>

**B.** A short-lived empty marker absorbs repeated lookups of a missing record.
→ [Advanced theory](advanced.en.md#negative-caching)

</details>

## 8. 🟡 Which statements about `CLIENT TRACKING` are true? Choose all.

- A) The server can push `invalidate` messages when a tracked key changes
- B) `BCAST PREFIX user:` notifies about changes to any key starting with `user:`
- C) It makes `GET` return stale data on purpose
- D) With RESP2 you need `REDIRECT` to another connection

<details><summary>Answer</summary>

**A, B, D.** C is wrong: tracking exists to make the local copy discardable. RESP3 delivers the push on the same connection; RESP2 needs `REDIRECT`.
→ [Advanced theory](advanced.en.md#client-side-caching)

</details>

## 9. 🔴 With the default policy, memory is full and you `DEL` one small key. Does the next `SET` of a new key succeed?

- A) Yes, always
- B) Probably not: one small key frees too little, and `noeviction` still rejects writes while above `maxmemory`
- C) Yes, Redis evicts something
- D) It blocks until memory is free

<details><summary>Answer</summary>

**B.** In the test the next `SET` still failed with `OOM`. Reads and deletes work under `noeviction`, but memory stays above the limit.
→ [Expert theory](expert.en.md#1-noeviction-is-the-default-and-a-full-instance-stops-accepting-writes)

</details>

## 10. 🔴 Why is `allkeys-lfu` often better than `allkeys-lru` when a nightly job scans the whole dataset once?

- A) LFU is always faster
- B) The scan touches every key once, which LRU treats as recent, while LFU sees low frequency
- C) LFU disables expiration
- D) It is not better

<details><summary>Answer</summary>

**B.** LRU would keep the scanned keys and evict hot ones; LFU keeps keys that are used often.
→ [Expert theory](expert.en.md#approximated-lru-and-lfu)

</details>
