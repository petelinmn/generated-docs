---
title: "Quiz: Binding and validation"
lang: en
track: aspnet-core
kind: module
doc: quiz
slug: 06-binding-and-validation
part: 1
tags: [aspnet-core, model-binding, validation, problem-details]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Quiz: Binding and validation

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows the level of the question: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What happens to `[Required]` in Minimal APIs without `AddValidation()`?

<details><summary>Answer</summary>

The attribute is not checked. → [Basics](basics.en.md)

</details>

## 2. 🟢 Is the handler called for invalid data with `AddValidation()`?

<details><summary>Answer</summary>

No, the client gets `400`. → [Basics](basics.en.md)

</details>

## 3. 🟢 Is a check in the browser enough?

<details><summary>Answer</summary>

No. → [Basics](basics.en.md)

</details>

## 4. 🟡 Where do you describe the rule "From is not greater than To"?

- A) `[Range]`
- B) `IValidatableObject`
- C) `[Required]`

<details><summary>Answer</summary>

**B.** → [Advanced](advanced.en.md)

</details>

## 5. 🟡 What is `AsyncValidationAttribute` for?

<details><summary>Answer</summary>

For checks with asynchronous input and output. → [Advanced](advanced.en.md)

</details>

## 6. 🟡 Find the bug

```csharp
public record UpdateProfile(string Name, bool IsAdmin);
app.MapPut("/me", (UpdateProfile p) => users.Update(currentUserId, p));
```

<details><summary>Answer</summary>

The client can make itself an administrator. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 What is `ProblemDetails`?

<details><summary>Answer</summary>

A standard error format. → [Advanced](advanced.en.md)

</details>

## 8. 🟡 Does a uniqueness validator protect from a race?

<details><summary>Answer</summary>

No. → [Advanced](advanced.en.md)

</details>

## 9. 🔴 There is a property error and the `Validate` rule is violated. What does the client see?

<details><summary>Answer</summary>

Only the property error. → [Expert](expert.en.md)

</details>

## 10. 🔴 Will an empty body `{}` pass with `[Range(0, 100)] int Amount`?

<details><summary>Answer</summary>

Yes, `Amount` will be 0. → [Expert](expert.en.md)

</details>

## 11. 🔴 How do you turn the check off for one endpoint?

<details><summary>Answer</summary>

`.DisableValidation()`. → [Expert](expert.en.md)

</details>
