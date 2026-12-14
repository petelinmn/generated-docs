---
title: "Quiz: Controllers and MVC"
lang: en
track: aspnet-core
kind: module
doc: quiz
slug: 05-controllers-and-mvc
part: 1
tags: [aspnet-core, mvc, controllers, action-filters]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Quiz: Controllers and MVC

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows the level of the question: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is the path of `TodosController` with `[Route("[controller]")]`?

<details><summary>Answer</summary>

`/todos`. → [Basics](basics.en.md)

</details>

## 2. 🟢 What does any path return without `MapControllers()`?

<details><summary>Answer</summary>

`404`. → [Basics](basics.en.md)

</details>

## 3. 🟢 Why `ActionResult<T>`?

<details><summary>Answer</summary>

To return either a value or an error status while keeping the type for the description. → [Basics](basics.en.md)

</details>

## 4. 🟡 What does an action with `[ApiController]` answer to an invalid model?

- A) the action is called
- B) `400` with ProblemDetails without calling the action
- C) `500`

<details><summary>Answer</summary>

**B.** → [Advanced](advanced.en.md)

</details>

## 5. 🟡 What is printed first in the `TraceFilter` example?

<details><summary>Answer</summary>

`before Get`. → [Advanced](advanced.en.md)

</details>

## 6. 🟡 Find the bug

```csharp
public class CartController : ControllerBase
{
    private readonly List<string> items = [];
    [HttpPost("add")] public void Add(string id) => items.Add(id);
}
```

<details><summary>Answer</summary>

A controller is created for every request, the list is always empty. → [Basics](basics.en.md)

</details>

## 7. 🟡 What protects against XSS in a Razor view?

<details><summary>Answer</summary>

Encoding of the `@value` output. → [Advanced](advanced.en.md)

</details>

## 8. 🟡 Where is a filter for all actions attached?

<details><summary>Answer</summary>

`AddControllers(o => o.Filters.Add<T>())`. → [Advanced](advanced.en.md)

</details>

## 9. 🔴 Which filter runs before model binding?

- A) action
- B) resource
- C) result

<details><summary>Answer</summary>

**B** (and authorization). → [Expert](expert.en.md)

</details>

## 10. 🔴 What does the action get if the `int Amount` field with `[Required]` was not sent?

<details><summary>Answer</summary>

`0`, there is no error. → [Expert](expert.en.md)

</details>

## 11. 🔴 Will an exception filter catch an error in writing the response?

<details><summary>Answer</summary>

No. → [Expert](expert.en.md)

</details>
