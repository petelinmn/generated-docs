---
title: "Blazor: forms — advanced"
lang: en
track: blazor
kind: module
doc: advanced
slug: 07-forms-and-validation
part: 1
tags: [blazor, forms, validation, editcontext, data-annotations, antiforgery]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: forms — advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/)

## `EditContext` and your own errors

You can create `EditContext` yourself and add errors through a `ValidationMessageStore` — for checks across fields and server answers.

**Code:** [`Ex02_Dates.razor`](code/Examples/Ex02_Dates.razor)

```razor
<EditForm EditContext="context" OnSubmit="Submit">
    <InputDate id="from" @bind-Value="model.From" />
    <InputDate id="to" @bind-Value="model.To" />
    <ValidationMessage For="() => model.To" />
    <button type="submit">Book</button>
</EditForm>
<p id="status">@status</p>

@code {
    private sealed class Booking
    {
        public DateOnly From { get; set; } = new(2027, 1, 10);
        public DateOnly To { get; set; } = new(2027, 1, 12);
    }

    [Parameter] public Func<bool> ServerAccepts { get; set; } = () => true;

    private readonly Booking model = new();
    private EditContext context = default!;
    private ValidationMessageStore messages = default!;
    private string status = "";

    protected override void OnInitialized()
    {
        context = new EditContext(model);
        messages = new ValidationMessageStore(context);
        context.OnFieldChanged += (_, e) => messages.Clear(e.FieldIdentifier);
    }

    private void Submit()
    {
        messages.Clear();
        if (model.To <= model.From)
        {
            messages.Add(() => model.To, "End must be after start");
        }
        else if (!ServerAccepts())
        {
            messages.Add(() => model.To, "These dates are taken");
        }

        var valid = context.Validate();
        status = valid ? "booked" : "not booked";
    }
}
```

Errors from your own store do not disappear by themselves: here they are cleared when a field changes and before every submit.

## Tracking changes

**Code:** [`Ex03_Modified.razor`](code/Examples/Ex03_Modified.razor)

```razor
<EditForm EditContext="context">
    <InputText id="title" @bind-Value="model.Title" />
    <button type="submit" disabled="@(!context.IsModified())">Save</button>
</EditForm>

@code {
    private sealed class Note
    {
        public string Title { get; set; } = "draft";
    }

    private readonly Note model = new();
    private EditContext context = default!;

    protected override void OnInitialized() => context = new EditContext(model);
}
```

`IsModified()` tells whether the user touched any field; `IsModified(field)` a particular one.

## Asynchronous validation

Since .NET 11 `DataAnnotationsValidator` runs `AsyncValidationAttribute`, and submitting the form waits for the result.

**Code:** [`FreeNameAttribute.cs`](code/Examples/FreeNameAttribute.cs), [`Ex04_SignUp.razor`](code/Examples/Ex04_SignUp.razor)

```csharp
using System.ComponentModel.DataAnnotations;

namespace Examples;

public interface INameDirectory
{
    Task<bool> IsTakenAsync(string name, CancellationToken cancellationToken);
}

public sealed class FreeNameAttribute : AsyncValidationAttribute
{
    protected override async Task<ValidationResult?> IsValidAsync(
        object? value, ValidationContext context, CancellationToken cancellationToken)
    {
        var directory = (INameDirectory)context.GetService(typeof(INameDirectory))!;
        return await directory.IsTakenAsync(value as string ?? "", cancellationToken)
            ? new ValidationResult("This name is taken", [context.MemberName!])
            : ValidationResult.Success;
    }

    // The synchronous path must not silently accept the value.
    protected override ValidationResult? IsValid(object? value, ValidationContext context) =>
        throw new NotSupportedException("Use asynchronous validation.");
}

public sealed class SignUpModel
{
    [Required, FreeName]
    public string UserName { get; set; } = "";
}
```

```razor
<EditForm Model="model" OnValidSubmit="() => created = true">
    <DataAnnotationsValidator />
    <InputText id="user" @bind-Value="model.UserName" />
    <ValidationMessage For="() => model.UserName" />
    <button type="submit">Sign up</button>
</EditForm>
<p id="status">@(created ? "created" : "")</p>

@code {
    private readonly SignUpModel model = new();
    private bool created;
}
```

- While a field is being validated it has the `pending` class; `EditContext.IsValidationPending(field)` lets you show an indicator.
- Pass the `cancellationToken` on. If the service ignores it, a cancelled validation still adds its message — on a quick submit it appears twice.
- The service is taken from DI through `ValidationContext`.

## Best practices

- A separate form model (view model), not an entity.
- The checks are repeated on the server.
- Show server errors next to the field they belong to.
- Keep asynchronous checks cheap and cancellable.

## Common mistakes

- ❌ `Model` and `EditContext` at the same time → ✅ only one of them.
- ❌ Creating a new model on every render → ✅ a component field.
- ❌ Adding an error outside a submit and not updating the screen → ✅ `NotifyValidationStateChanged()`.

## Related materials

- [Expert](expert.en.md)
- [C#: async/await](../../../csharp/modules/10-async-await/overview.en.md)

## Sources

- [Validation](https://learn.microsoft.com/aspnet/core/blazor/forms/validation?view=aspnetcore-11.0)
- [What's new in ASP.NET Core in .NET 11](https://learn.microsoft.com/aspnet/core/release-notes/aspnetcore-11)
