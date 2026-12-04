---
title: "Quiz: Asyncio"
lang: en
track: python
kind: module
doc: quiz
slug: 14-asyncio
part: 2
tags: [asyncio,async-await,event-loop,coroutine,concurrency,structured-concurrency]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-04
---

# Quiz: Asyncio

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does calling `f()` return for `async def f(): return 1`?

- A) `None`
- B) A coroutine object
- C) `1`
- D) A `Task`

<details><summary>Answer</summary>

**B.** The body does not run without the event loop.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Three coroutines of 0.3 s each are run with `gather`. How long does it take?

- A) ≈ 0.1 s
- B) Depends on the number of cores
- C) ≈ 0.3 s
- D) ≈ 0.9 s

<details><summary>Answer</summary>

**C.** The waits overlap.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does `time.sleep(1)` inside a coroutine do?

- A) Yields control to other tasks
- B) A `SyntaxError`
- C) Nothing
- D) Blocks the whole event loop

<details><summary>Answer</summary>

**D.** `await asyncio.sleep` is needed.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 In which order does `gather` return the results?

- A) In the order of the arguments
- B) In completion order
- C) Randomly
- D) Sorted

<details><summary>Answer</summary>

**A.** For completion order — `as_completed`.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 What does asyncio speed up?

- A) Everything
- B) Waiting for I/O
- C) CPU computation
- D) Module imports

<details><summary>Answer</summary>

**B.** For CPU — processes.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 What does a `TaskGroup` do if one of the tasks failed?

- A) Ignores the error
- B) Restarts the task
- C) Cancels the others and raises an `ExceptionGroup`
- D) Continues the others

<details><summary>Answer</summary>

**C.** Structured concurrency.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Which exception does the code get when `asyncio.timeout` expires?

- A) `CancelledError`
- B) `asyncio.TimeoutError` only in 3.8
- C) `RuntimeError`
- D) `TimeoutError`

<details><summary>Answer</summary>

**D.** Inside it is a cancellation, outside — `TimeoutError`.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 How do you limit 1000 requests to 10 at a time?

- A) `asyncio.Semaphore(10)`
- B) `asyncio.Lock()`
- C) `gather(..., limit=10)`
- D) 10 event loops

<details><summary>Answer</summary>

**A.** `async with sem:` around the request.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 What should a task do with `CancelledError`?

- A) Turn it into a `ValueError`
- B) Clean up resources and re-raise
- C) Catch it and return a value
- D) Ignore it

<details><summary>Answer</summary>

**B.** Otherwise the cancellation is lost.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 How do you call a blocking function from a coroutine without stopping the loop?

- A) `asyncio.run(func)`
- B) `create_task(func)`
- C) `await asyncio.to_thread(func)`
- D) `await func()`

<details><summary>Answer</summary>

**C.** The function runs in a thread pool.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 Two tasks withdraw 80 each from a balance of 100, with an `await` between check and withdrawal. The balance?

- A) `20`
- B) `100`
- C) `RuntimeError`
- D) `-60`

<details><summary>Answer</summary>

**D.** A race: both checks passed.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 Does `CancelledError` inherit from `Exception`?

- A) No, `BaseException` (since 3.8)
- B) Yes
- C) Only on Windows
- D) It is not an exception

<details><summary>Answer</summary>

**A.** So that `except Exception` does not swallow it.
→ [Expert theory](expert.en.md)

</details>

## 13. 🔴 Why keep a reference to a task from `create_task`?

- A) It is not needed
- B) The loop holds only weak references
- C) Otherwise the task does not start
- D) For cancellation

<details><summary>Answer</summary>

**B.** The GC can collect the task.
→ [Expert theory](expert.en.md)

</details>
