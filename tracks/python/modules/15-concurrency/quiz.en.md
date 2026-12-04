---
title: "Quiz: Threads and processes"
lang: en
track: python
kind: module
doc: quiz
slug: 15-concurrency
part: 2
tags: [threads,multiprocessing,gil,concurrency,parallelism,thread-safety]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-04
---

# Quiz: Threads and processes

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 5 tasks of 0.3 s network waiting in `ThreadPoolExecutor(5)`. How long does it take?

- A) Depends on the GIL — always 1.5 s
- B) ≈ 0.3 s
- C) ≈ 1.5 s
- D) ≈ 0.06 s

<details><summary>Answer</summary>

**B.** The GIL is released while waiting.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What speeds up counting primes in pure Python?

- A) asyncio
- B) `threading.Lock`
- C) `ProcessPoolExecutor`
- D) `ThreadPoolExecutor`

<details><summary>Answer</summary>

**C.** Each process has its own GIL.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Why `if __name__ == "__main__":` with `ProcessPoolExecutor` on Windows?

- A) For speed
- B) The GIL requires it
- C) Threads do not work without it
- D) The child process re-imports the module

<details><summary>Answer</summary>

**D.** The `spawn` method.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 When is an exception from a task sent with `submit` raised?

- A) When `future.result()` is called
- B) Immediately in `submit`
- C) Never
- D) At program exit

<details><summary>Answer</summary>

**A.** The `Future` stores the exception.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 What is true about the memory of threads and processes?

- A) Processes share, threads do not
- B) Threads share memory, processes do not
- C) Both share memory
- D) Neither

<details><summary>Answer</summary>

**B.** Processes need serialization.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 Four threads do `counter += 1` 1000 times each without a lock. The result?

- A) Always more than 4000
- B) `RuntimeError`
- C) It may be less than 4000
- D) Always 4000 thanks to the GIL

<details><summary>Answer</summary>

**C.** Read-modify-write is not atomic.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 How do you stop a background thread correctly?

- A) `thread.kill()`
- B) `thread.stop()`
- C) Raise an exception in the thread from outside
- D) An `Event` flag the thread checks

<details><summary>Answer</summary>

**D.** There is no forced stop.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 Why does `pool.map(lambda x: x * 2, data)` fail in a process pool?

- A) A `lambda` cannot be pickled
- B) A `lambda` is slow
- C) `chunksize` is needed
- D) A `Lock` is needed

<details><summary>Answer</summary>

**A.** Functions must be at module level.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 Why `chunksize` in `ProcessPoolExecutor.map`?

- A) Bypass the GIL
- B) Reduce the transfer overhead
- C) Limit memory
- D) Keep the order

<details><summary>Answer</summary>

**B.** Items are sent in batches.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 What does `future.cancel()` cancel for a task that is already running?

- A) Raises an exception in the task
- B) Restarts the task
- C) Nothing: it returns `False`
- D) Stops the thread

<details><summary>Answer</summary>

**C.** Only tasks not yet started are cancelled.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 What happens if a thread acquires a plain `Lock` twice?

- A) A counter increases
- B) `RuntimeError`
- C) Nothing
- D) It blocks itself

<details><summary>Answer</summary>

**D.** For re-acquiring — `RLock`.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 Which process start method is the default on Linux in Python 3.14+?

- A) `forkserver`
- B) `fork`
- C) `spawn`
- D) `vfork`

<details><summary>Answer</summary>

**A.** `fork` is dangerous with threads.
→ [Expert theory](expert.en.md)

</details>

## 13. 🔴 What does `InterpreterPoolExecutor` provide?

- A) Remote processes
- B) Parallelism in one process: each interpreter has its own GIL
- C) Threads without the GIL
- D) An async loop

<details><summary>Answer</summary>

**B.** Python 3.14+, PEP 734.
→ [Expert theory](expert.en.md)

</details>
