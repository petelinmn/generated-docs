---
title: "Quiz: .NET synchronization catalog"
lang: en
track: csharp
kind: module
doc: quiz
slug: 18b-synchronization-catalog
part: 3
tags: [synchronization, lock, interlocked, semaphore, mutex, monitor, lazy-initialization]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# Quiz: .NET synchronization catalog

🌐 [Русский](quiz.ru.md) · **English**

> Marks: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 You need to increment a shared request counter from many threads. What do you choose?

- A. `volatile int` and `++`
- B. `Interlocked.Increment`
- C. `Mutex`
- D. `lock (this)`

<details><summary>Answer</summary>

**B.** One atomic instruction, about 7 ns. `volatile` does not make `++` atomic — updates are lost. `Mutex` is a kernel object, a hundred times more expensive. `lock (this)` works, but it is slower and locks a public object that foreign code may lock too. → [Basics](basics.en.md)

</details>

## 2. 🟢 A method contains `await` and must run one at a time. What do you choose?

<details><summary>Answer</summary>

`SemaphoreSlim(1, 1)`: `await semaphore.WaitAsync()` before `try`, `Release()` in `finally`. `lock` with `await` does not compile (CS1996), and `Mutex`, `Monitor`, `Lock` are thread-affine and do not survive the continuation moving to another thread. → [Basics](basics.en.md)

</details>

## 3. 🟢 Which mechanisms are visible to other processes? (several answers)

- A. A named `Mutex`
- B. `SemaphoreSlim`
- C. A named `Semaphore`
- D. `Lock`
- E. A named `EventWaitHandle`

<details><summary>Answer</summary>

**A, C, E.** Named kernel objects. `SemaphoreSlim` and `Lock` live inside the process. On Linux and macOS, according to the documentation, only `Mutex` supports a name. → [Basics](basics.en.md)

</details>

## 4. 🟢 What does the code print?

```csharp
var signal = new AutoResetEvent(false);
signal.Set();
signal.Set();
Console.WriteLine($"{signal.WaitOne(0)} {signal.WaitOne(0)}");
```

<details><summary>Answer</summary>

`True False`. An event is a flag, not a counter: two `Set`s in a row with no waiters leave one signal, and the first `WaitOne` resets it. To count signals — `SemaphoreSlim`. → [Basics](basics.en.md)

</details>

## 5. 🟢 How does `ThreadLocal<T>` differ from `AsyncLocal<T>`?

<details><summary>Answer</summary>

`ThreadLocal` keeps a value per physical thread, `AsyncLocal` per logical flow of execution: the value passes through `await` even to another thread. In async code the request context is kept in an `AsyncLocal`. → [Basics](basics.en.md)

</details>

## 6. 🟡 Find the bug

```csharp
lock (_gate)
{
    if (!_ready) Monitor.Wait(_gate);
    Consume(_item);
}
```

<details><summary>Answer</summary>

`if` instead of `while`. After waking up the condition must be checked again: `PulseAll` wakes everyone, and while the thread was re-acquiring the lock, another one may have already taken `_item`. Correct: `while (!_ready) Monitor.Wait(_gate);`. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 A thread holds a plain `ReaderWriterLockSlim` read lock and calls `EnterWriteLock`. What happens?

- A. The lock is upgraded to a write lock
- B. The thread waits until the other readers leave
- C. `LockRecursionException`
- D. A deadlock

<details><summary>Answer</summary>

**C.** The default mode forbids this transition: two readers waiting for a write at the same time would block each other. For "check and maybe write" you need `EnterUpgradeableReadLock`. → [Advanced](advanced.en.md)

</details>

## 8. 🟡 The `Lazy<T>` factory threw an exception because of a temporary network failure. What does the next `Value` return in the default mode?

<details><summary>Answer</summary>

It throws the same exception: `ExecutionAndPublication` caches the result together with the failure, and the factory is not called again. To retry you need `LazyThreadSafetyMode.PublicationOnly` or your own logic. → [Advanced](advanced.en.md)

</details>

## 9. 🟡 Why is `TaskCompletionSource` recommended to be created with `RunContinuationsAsynchronously`?

<details><summary>Answer</summary>

Without the flag the continuations of awaiting code run synchronously on the thread that called `SetResult`. If that thread holds a lock and a continuation tries to take it — a deadlock; besides, the thread gets stuck in foreign code for a long time. → [Advanced](advanced.en.md)

</details>

## 10. 🟡 A thread exited without calling `ReleaseMutex`. What does the next thread that calls `WaitOne` get?

<details><summary>Answer</summary>

The mutex together with `AbandonedMutexException`. The thread already owns the mutex (and must release it), and the exception warns that the protected data may have been left inconsistent. → [Advanced](advanced.en.md)

</details>

## 11. 🔴 What happens?

```csharp
static readonly SpinLock s_lock = new(enableThreadOwnerTracking: true);

var taken = false;
s_lock.Enter(ref taken);
s_lock.Exit();
```

<details><summary>Answer</summary>

`SynchronizationLockException: The calling thread does not hold the lock.` `SpinLock` is a mutable struct, and every call on a `readonly` field works on a defensive copy: one copy is acquired, another is released. → [Expert](expert.en.md)

</details>

## 12. 🔴 Why is `ManualResetEvent` about 20 times more expensive than `ManualResetEventSlim` without contention?

<details><summary>Answer</summary>

`ManualResetEvent` is a kernel object: every operation is a system call (about 580 ns for `Set` + `WaitOne` in the measurement). `ManualResetEventSlim` keeps its state in one `int`, changes it with atomic operations in user space (about 27 ns for `Set` + `Reset`), spins 35 iterations first and only then blocks; it creates a kernel object only if a `WaitHandle` is requested. → [Expert](expert.en.md)

</details>

## 13. 🔴 What does the code print and why?

```csharp
Lock gate = new();
object o = gate;
lock (o) { Console.WriteLine(gate.IsHeldByCurrentThread); }
```

<details><summary>Answer</summary>

`False` and compiler warning CS9216. `lock` on a variable of type `object` uses `Monitor` on that object, not `Lock.Enter`: from the point of view of `Lock` the lock is not taken. The two ways of locking one object do not exclude each other. → [Expert](expert.en.md)

</details>
