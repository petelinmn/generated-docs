---
title: "Quiz: An async scraper"
lang: en
track: python
kind: recipe
doc: quiz
slug: async-scraper
part: 2
tags: [web-scraping,asyncio,httpx,semaphore,retries,crawler]
versions: "Python 3.15, httpx 0.29, beautifulsoup4 4.15, tenacity 9.2.1"
status: draft
updated: 2026-12-04
---

# Quiz: An async scraper

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Why is asyncio suitable for scraping?

- A) It forbids threads
- B) The task waits on the network, not the CPU
- C) asyncio speeds up the CPU
- D) It bypasses the GIL for computation

<details><summary>Answer</summary>

**B.** I/O waiting can overlap.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 How many `AsyncClient`s does an application need?

- A) One per page
- B) Two
- C) One for the whole application
- D) One per request

<details><summary>Answer</summary>

**C.** Connections are reused.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does `asyncio.gather(a(), b())` return?

- A) The result of the first to finish
- B) `None`
- C) A generator
- D) A list of results in argument order

<details><summary>Answer</summary>

**D.** Not in completion order.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Why is `requests.get` inside a coroutine bad?

- A) It blocks the whole event loop
- B) It does not work
- C) It is 2 times slower
- D) It is forbidden

<details><summary>Answer</summary>

**A.** While it waits the other tasks stand still.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 What limits the number of simultaneous requests?

- A) `async.limit(N)`
- B) `asyncio.Semaphore(N)`
- C) `time.sleep(N)`
- D) `gather(N)`

<details><summary>Answer</summary>

**B.** Coroutines wait at the entry of `async with`.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Which error should not be retried?

- A) A connect timeout
- B) A dropped connection
- C) `404 Not Found`
- D) `503`

<details><summary>Answer</summary>

**C.** A retry will not make the page appear.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What does a `TaskGroup` do on an error in one task?

- A) Ignores the error
- B) Retries the task
- C) Nothing
- D) Cancels the others and raises an `ExceptionGroup`

<details><summary>Answer</summary>

**D.** That is why page errors are caught inside the task.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 Why both `httpx.Timeout` and `asyncio.timeout`?

- A) Network timeouts and an overall deadline are different protections
- B) They are the same
- C) For different OSes
- D) For logs

<details><summary>Answer</summary>

**A.** A slow server does not violate network timeouts.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 What happens if a worker does not call `task_done()` on an exception?

- A) The program crashes
- B) `queue.join()` hangs
- C) Nothing
- D) The queue is cleared

<details><summary>Answer</summary>

**B.** A `try/finally` is needed.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 What should be the base for `urljoin` after a redirect?

- A) The home page address
- B) Any
- C) The response address (`response.url`)
- D) The request address

<details><summary>Answer</summary>

**C.** Relative links resolve from the final address.
→ [Expert theory](expert.en.md)

</details>
