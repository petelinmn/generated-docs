---
title: "Quiz: Tenacity"
lang: en
track: python
kind: library
doc: quiz
slug: tenacity
part: 2
tags: [tenacity,retry,backoff,resilience]
versions: "tenacity 9.2.1, Python 3.15"
status: draft
updated: 2026-12-04
---

# Quiz: Tenacity

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `@retry` with no arguments do?

- A) Retries only `OSError`
- B) Retries on any error forever and with no pauses
- C) Retries three times
- D) Nothing

<details><summary>Answer</summary>

**B.** You must set `stop`.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What does the function raise after the last failed attempt?

- A) `TimeoutError`
- B) Nothing
- C) `RetryError`
- D) The original exception

<details><summary>Answer</summary>

**C.** The original — with `reraise=True`.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 How do you retry only `ConnectionError`?

- A) `stop=ConnectionError`
- B) `wait=ConnectionError`
- C) You cannot
- D) `retry=retry_if_exception_type(ConnectionError)`

<details><summary>Answer</summary>

**D.** Other errors propagate.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 How many calls with `stop_after_attempt(3)` and a constant error?

- A) 3
- B) 4
- C) 2
- D) Forever

<details><summary>Answer</summary>

**A.** All attempts count, including the first.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 Why jitter?

- A) For async
- B) So clients do not retry at the same moment
- C) For speed
- D) For logs

<details><summary>Answer</summary>

**B.** Otherwise a storm of retries is possible.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 How do you replace the wait in a test?

- A) Impossible
- B) `stop_never`
- C) `sleep=` with a fake function or `wait_none()`
- D) Only `time.sleep = None`

<details><summary>Answer</summary>

**C.** The waits can be recorded in a list.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What does `stop_after_attempt(3) | stop_after_delay(10)` mean?

- A) Stop on both
- B) An error
- C) The sum of attempts
- D) Stop on either condition

<details><summary>Answer</summary>

**D.** For "on both" — `stop_all`.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What does `retry_error_callback` give?

- A) A value instead of `RetryError`
- B) A pause
- C) A log
- D) A timeout

<details><summary>Answer</summary>

**A.** For example, a fallback result.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Why is retrying a payment dangerous?

- A) Because of jitter
- B) The response could be lost, and the payment goes through twice
- C) Tenacity cannot
- D) Because of the GIL

<details><summary>Answer</summary>

**B.** Idempotency keys are needed.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 What is checked first after a failed attempt?

- A) `stop`, then `retry`
- B) Only `stop`
- C) `retry`, then `stop`, then `wait`
- D) `wait`, then `stop`

<details><summary>Answer</summary>

**C.** The order is in the internals section.
→ [Expert theory](expert.en.md)

</details>
