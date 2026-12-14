---
title: "Blazor: формы — базовая теория"
lang: ru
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

# Blazor: формы — базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/)

**Пререквизиты:** [03 · Привязка данных и события](../03-data-binding-and-events/basics.ru.md) · **Время:** ~1,5 ч

## Зачем это нужно

Одного `@bind` мало: нужно не дать отправить неверные данные и объяснить пользователю, что не так.

## Модель и правила

**Код:** [`RegisterModel.cs`](code/Examples/RegisterModel.cs)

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

## Форма

**Код:** [`Ex01_Register.razor`](code/Examples/Ex01_Register.razor)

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

- `OnValidSubmit` вызывается, если ошибок нет, `OnInvalidSubmit` — если есть.
- `DataAnnotationsValidator` подключает проверку атрибутов. Без него атрибуты ничего не делают.
- `ValidationSummary` показывает все ошибки, `ValidationMessage For` — ошибки одного поля.
- Поле с ошибкой получает класс `invalid` и `aria-invalid="true"`, исправленное — `modified valid`.
- `InputNumber` при вводе не числа показывает `The Age field must be a number.` и не меняет модель.

## Ошибки новичка

- ❌ Забыть `DataAnnotationsValidator` → ✅ форма отправится с любыми данными.
- ❌ Использовать `<input @bind>` внутри `EditForm` → ✅ `InputText` и другие: только они сообщают `EditContext` об изменениях.
- ❌ `OnSubmit` вместе с `OnValidSubmit` → ✅ выберите один способ.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [FluentValidation](../../../csharp/libraries/fluentvalidation/overview.ru.md)

## Источники

- [Forms overview](https://learn.microsoft.com/aspnet/core/blazor/forms/?view=aspnetcore-11.0)
- [Input components](https://learn.microsoft.com/aspnet/core/blazor/forms/input-components?view=aspnetcore-11.0)
- [Validation](https://learn.microsoft.com/aspnet/core/blazor/forms/validation?view=aspnetcore-11.0)
