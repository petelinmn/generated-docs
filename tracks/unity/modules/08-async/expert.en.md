---
title: "Asynchrony: expert theory"
lang: en
track: unity
kind: module
doc: expert
slug: 08-async
part: 2
tags: [unity, coroutine, awaitable, async-await, cancellation]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Asynchrony: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## The main thread

Most Unity APIs are called only from the main thread. A heavy computation is moved away:

```csharp
await Awaitable.BackgroundThreadAsync();
var path = FindPath(grid);          // plain C#, no Unity API
await Awaitable.MainThreadAsync();
transform.position = path[0];
```

Ordinary `Task`s resume in the `Update` phase.

## Coroutines against Awaitable

A coroutine is tied to an object and stops when it is disabled; an `async` method does not stop by itself, a token is needed. In return `async` returns values and works with `try/catch`.

## Job System

For mass parallel computations there is the [Job System](../14-dots/overview.en.md).

## Reference

| Action | Coroutine | async |
|---|---|---|
| a frame | `yield return null` | `await Awaitable.NextFrameAsync()` |
| seconds | `yield return new WaitForSeconds(t)` | `await Awaitable.WaitForSecondsAsync(t)` |
| physics | `yield return new WaitForFixedUpdate()` | `await Awaitable.FixedUpdateAsync()` |
| stop | `StopCoroutine` | `CancellationToken` |

## Gotchas

### Gotcha 1. `async void`

Exceptions cannot be caught and it cannot be awaited.

### Gotcha 2. No cancellation

The method keeps working after the object is destroyed.

### Gotcha 3. `Task.Delay` for game time

It ignores a `timeScale` pause.

## Code review checklist

- [ ] Long waits are cancellable
- [ ] No `async void` except handlers
- [ ] Unity APIs only on the main thread
- [ ] One `Awaitable` is awaited once
- [ ] Exceptions are handled
- [ ] No blocking `.Result` or `Wait()`

## Interview questions

**1. What is a coroutine?**

<details><summary>Answer</summary>

An iterator continued by the engine.

</details>

**2. Is it a thread?**

<details><summary>Answer</summary>

No.

</details>

**3. What is `Awaitable`?**

<details><summary>Answer</summary>

Unity's awaitable type with a pool.

</details>

**4. Trick: can an `Awaitable` be awaited twice?**

<details><summary>Answer</summary>

No.

</details>

**5. How to cancel on destruction?**

<details><summary>Answer</summary>

`destroyCancellationToken`.

</details>

**6. Where to call Unity APIs?**

<details><summary>Answer</summary>

On the main thread.

</details>

**7. Why is `.Result` bad?**

<details><summary>Answer</summary>

It blocks the frame and may deadlock.

</details>

**8. What happens to a coroutine when the object is disabled?**

<details><summary>Answer</summary>

It stops.

</details>

**9. How to move a computation out of a frame?**

<details><summary>Answer</summary>

A background thread or jobs.

</details>

**10. What about pause?**

<details><summary>Answer</summary>

`WaitForSeconds` follows `timeScale`.

</details>

## Cheat sheet

```text
coroutine = iterator resumed by the engine (main thread)
Awaitable: NextFrame/WaitForSeconds/BackgroundThread/MainThread
await once; pass destroyCancellationToken
no .Result, no async void
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [Unity: Awaitable](https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/awaitable)
- [Unity: destroyCancellationToken](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/monobehaviour/destroycancellationtoken)
- [Unity: Event function execution order](https://docs.unity.com/en-us/engine/6000.3/manual/scripting/managing-update-order/execution-order)
