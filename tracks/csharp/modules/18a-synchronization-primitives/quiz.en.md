---
title: "Quiz: synchronization primitives"
lang: en
track: csharp
kind: module
doc: quiz
slug: 18a-synchronization-primitives
part: 3
tags: [semaphore,mutex,reader-writer-lock,async-lock,synchronization,rate-limiting,concurrency]
versions: ".NET 11, C# 15; System.Threading.RateLimiting 11.0.0"
status: verified
updated: 2026-12-01
---

# Quiz: synchronization primitives

🌐 [Русский](quiz.ru.md) · **English**

> Mark: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What protects an async critical section?

- A) `lock`
- B) `SemaphoreSlim(1, 1)`
- C) `Mutex`
- D) `volatile`

<details><summary>Answer</summary>

**B.** `await` inside `lock` does not compile; a `Mutex` is thread-affine. `volatile` gives no mutual exclusion. → [Basics](basics.en.md)

</details>

## 2. 🟢 Find the bug

```csharp
try
{
    await semaphore.WaitAsync(token);
    await WorkAsync();
}
finally { semaphore.Release(); }
```

<details><summary>Answer</summary>

If the wait is cancelled, `finally` releases a permit never obtained. `WaitAsync` belongs before `try`. → [Basics](basics.en.md)

</details>

## 3. 🟢 `WaitAsync(timeout)` timed out. What comes back?

- A) A `TimeoutException`
- B) `false`
- C) `null`
- D) It hangs

<details><summary>Answer</summary>

**B.** A timeout is not an error, so there is no exception. → [Basics](basics.en.md)

</details>

## 4. 🟢 How many tasks at once does `new SemaphoreSlim(3)` admit?

<details><summary>Answer</summary>

Three, as long as nobody calls an extra `Release`. The argument sets the initial number of permits. → [Basics](basics.en.md)

</details>

## 5. 🟡 Who can release a `Mutex`?

- A) Any thread
- B) Only the acquiring thread
- C) Only the main one
- D) The garbage collector

<details><summary>Answer</summary>

**B.** A mutex remembers its owning thread. → [Advanced](advanced.en.md)

</details>

## 6. 🟡 `AutoResetEvent` versus `ManualResetEventSlim`?

<details><summary>Answer</summary>

The first releases one and resets itself; the second lets everyone through until `Reset`. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 Why a user count in a lock per key?

<details><summary>Answer</summary>

To remove the entry only when nobody needs it. → [Advanced](advanced.en.md)

</details>

## 8. 🟡 Select what must not be held across `await`

- [ ] A) `Mutex`
- [ ] B) `ReaderWriterLockSlim`
- [ ] C) `SemaphoreSlim`
- [ ] D) `lock`

<details><summary>Answer</summary>

**A, B, D.** `SemaphoreSlim` is not thread-affine. → [Advanced](advanced.en.md)

</details>

## 9. 🔴 What does this print?

```csharp
var s = new SemaphoreSlim(1);
s.Release();
Console.WriteLine(s.CurrentCount);
```

<details><summary>Answer</summary>

`2`: no maximum was set. The extra `Release` raised the counter. → [Expert](expert.en.md)

</details>

## 10. 🔴 Does `SemaphoreSlim` guarantee FIFO order?

<details><summary>Answer</summary>

No. The documentation states there is no order. → [Expert](expert.en.md)

</details>

## 11. 🔴 Open question: a service calls an external API limited to 10 concurrent requests, and the service runs 4 instances. What do you do?

<details><summary>Key points of a good answer</summary>

- A semaphore works within one process only.
- Split the limit between instances or use a shared (distributed) limiter.
- A bounded queue with refusal under overload; retries with a delay.

→ [Expert](expert.en.md)

</details>
