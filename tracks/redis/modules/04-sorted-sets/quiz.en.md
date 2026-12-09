---
title: "Quiz: sorted sets"
lang: en
track: redis
kind: module
doc: quiz
slug: 04-sorted-sets
part: 1
tags: [redis, sorted-set, zset, leaderboard]
status: draft
updated: 2026-12-09
---

# Quiz: sorted sets

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The label shows the question level: 🟢 [basic](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Which command adds Alice with the score 100?

- A) `ZADD board alice 100`
- B) `ZADD board 100 alice`
- C) `ZSET board 100 alice`
- D) `SADD board 100 alice`

<details><summary>Answer</summary>

**B.** The score comes before the member. A swaps them and fails with `value is not a valid float`.
→ [Basic theory](basics.en.md#adding-members)

</details>

## 2. 🟢 How do you read the three highest-scoring members?

- A) `ZRANGE board 0 2`
- B) `ZRANGE board 0 2 REV`
- C) `ZRANGE board -3 -1 REV`
- D) `ZRANK board 3`

<details><summary>Answer</summary>

**B.** Without `REV` the order is ascending, so A gives the three lowest. C gives the lowest three in reverse. D is not a range.
→ [Basic theory](basics.en.md#reading-by-position)

</details>

## 3. 🟢 `ZADD board 300 alice` is run when alice already exists with another score. What is the reply?

- A) `1`
- B) `0`
- C) `OK`
- D) An error

<details><summary>Answer</summary>

**B.** The reply counts new members; the score is updated anyway. Add `CH` to count changed members.
→ [Basic theory](basics.en.md#adding-members)

</details>

## 4. 🟢 What does `ZCOUNT board (100 (300` count?

- A) Members with scores from 100 to 300 inclusive
- B) Members with scores strictly between 100 and 300
- C) Members at ranks 100 to 300
- D) Members whose names start with `(`

<details><summary>Answer</summary>

**B.** A `(` makes a bound exclusive.
→ [Basic theory](basics.en.md#reading-by-score)

</details>

## 5. 🟡 How do you keep a player's best score so that a lower one never replaces it?

- A) `ZADD board NX score player`
- B) `ZADD board GT score player`
- C) `ZADD board XX score player`
- D) `ZINCRBY board score player`

<details><summary>Answer</summary>

**B.** `GT` updates only when the new score is greater (and still adds new players). `NX` never updates, `XX` never adds, `ZINCRBY` adds instead of comparing.
→ [Advanced theory](advanced.en.md#zadd-options)

</details>

## 6. 🟡 Two workers read the same due job from a delayed queue. How is it ensured that only one runs it?

- A) The sorted set guarantees it
- B) Each worker calls `ZREM`; only the one that gets `1` runs the job
- C) Each worker calls `ZCARD`
- D) It cannot be ensured

<details><summary>Answer</summary>

**B.** `ZREM` is atomic and returns the number removed, so exactly one worker gets `1`. In Redis 8.12 `ZMOVE` claims and moves in one step.
→ [Advanced theory](advanced.en.md#a-delayed-queue)

</details>

## 7. 🟡 What is `BYLEX` for?

- A) Sorting members by score descending
- B) Ranges by member name when all scores are equal, e.g. autocomplete
- C) Counting members
- D) Reading by rank

<details><summary>Answer</summary>

**B.** With equal scores the order is lexicographic and `[an (ao` selects the prefix `an`.
→ [Advanced theory](advanced.en.md#range-modes-of-zrange)

</details>

## 8. 🟡 `ZINTER 2 math phys WITHSCORES WEIGHTS 2 1` where ann has 80 in `math` and 60 in `phys`. What is ann's score?

- A) 140
- B) 220
- C) 80
- D) 60

<details><summary>Answer</summary>

**B.** 80·2 + 60·1 = 220. Without `WEIGHTS` the sum is 140.
→ [Advanced theory](advanced.en.md#combining-sorted-sets)

</details>

## 9. 🔴 What does `ZRANGE k 1 3 BYSCORE REV` return for members with scores 1, 2, 3?

- A) all three, descending
- B) all three, ascending
- C) an empty array
- D) an error

<details><summary>Answer</summary>

**C.** With `REV` the first bound is the maximum, so the range "1 down to 3" is empty. `ZRANGE k 3 1 BYSCORE REV` returns all three.
→ [Expert theory](expert.en.md#3-rev-with-byscore-swaps-the-bounds)

</details>

## 10. 🔴 Why can a nanosecond timestamp not be used exactly as a score?

- A) Scores must be below 2^31
- B) Scores are doubles, exact for integers only up to 2^53
- C) Redis rounds to seconds
- D) Scores must be strings

<details><summary>Answer</summary>

**B.** `ZADD big 9007199254740993 x` stores `9007199254740992`. Milliseconds are safe, nanoseconds are not.
→ [Expert theory](expert.en.md#internals)

</details>
