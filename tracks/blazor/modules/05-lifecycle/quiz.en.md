---
title: "Quiz: lifecycle"
lang: en
track: blazor
kind: module
doc: quiz
slug: 05-lifecycle
part: 1
tags: [blazor, component-lifecycle, async-await, disposal, rendering]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Quiz: lifecycle

🌐 [Русский](quiz.ru.md) · **English**

> 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md)

## 1. 🟢 How many times is `OnInitialized` called on one instance?

<details><summary>Answer</summary>

Once. → [Basics](basics.en.md)

</details>

## 2. 🟢 What does the user see while `OnInitializedAsync` is waiting?

<details><summary>Answer</summary>

The markup with fields not filled yet — usually "Loading". → [Basics](basics.en.md)

</details>

## 3. 🟢 Where do you react to a changed route parameter of the same component?

- A) `OnInitialized`
- B) `OnParametersSet`
- C) The constructor

<details><summary>Answer</summary>

**B.** → [Basics](basics.en.md)

</details>

## 4. 🟢 With asynchronous initialization, what comes first: the first `OnAfterRender` or `OnParametersSet`?

<details><summary>Answer</summary>

`OnAfterRender(firstRender: true)`. → [Basics](basics.en.md)

</details>

## 5. 🟡 Why is `StateHasChanged` in `OnAfterRender` put under a condition?

<details><summary>Answer</summary>

Otherwise rendering triggers itself forever. → [Advanced](advanced.en.md)

</details>

## 6. 🟡 Select what is true about `Dispose`

- [ ] A) It is called when the component is removed
- [ ] B) It cancels running tasks by itself
- [ ] C) It is needed to unsubscribe from events

<details><summary>Answer</summary>

**A, C.** → [Advanced](advanced.en.md)

</details>

## 7. 🟡 Find the bug

```csharp
protected override async Task OnParametersSetAsync() => user = await Load(Id);
```

<details><summary>Answer</summary>

The request repeats on any parameter change and an old response can overwrite a new one. → [Advanced](advanced.en.md)

</details>

## 8. 🔴 Is `ShouldRender` called before the first render?

<details><summary>Answer</summary>

No. → [Expert](expert.en.md)

</details>

## 9. 🔴 What is not called during static rendering?

<details><summary>Answer</summary>

`OnAfterRender`. → [Expert](expert.en.md)

</details>

## 10. 🔴 Open question: the logs show two database queries for one page visit. Why?

<details><summary>Key points of a good answer</summary>

- The prerendered and the interactive instance initialize separately.
- Solutions: persist state between them (module 09) or cache.

</details>
