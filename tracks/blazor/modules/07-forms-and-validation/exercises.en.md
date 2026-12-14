---
title: "Exercises: forms and validation"
lang: en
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

# Exercises: forms and validation

🌐 [Русский](exercises.ru.md) · **English**

> The solution code is in [code/solutions/](code/Solutions/).

## 1. 🟢 A login form

**Task:** an e-mail and a password of at least 8 characters; the event only for valid data.

**Expected result:** an empty submit shows two errors.

<details><summary>Hint</summary>

`[EmailAddress]`, `[MinLength]`, `OnValidSubmit`.

</details>

<details><summary>Solution</summary>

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

File: [`S01_Login.razor`](code/Solutions/S01_Login.razor).

</details>

## 2. 🟡 A password change

**Task:** two fields must match.

**Expected result:** `Passwords differ` at the second field.

<details><summary>Hint</summary>

`ValidationMessageStore` and `OnSubmit`.

</details>

<details><summary>Solution</summary>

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

File: [`S02_ChangePassword.razor`](code/Solutions/S02_ChangePassword.razor).

</details>

## 3. 🟡 A yes/no field

**Task:** a custom input for `bool` based on `<select>`.

**Expected result:** works with `@bind-Value` and gets the form CSS classes.

<details><summary>Hint</summary>

`InputBase<bool>`.

</details>

<details><summary>Solution</summary>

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

File: [`S03_InputYesNo.razor`](code/Solutions/S03_InputYesNo.razor).

</details>
