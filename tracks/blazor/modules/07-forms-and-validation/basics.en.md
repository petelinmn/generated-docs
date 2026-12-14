---
title: "Blazor: forms — basics"
lang: en
track: blazor
kind: module
doc: basics
slug: 07-forms-and-validation
part: 1
tags: [blazor, forms, validation, editcontext, data-annotations, antiforgery]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: forms — basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/)

**Prerequisites:** [03 · Data binding and events](../03-data-binding-and-events/basics.en.md) · **Time:** ~1.5 h

## Why it matters

`@bind` alone is not enough: wrong data must not be submitted, and the user must be told what is wrong.

## The model and the rules

**Code:** [`RegisterModel.cs`](code/Examples/RegisterModel.cs)

```csharp
using System.ComponentModel.DataAnnotations;

namespace Examples;

public sealed class RegisterModel
{
    [Required(ErrorMessage = "Name is required"), StringLength(20, MinimumLength = 2)]
    public string Name { get; set; } = "";

    [Range(18, 120, ErrorMessage = "Age must be 18-120")]
    public int Age { get; set; } = 18;

    [Required(ErrorMessage = "Choose a plan")]
    public string? Plan { get; set; }

    [Range(typeof(bool), "true", "true", ErrorMessage = "Accept the terms")]
    public bool Accept { get; set; }
}
```

## The form

**Code:** [`Ex01_Register.razor`](code/Examples/Ex01_Register.razor)

```razor
<EditForm Model="model" OnValidSubmit="Save" OnInvalidSubmit='() => status = "fix errors"'>
    <DataAnnotationsValidator />
    <ValidationSummary />

    <label>Name <InputText id="name" @bind-Value="model.Name" /></label>
    <ValidationMessage For="() => model.Name" />

    <label>Age <InputNumber id="age" @bind-Value="model.Age" /></label>

    <label>Plan
        <InputSelect id="plan" @bind-Value="model.Plan">
            <option value="">-</option>
            <option value="free">Free</option>
            <option value="pro">Pro</option>
        </InputSelect>
    </label>

    <label><InputCheckbox id="accept" @bind-Value="model.Accept" /> I accept</label>

    <button type="submit">Register</button>
</EditForm>
<p id="status">@status</p>

@code {
    private readonly RegisterModel model = new();
    private string status = "";

    private void Save() => status = $"saved {model.Name}, {model.Age}, {model.Plan}";
}
```

- `OnValidSubmit` is called when there are no errors, `OnInvalidSubmit` when there are.
- `DataAnnotationsValidator` turns on attribute validation. Without it the attributes do nothing.
- `ValidationSummary` shows all errors, `ValidationMessage For` the errors of one field.
- A field with an error gets the `invalid` class and `aria-invalid="true"`, a corrected one `modified valid`.
- `InputNumber` shows `The Age field must be a number.` when something else is typed and does not change the model.

## Beginner mistakes

- ❌ Forgetting `DataAnnotationsValidator` → ✅ the form is submitted with any data.
- ❌ Using `<input @bind>` inside `EditForm` → ✅ `InputText` and friends: only they tell `EditContext` about changes.
- ❌ `OnSubmit` together with `OnValidSubmit` → ✅ choose one way.

## Related materials

- Next: [advanced](advanced.en.md)
- [FluentValidation](../../../csharp/libraries/fluentvalidation/overview.en.md)

## Sources

- [Forms overview](https://learn.microsoft.com/aspnet/core/blazor/forms/?view=aspnetcore-11.0)
- [Input components](https://learn.microsoft.com/aspnet/core/blazor/forms/input-components?view=aspnetcore-11.0)
- [Validation](https://learn.microsoft.com/aspnet/core/blazor/forms/validation?view=aspnetcore-11.0)
