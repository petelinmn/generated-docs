---
title: "Quiz: Background tasks"
lang: en
track: python
kind: recipe
doc: quiz
slug: background-tasks
part: 2
tags: [background-tasks,task-queue,fastapi,asyncio,idempotency,outbox]
versions: "Python 3.15, FastAPI 0.165"
status: draft
updated: 2026-12-04
---

# Quiz: Background tasks

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 When does a function added through `BackgroundTasks.add_task` run?

- A) On the next request
- B) After the response is sent
- C) Before the handler
- D) In parallel with the client

<details><summary>Answer</summary>

**B.** The client gets the response without waiting.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What happens to a background task on a process restart?

- A) It moves to the database
- B) It repeats itself
- C) It is lost
- D) It continues

<details><summary>Answer</summary>

**C.** It lives in the process memory.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 How do you call a blocking function from `async def` without freezing the loop?

- A) `f()` directly
- B) `await f()`
- C) `asyncio.sleep(f)`
- D) `await asyncio.to_thread(f)`

<details><summary>Answer</summary>

**D.** It runs in a thread.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What does the 202 Accepted code mean?

- A) The request is accepted, processing is not finished yet
- B) Everything is done
- C) A client error
- D) A redirect

<details><summary>Answer</summary>

**A.** Usually with an identifier and status polling.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 Why bound `Queue(maxsize=...)`?

- A) It is mandatory
- B) Backpressure: not piling up tasks endlessly
- C) For speed
- D) For order

<details><summary>Answer</summary>

**B.** On overflow return 503.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What should a worker do on an exception in a task?

- A) Swallow it without a trace
- B) Stop the queue
- C) Record the error and keep working
- D) Exit

<details><summary>Answer</summary>

**C.** `task_done()` in `finally`.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Where should task status be kept in a real service?

- A) In a process dict
- B) In an environment variable
- C) In logs
- D) In a shared store: a database or Redis

<details><summary>Answer</summary>

**D.** There can be several processes.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What does `TestClient` do as a context manager?

- A) Runs the application's `lifespan`
- B) Nothing special
- C) Turns on HTTPS
- D) Speeds up tests

<details><summary>Answer</summary>

**A.** Without `with` the workers do not start.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 What does the outbox pattern ensure?

- A) Encryption
- B) The message and the data change are committed in one transaction
- C) Delivery exactly once
- D) Message order

<details><summary>Answer</summary>

**B.** Delivery stays at-least-once.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Why must a task handler be idempotent?

- A) asyncio requires it
- B) For logs
- C) At-least-once delivery allows repeats
- D) It is faster

<details><summary>Answer</summary>

**C.** A repeat must not double the effect.
→ [Expert theory](expert.en.md)

</details>
