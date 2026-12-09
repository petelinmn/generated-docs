---
title: "Quiz: probabilistic and special types"
lang: en
track: redis
kind: module
doc: quiz
slug: 11-probabilistic-and-special-types
part: 2
tags: [redis, hyperloglog, bitmap, bitfield, geospatial, bloom-filter, count-min-sketch, top-k, t-digest]
status: draft
updated: 2026-12-09
---

# Quiz: probabilistic and special types

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the question level: 🟢 [basic](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What question does HyperLogLog solve?

- A) Whether an element is in a set
- B) How many unique elements are in a stream (approximately)
- C) Which elements are the most frequent
- D) What the value of the 99th percentile is

<details><summary>Answer</summary>

**B.** HLL estimates cardinality in fixed memory. "Is it there" is a Bloom filter, "most frequent" is Top-K, percentiles are t-digest.
→ [Basic theory](basics.en.md#hyperloglog-counting-unique-elements)

</details>

## 2. 🟢 How much memory does a HyperLogLog with 100,000 unique elements take?

- A) About 4 MB
- B) Proportional to the number of elements
- C) No more than 12 KB (12,304 bytes of string in the measurement)
- D) About 125 KB

<details><summary>Answer</summary>

**C.** The size is bounded and, once the dense representation is reached, does not depend on the number of elements. A and B describe a set (a `SET` of 100,000 elements was 4,361,830 bytes); D is the size of a bitmap for a million users.
→ [Advanced theory](advanced.en.md#error-and-memory-of-hyperloglog)

</details>

## 3. 🟢 How do you count unique visitors for a week if you have an HLL per day?

- A) Add up the `PFCOUNT` results of the days
- B) `PFCOUNT` with several keys or `PFMERGE` into one key
- C) `BITOP OR`
- D) `PFADD` of the weekly key for each daily one

<details><summary>Answer</summary>

**B.** Merging HLLs accounts for overlaps. A sum of daily estimates would count one user several times, and `BITOP` applies to bitmaps.
→ [Basic theory](basics.en.md#hyperloglog-counting-unique-elements)

</details>

## 4. 🟢 What is a bitmap (`SETBIT`/`BITCOUNT`) suited for?

- A) Storing arbitrary string identifiers
- B) Compact flags over numeric identifiers (for example, "was the user active today")
- C) Approximate counting of unique strings
- D) Searching by coordinates

<details><summary>Answer</summary>

**B.** A bit per identifier: a million users take about 125 KB. For sparse or string identifiers a bitmap is inefficient.
→ [Basic theory](basics.en.md#bitmaps)

</details>

## 5. 🟡 What does `BITCOUNT key 0 0` return?

- A) The value of bit 0
- B) The number of ones in the first byte (bits 0–7)
- C) The number of ones in the whole key
- D) An error

<details><summary>Answer</summary>

**B.** By default the `BITCOUNT` bounds are in bytes. To count by bits add `BIT`: `BITCOUNT key 0 0 BIT`.
→ [Advanced theory](advanced.en.md#analytics-on-bitmaps)

</details>

## 6. 🟡 What does `BITFIELD c OVERFLOW SAT INCRBY u8 0 10` return if the `u8` at offset 0 holds 250?

- A) `4`
- B) `255`
- C) `260`
- D) `nil`

<details><summary>Answer</summary>

**B.** `SAT` stops at the type maximum. `WRAP` would give 4 (250 + 10 − 256), `FAIL` would return `nil` and leave the value unchanged. 260 does not fit in 8 bits.
→ [Advanced theory](advanced.en.md#bitfield-integers-inside-a-string)

</details>

## 7. 🟡 For maps `a = {1, 5, 9}` and `b = {5, 7}`, which command gives `{1, 9}`?

- A) `BITOP AND`
- B) `BITOP DIFF d a b`
- C) `BITOP DIFF1 d a b`
- D) `BITOP XOR`

<details><summary>Answer</summary>

**B.** `DIFF` keeps the bits that are in the first map and absent from the others. `DIFF1` gives the reverse (`{7}`), `AND` gives `{5}`, `XOR` gives `{1, 7, 9}`.
→ [Advanced theory](advanced.en.md#new-bitop-operations-redis-82)

</details>

## 8. 🟡 What does `GEOSEARCHSTORE … STOREDIST` store?

- A) The encoded geohash of the found points
- B) The distance to the search center as the score of the sorted set
- C) The coordinates as a string
- D) Only the number of found points

<details><summary>Answer</summary>

**B.** Without `STOREDIST` the score holds the geohash, with it the distance (in the example `Catania` got 166.27…). The destination is an ordinary sorted set.
→ [Advanced theory](advanced.en.md#geo-index-search-and-storing-the-result)

</details>

## 9. 🟡 A Bloom filter answered "possibly present". What does that mean?

- A) The element was definitely added
- B) The element may have been added, but a false positive is possible
- C) The element is definitely absent
- D) The filter is full

<details><summary>Answer</summary>

**B.** False "yes" answers are possible (0.52% in the measurement at a configured 1%), and false "no" answers do not occur. So a positive answer is rechecked in the primary store.
→ [Advanced theory](advanced.en.md#filters-frequency-counters-top-k-and-t-digest)

</details>

## 10. 🟡 You need to delete elements from an "approximate membership set". What do you choose?

- A) `BF.DEL` for a Bloom filter
- B) A cuckoo filter (`CF.DEL`)
- C) HyperLogLog
- D) Count-Min Sketch with a negative `INCRBY`

<details><summary>Answer</summary>

**B.** A Bloom filter has no `BF.DEL` (the command does not exist), HLL does not store elements, and CMS does not accept negative increments.
→ [Expert theory](expert.en.md#6-there-is-no-bfdel)

</details>

## 11. 🔴 What does `TOPK.ADD t a b c` return with `k = 2`, if `a` and `b` hold the top and `c` pushes out `a`?

- A) `[1, 1, 1]`
- B) `[nil, nil, "a"]`
- C) `["c"]`
- D) `OK`

<details><summary>Answer</summary>

**B.** For each added element the command returns the element pushed out of the top, or `nil`. It is not "accepted/not".
→ [Expert theory](expert.en.md#9-topkadd-returns-the-pushed-out-elements)

</details>

## 12. 🔴 What does `PFADD h x` return if element `x` is already counted?

- A) `1`
- B) `0`
- C) The error `already exists`
- D) The number of unique elements

<details><summary>Answer</summary>

**B.** The command returns 1 if the internal state changed and 0 otherwise. You cannot tell whether "this very element was added". Also, `PFADD` without elements on a nonexistent key creates an empty HLL and returns 1.
→ [Expert theory](expert.en.md#1-pfadd-does-not-return-the-number-added)

</details>
