---
title: "Quiz: data binding and events"
lang: en
track: blazor
kind: module
doc: quiz
slug: 03-data-binding-and-events
part: 1
tags: [blazor, data-binding, event-handling, event-callback, async-await]
versions: ".NET 11; bUnit 2.15; xUnit v3"
status: draft
updated: 2026-12-14
---

# Quiz: data binding and events

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 When does `<input @bind="x" />` update `x`?

- A) On every keystroke
- B) When focus is lost or Enter is pressed
- C) Only when a form is submitted
- D) Once a second

<details><summary>Answer</summary>

**B.** A needs `@bind:event="oninput"`. → [Basics](basics.en.md)

</details>

## 2. 🟢 `@bind="age"`, `age = 18`, the user types `abc`. What happens?

- A) An exception
- B) `age` becomes `0`
- C) `age` stays `18`, the field returns to `18`
- D) `age` becomes `null`

<details><summary>Answer</summary>

**C.** → [Basics](basics.en.md)

</details>

## 3. 🟢 What does a click on the inner button produce?

```razor
<div @onclick='() => log.Add("outer")'>
    <button @onclick='() => log.Add("inner")'>b</button>
</div>
```

<details><summary>Answer</summary>

`inner`, then `outer`: the event bubbles. → [Basics](basics.en.md)

</details>

## 4. 🟢 What is `@bind:after` for?

<details><summary>Answer</summary>

To run code after the new value has been written to the field. → [Basics](basics.en.md)

</details>

## 5. 🟡 What does a child need for `@bind-Value`?

- A) Only `[Parameter] Value`
- B) `Value` and `EventCallback<T> ValueChanged`
- C) `Value` and an `OnValue` method
- D) `[CascadingParameter]`

<details><summary>Answer</summary>

**B.** → [Advanced](advanced.en.md)

</details>

## 6. 🟡 The current culture is `de-DE`, `price = 1.5m`. What is the `value` of `<input type="number" @bind="price" />`?

<details><summary>Answer</summary>

`1.5`: number fields always use the invariant culture. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 What does the user see during the second `await`?

```csharp
status = "step 1";
await First();
status = "step 2";
await Second();
```

<details><summary>Answer</summary>

`step 1`: there is no render between `await`s without `StateHasChanged`. → [Advanced](advanced.en.md)

</details>

## 8. 🔴 A parent passed `OnAction="() => count++"` into a parameter of type `Action`. What does the parent show after the call?

<details><summary>Answer</summary>

The old value: `Action` does not notify the parent. With `EventCallback` — the new one. → [Expert](expert.en.md)

</details>

## 9. 🔴 Find the bug

```csharp
private void OnTimer(object? state)
{
    ticks++;
    StateHasChanged();
}
```

<details><summary>Answer</summary>

The call comes from a timer thread: `InvalidOperationException`. It should be `_ = InvokeAsync(() => { ticks++; StateHasChanged(); });`. → [Expert](expert.en.md)

</details>

## 10. 🔴 Open question

A "Pay" button sometimes charges twice although it is `disabled` during the request. Why, and what should be done?

<details><summary>Key points of a good answer</summary>

- A second click can be sent before the browser gets the re-render (especially in Interactive Server).
- Check a flag in the handler and return.
- The real protection is idempotency on the server.

</details>
