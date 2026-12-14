---
title: "Quiz: forms and validation"
lang: en
track: blazor
kind: module
doc: quiz
slug: 07-forms-and-validation
part: 1
tags: [blazor, forms, validation, editcontext, data-annotations, antiforgery]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Quiz: forms and validation

🌐 [Русский](quiz.ru.md) · **English**

> 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md)

## 1. 🟢 What happens without `DataAnnotationsValidator`?

<details><summary>Answer</summary>

Model attributes are not checked, `OnValidSubmit` fires with any data. → [Basics](basics.en.md)

</details>

## 2. 🟢 How do you show the errors of one field?

<details><summary>Answer</summary>

`<ValidationMessage For="() => model.Name" />`. → [Basics](basics.en.md)

</details>

## 3. 🟢 What class does a field with an error get?

<details><summary>Answer</summary>

`invalid` (and `aria-invalid="true"`). → [Basics](basics.en.md)

</details>

## 4. 🟡 What do you use to add the error "these dates are taken"?

<details><summary>Answer</summary>

`ValidationMessageStore`. → [Advanced](advanced.en.md)

</details>

## 5. 🟡 An asynchronous validation message appeared twice. Why?

<details><summary>Answer</summary>

The service ignores the `CancellationToken`: the cancelled validation added a message too. → [Advanced](advanced.en.md)

</details>

## 6. 🟡 Can you set both `Model` and `EditContext`?

<details><summary>Answer</summary>

No. → [Advanced](advanced.en.md)

</details>

## 7. 🔴 Why `FormName`?

<details><summary>Answer</summary>

To select the form on a static submit. → [Expert](expert.en.md)

</details>

## 8. 🔴 What does a POST from another site get in .NET 11?

<details><summary>Answer</summary>

400: automatic CSRF protection. → [Expert](expert.en.md)

</details>

## 9. 🔴 Find the bug

```csharp
[SupplyParameterFromForm] private Feedback? Input { get; set; }
protected override void OnInitialized() => Input = new();
```

<details><summary>Answer</summary>

The submitted data is overwritten; it should be `Input ??= new();`. → [Expert](expert.en.md)

</details>

## 10. 🔴 Open question: an order form with a list of lines accepts an empty line name. Why?

<details><summary>Key points of a good answer</summary>

- `DataAnnotationsValidator` without extra setup does not go into nested items.
- `AddValidation()` and `[ValidatableType]`, or your own check through `ValidationMessageStore`.

</details>
