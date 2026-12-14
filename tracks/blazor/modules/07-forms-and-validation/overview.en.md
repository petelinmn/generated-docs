---
title: "Blazor: forms and validation"
lang: en
track: blazor
kind: module
doc: overview
slug: 07-forms-and-validation
part: 1
levels: [1, 2, 3, 4, 5]
tags: [blazor, forms, validation, editcontext, data-annotations, antiforgery]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: forms and validation

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

`EditForm` connects a model, input fields and validation. `EditContext` keeps track of what changed and which errors there are. The same forms work without interactivity too — as an ordinary HTML submit.

## Key ideas

- `EditForm` + `InputText`, `InputNumber`, `InputSelect`, `InputCheckbox`, `InputDate`.
- `DataAnnotationsValidator` checks the model attributes; `ValidationSummary` and `ValidationMessage` show errors.
- `ValidationMessageStore` is for your own errors: across fields or from the server.
- Asynchronous validation (`AsyncValidationAttribute`) is supported since .NET 11.
- A custom input is a descendant of `InputBase<T>`.
- A static form: `FormName` and `[SupplyParameterFromForm]`.

## Minimal example

```razor
<EditForm Model="model" OnValidSubmit="Save">
    <DataAnnotationsValidator />
    <InputText @bind-Value="model.Name" />
    <ValidationMessage For="() => model.Name" />
    <button type="submit">Save</button>
</EditForm>
```

## When to use and when not

- ✅ `EditForm` for any input with validation.
- ✅ Repeat the checks on the server: client validation protects convenience only.
- ❌ Binding a form directly to a database entity.
- ❌ Writing a custom input when the built-in ones are enough.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | `EditForm`, built-in inputs, DataAnnotations |
| [2. Advanced](advanced.en.md) | `EditContext`, custom errors, asynchronous validation |
| [3. Expert](expert.en.md) | `InputBase`, static forms, reference, gotchas |
| [4. Quiz](quiz.en.md) and [exercises](exercises.en.md) | 10 questions and 3 tasks |
| [5. Runnable examples](code/Examples/) | components and [solutions](code/Solutions/) |
| 6. Tests | `/learn blazor 07 level 6` |

## Related materials

- Prerequisites: [03 · Data binding and events](../03-data-binding-and-events/overview.en.md)
- Next: [08 · Render modes](../08-render-modes/overview.en.md)
- [FluentValidation](../../../csharp/libraries/fluentvalidation/overview.en.md) — validation on the server
- [React: forms](../../../react/modules/05-forms/overview.en.md)
- [MudBlazor](../../libraries/mudblazor/overview.en.md)
