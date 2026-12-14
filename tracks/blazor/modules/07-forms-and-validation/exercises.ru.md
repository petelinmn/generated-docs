---
title: "Упражнения: формы и валидация"
lang: ru
track: blazor
kind: module
doc: exercises
slug: 07-forms-and-validation
part: 1
tags: [blazor, forms, validation, editcontext, data-annotations, antiforgery]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Упражнения: формы и валидация

🌐 **Русский** · [English](exercises.en.md)

> Код решений лежит в [code/solutions/](code/Solutions/).

## 1. 🟢 Форма входа

**Задача:** e-mail и пароль не короче 8 символов; событие только при верных данных.

**Ожидаемый результат:** пустая отправка показывает две ошибки.

<details><summary>Подсказка</summary>

`[EmailAddress]`, `[MinLength]`, `OnValidSubmit`.

</details>

<details><summary>Решение</summary>

```razor
@using System.ComponentModel.DataAnnotations

<EditForm Model="model" OnValidSubmit="() => OnLogin.InvokeAsync(model.Email)">
    <DataAnnotationsValidator />
    <InputText id="email" @bind-Value="model.Email" />
    <ValidationMessage For="() => model.Email" />
    <InputText id="password" type="password" @bind-Value="model.Password" />
    <ValidationMessage For="() => model.Password" />
    <button type="submit">Log in</button>
</EditForm>

@code {
    private sealed class Credentials
    {
        [Required, EmailAddress] public string Email { get; set; } = "";
        [Required, MinLength(8)] public string Password { get; set; } = "";
    }

    [Parameter] public EventCallback<string> OnLogin { get; set; }

    private readonly Credentials model = new();
}
```

Файл: [`S01_Login.razor`](code/Solutions/S01_Login.razor).

</details>

## 2. 🟡 Смена пароля

**Задача:** два поля должны совпадать.

**Ожидаемый результат:** `Passwords differ` у второго поля.

<details><summary>Подсказка</summary>

`ValidationMessageStore` и `OnSubmit`.

</details>

<details><summary>Решение</summary>

```razor
<EditForm EditContext="context" OnSubmit="Submit">
    <InputText id="first" type="password" @bind-Value="model.First" />
    <InputText id="second" type="password" @bind-Value="model.Second" />
    <ValidationMessage For="() => model.Second" />
    <button type="submit">Change</button>
</EditForm>
<p id="status">@status</p>

@code {
    private sealed class Passwords
    {
        public string First { get; set; } = "";
        public string Second { get; set; } = "";
    }

    private readonly Passwords model = new();
    private EditContext context = default!;
    private ValidationMessageStore messages = default!;
    private string status = "";

    protected override void OnInitialized()
    {
        context = new EditContext(model);
        messages = new ValidationMessageStore(context);
    }

    private void Submit()
    {
        messages.Clear();
        if (model.First != model.Second)
        {
            messages.Add(() => model.Second, "Passwords differ");
        }

        context.NotifyValidationStateChanged();
        status = context.GetValidationMessages().Any() ? "" : "changed";
    }
}
```

Файл: [`S02_ChangePassword.razor`](code/Solutions/S02_ChangePassword.razor).

</details>

## 3. 🟡 Поле «да/нет»

**Задача:** свой элемент ввода для `bool` на основе `<select>`.

**Ожидаемый результат:** работает с `@bind-Value` и получает CSS-классы формы.

<details><summary>Подсказка</summary>

`InputBase<bool>`.

</details>

<details><summary>Решение</summary>

```razor
@inherits InputBase<bool>

<select @attributes="AdditionalAttributes" class="@CssClass" @bind="CurrentValueAsString">
    <option value="yes">Yes</option>
    <option value="no">No</option>
</select>

@code {
    protected override string FormatValueAsString(bool value) => value ? "yes" : "no";

    protected override bool TryParseValueFromString(
        string? value, out bool result, out string validationErrorMessage)
    {
        result = value == "yes";
        validationErrorMessage = value is "yes" or "no" ? "" : "Choose yes or no";
        return value is "yes" or "no";
    }
}
```

Файл: [`S03_InputYesNo.razor`](code/Solutions/S03_InputYesNo.razor).

</details>
