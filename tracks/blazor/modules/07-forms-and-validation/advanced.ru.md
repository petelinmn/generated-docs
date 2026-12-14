---
title: "Blazor: формы — продвинутая теория"
lang: ru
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

# Blazor: формы — продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/)

## `EditContext` и свои ошибки

`EditContext` можно создать самому и добавлять ошибки через `ValidationMessageStore` — для проверок между полями и ответов сервера.

**Код:** [`Ex02_Dates.razor`](code/Examples/Ex02_Dates.razor)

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

Ошибки из своего хранилища сами не исчезают: здесь они очищаются при изменении поля и перед каждой отправкой.

## Отслеживание изменений

**Код:** [`Ex03_Modified.razor`](code/Examples/Ex03_Modified.razor)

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

`IsModified()` отвечает, трогал ли пользователь хоть одно поле; `IsModified(field)` — конкретное.

## Асинхронная проверка

С .NET 11 `DataAnnotationsValidator` выполняет `AsyncValidationAttribute`, а отправка формы дожидается результата.

**Код:** [`FreeNameAttribute.cs`](code/Examples/FreeNameAttribute.cs), [`Ex04_SignUp.razor`](code/Examples/Ex04_SignUp.razor)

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

- Пока проверка поля идёт, у него есть класс `pending`; `EditContext.IsValidationPending(field)` позволяет показать индикатор.
- Передавайте `cancellationToken` дальше. Если сервис его игнорирует, отменённая проверка всё равно допишет своё сообщение — при быстрой отправке оно появится дважды.
- Сервис берётся из DI через `ValidationContext`.

## Лучшие практики

- Отдельная модель формы (view model), а не сущность.
- Проверки повторяются на сервере.
- Ошибки сервера показывайте у поля, к которому они относятся.
- Асинхронные проверки делайте дешёвыми и отменяемыми.

## Частые ошибки

- ❌ Одновременно `Model` и `EditContext` → ✅ только одно из двух.
- ❌ Создавать новую модель при каждой отрисовке → ✅ поле компонента.
- ❌ Добавить ошибку и не обновить экран вне отправки → ✅ `NotifyValidationStateChanged()`.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [C#: async/await](../../../csharp/modules/10-async-await/overview.ru.md)

## Источники

- [Validation](https://learn.microsoft.com/aspnet/core/blazor/forms/validation?view=aspnetcore-11.0)
- [What's new in ASP.NET Core in .NET 11](https://learn.microsoft.com/aspnet/core/release-notes/aspnetcore-11)
