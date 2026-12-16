---
title: "Exercises: asynchrony"
lang: en
track: unity
kind: module
doc: exercises
slug: 08-async
part: 2
tags: [unity, coroutine, awaitable, async-await, cancellation]
status: draft
updated: 2026-12-16
---

# Exercises: asynchrony

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. A delay

Show a message in 3 seconds.

<details><summary>Hint</summary>

`WaitForSecondsAsync`.

</details>

<details><summary>Solution</summary>

```csharp
async Awaitable Show()
{
    await Awaitable.WaitForSecondsAsync(3f, destroyCancellationToken);
    label.text = "Ready";
}
```

</details>

## 2. Background

Compute in the background and apply the result.

<details><summary>Hint</summary>

Two switches.

</details>

<details><summary>Solution</summary>

```csharp
await Awaitable.BackgroundThreadAsync();
int sum = Compute();
await Awaitable.MainThreadAsync();
label.text = sum.ToString();
```

</details>

## 3. Replacing a goal

Cancel the previous search on a new one.

<details><summary>Hint</summary>

`CancellationTokenSource`.

</details>

<details><summary>Solution</summary>

```csharp
_search?.Cancel();
_search = CancellationTokenSource.CreateLinkedTokenSource(destroyCancellationToken);
_ = SearchAsync(_search.Token);
```

</details>
