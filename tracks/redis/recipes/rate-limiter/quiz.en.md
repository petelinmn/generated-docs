---
title: "Quiz: a rate limiter on Redis"
lang: en
track: redis
kind: recipe
doc: quiz
slug: rate-limiter
part: 2
tags: [rate-limiting, redis, token-bucket, sliding-window]
status: draft
updated: 2026-12-09
---

# Quiz: a rate limiter on Redis

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first. The mark: 🟢 [basic](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Why is the limit kept in Redis rather than in application memory?

- A) Redis is faster than the CPU
- B) The limit becomes shared by all instances
- C) HTTP requires it
- D) Numbers cannot be stored in memory

<details><summary>Answer</summary>

**B.** Three instances with a local limit of 3 let 9 requests through.
→ [Basic theory](basics.en.md#why-this-matters)

</details>

## 2. 🟢 What does the fixed-window script do on the first request?

- A) Deletes the key
- B) Creates the counter and gives it a lifetime
- C) Adds an entry to a ZSET
- D) Sends `429`

<details><summary>Answer</summary>

**B.** `INCR` returned 1, and then `PEXPIRE` is set.
→ [Basic theory](basics.en.md#fixed-window)

</details>

## 3. 🟢 Why are `INCR` and `EXPIRE` as separate calls dangerous?

- A) They are slow
- B) A failure between them leaves the key without an expiry
- C) `EXPIRE` does not work with numbers
- D) `INCR` disables the TTL

<details><summary>Answer</summary>

**B.** `TTL` after a lone `INCR` is `-1`.
→ [Basic theory](basics.en.md#why-a-script)

</details>

## 4. 🟢 What reply does the client get when the limit is exceeded?

- A) `200 OK`
- B) `429 Too Many Requests` with `Retry-After`
- C) `404`
- D) `500`

<details><summary>Answer</summary>

**B.**
→ [Basic theory](basics.en.md#the-reply-to-the-client)

</details>

## 5. 🟡 How is a sliding window implemented?

- A) A counter with a TTL
- B) A ZSET with timestamps: old entries are removed, the rest are counted
- C) A list
- D) Pub/Sub

<details><summary>Answer</summary>

**B.**
→ [Advanced theory](advanced.en.md#sliding-window)

</details>

## 6. 🟡 How does a token bucket differ from a fixed window?

- A) It does not
- B) It allows a burst up to the capacity and bounds the average rate
- C) It stores every request
- D) It works without Redis

<details><summary>Answer</summary>

**B.** In the experiment a capacity of 5 let 5 requests through in a row, then at the refill rate.
→ [Advanced theory](advanced.en.md#token-bucket)

</details>

## 7. 🟡 20 threads hit a limiter with a limit of 10 at once. How many are allowed?

- A) Exactly 10
- B) From 10 to 20
- C) 20
- D) 0

<details><summary>Answer</summary>

**A.** The script is atomic; the experiment gave exactly 10.
→ [Advanced theory](advanced.en.md#atomicity)

</details>

## 8. 🟡 Why does the token bucket script call `TIME`?

- A) For beauty
- B) So all instances use the single server time
- C) To delete the key
- D) For sorting

<details><summary>Answer</summary>

**B.**
→ [Advanced theory](advanced.en.md#time)

</details>

## 9. 🔴 What is the inconvenience of a clock-aligned fixed window?

- A) It needs a cluster
- B) At the window boundary up to double the limit passes
- C) It does not support a TTL
- D) It stores an entry per request

<details><summary>Answer</summary>

**B.**
→ [Expert theory](expert.en.md#the-window-boundary)

</details>

## 10. 🔴 What happens if the ZSET element of a sliding window is just a timestamp?

- A) Nothing
- B) Two requests in the same millisecond merge into one entry, and the limit is understated
- C) The key is deleted
- D) The ZSET refuses to work

<details><summary>Answer</summary>

**B.** That is why the element in the example is a random `uuid`.
→ [Expert theory](expert.en.md#3-a-zset-with-identical-elements)

</details>
