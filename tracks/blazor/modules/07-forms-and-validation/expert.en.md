---
title: "Blazor: forms — expert"
lang: en
track: blazor
kind: module
doc: expert
slug: 07-forms-and-validation
part: 1
tags: [blazor, forms, validation, editcontext, data-annotations, antiforgery]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: forms — expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/)

## Under the hood

`EditForm` passes the `EditContext` as a cascading value. Fields based on `InputBase<T>` register changes by `FieldIdentifier` (the model object and the property name) and take CSS classes from there. Validators subscribe to the events of the context and each puts errors into its own store.

## A custom input

**Code:** [`Ex05_InputHex.razor`](code/Examples/Ex05_InputHex.razor), [`Ex05_Color.razor`](code/Examples/Ex05_Color.razor)

```razor
@inherits InputBase<int>

<input @attributes="AdditionalAttributes" class="@CssClass" @bind="CurrentValueAsString" />

@code {
    protected override string FormatValueAsString(int value) => value.ToString("X");

    protected override bool TryParseValueFromString(
        string? value, out int result, out string validationErrorMessage)
    {
        if (int.TryParse(value, System.Globalization.NumberStyles.HexNumber, null, out result))
        {
            validationErrorMessage = "";
            return true;
        }

        validationErrorMessage = $"{DisplayName ?? FieldIdentifier.FieldName} must be a hex number";
        return false;
    }
}
```

```razor
<EditForm Model="model">
    <Ex05_InputHex id="color" @bind-Value="model.Color" DisplayName="Color" />
    <ValidationMessage For="() => model.Color" />
</EditForm>
<p id="value">@model.Color</p>

@code {
    private sealed class Paint
    {
        public int Color { get; set; } = 255;
    }

    private readonly Paint model = new();
}
```

`InputBase<T>` provides `CurrentValue`, `CurrentValueAsString`, `CssClass`, context notifications and parsing errors. You only describe the conversion to a string and back. With `zz` the model stays as it was and the field gets `Color must be a hex number`.

## Static forms

**Code:** [`Ex06_Feedback.razor`](code/Examples/Ex06_Feedback.razor), [`Ex06_App.razor`](code/Examples/Ex06_App.razor), [`Ex06_Host.cs`](code/Examples/Ex06_Host.cs)

```razor
@page "/feedback"

<EditForm Model="Input" FormName="feedback" OnValidSubmit="() => sent = true" Enhance>
    <DataAnnotationsValidator />
    <InputText @bind-Value="Input!.Text" />
    <ValidationMessage For="() => Input!.Text" />
    <button type="submit">Send</button>
</EditForm>
@if (sent)
{
    <p id="sent">Thanks: @Input!.Text</p>
}

@code {
    public sealed class Feedback
    {
        [System.ComponentModel.DataAnnotations.Required]
        public string? Text { get; set; }
    }

    [SupplyParameterFromForm] private Feedback? Input { get; set; }

    private bool sent;

    // The model is created only when the request did not bring one.
    protected override void OnInitialized() => Input ??= new();
}
```

```razor
<!DOCTYPE html>
<html lang="en">
<body>
    <Router AppAssembly="typeof(Ex06_App).Assembly">
        <Found Context="routeData">
            <RouteView RouteData="routeData" />
        </Found>
    </Router>
</body>
</html>
```

```csharp
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Examples;

public static class Ex06_Host
{
    public static async Task<(WebApplication App, Uri Address)> StartAsync()
    {
        var builder = WebApplication.CreateBuilder();
        builder.Logging.ClearProviders();
        builder.WebHost.UseUrls("http://127.0.0.1:0");
        builder.Services.AddRazorComponents();

        var app = builder.Build();
        app.MapRazorComponents<Ex06_App>();
        await app.StartAsync();

        var address = app.Services.GetRequiredService<IServer>()
            .Features.Get<IServerAddressesFeature>()!.Addresses.First();
        return (app, new Uri(address));
    }
}
```

- `FormName` is required: by the hidden `_handler` field the server learns which form was submitted.
- `[SupplyParameterFromForm]` fills the model from the request.
- `Enhance` submits the form with a request and applies the response to the page without a reload.
- Since .NET 11 CSRF protection is on automatically and checks where the request comes from: a POST with `Sec-Fetch-Site: cross-site` gets 400. `app.UseAntiforgery()` is no longer required.
- The `DataAnnotationsValidator` rules are sent to the browser (`<blazor-client-validation-data>`), and an error is visible without submitting. The server still validates itself.

## Reference

| Component or type | Purpose |
|---|---|
| `EditForm` (`Model`, `EditContext`, `OnSubmit`, `OnValidSubmit`, `OnInvalidSubmit`, `FormName`, `Enhance`) | the form |
| `InputText`, `InputTextArea`, `InputNumber<T>`, `InputDate<T>`, `InputCheckbox`, `InputSelect<T>`, `InputRadioGroup<T>`, `InputFile` | inputs |
| `DataAnnotationsValidator` | attribute validation |
| `ValidationSummary`, `ValidationMessage<T>` | error output |
| `EditContext` | `Validate`, `ValidateAsync`, `IsModified`, `OnFieldChanged`, `NotifyValidationStateChanged` |
| `ValidationMessageStore` | your own errors |
| `InputBase<T>` | the base of custom inputs |

## Gotchas

### Gotcha: nested objects are not validated

The classic `DataAnnotationsValidator` looks only at top-level properties. For nested objects and collections there is the .NET 10+ validation (`AddValidation()` and `[ValidatableType]`), whose types are declared in `.cs` files.

### Gotcha: the synchronous path of an asynchronous attribute

An `AsyncValidationAttribute` has to do something in `IsValid` too. Returning success silently lets `Validate()` pass a wrong value — that is why the example throws.

### Gotcha: a static form loses its model

Creating the model unconditionally in `OnInitialized` overwrites what came from the request. Use `??=`.

## Trade-offs and alternatives

- **DataAnnotations or FluentValidation.** Attributes are simple and built in; complex rules are nicer in validator code.
- **An interactive or a static form.** A static one needs neither a connection nor WebAssembly, but every action is a request.

## Interview questions

**1. Why is `EditForm` better than `<form>`?**

<details><summary>Answer</summary>

It gives `EditContext`, validation, field state and works both interactively and statically.

</details>

**2. What does `EditContext` keep?**

<details><summary>Answer</summary>

The model, modified fields, validation messages and events.

</details>

**3. How do you attach a server error to a field?**

<details><summary>Answer</summary>

`ValidationMessageStore.Add` and `NotifyValidationStateChanged`.

</details>

**4. How do you make a custom input?**

<details><summary>Answer</summary>

Derive from `InputBase<T>` and implement string parsing.

</details>

**5. Why `FormName`?**

<details><summary>Answer</summary>

To find the right form on a static submit.

</details>

**6. What does `Enhance` do?**

<details><summary>Answer</summary>

It submits the form without a full page reload.

</details>

**7. Is client validation enough?**

<details><summary>Answer</summary>

No: a request can be sent bypassing the UI.

</details>

**8. What changed in validation in .NET 11?**

<details><summary>Answer</summary>

Asynchronous validation in forms and client validation for static forms.

</details>

**9. How does `OnSubmit` differ from `OnValidSubmit`?**

<details><summary>Answer</summary>

`OnSubmit` is always called, you run validation yourself.

</details>

**10. How are forms protected from CSRF?**

<details><summary>Answer</summary>

In .NET 11 the origin of the request is checked automatically.

</details>

## Related materials

- Next: 08 · Render modes — see the [roadmap](../../overview.en.md)
- [JWT authentication](../../../csharp/recipes/jwt-auth/overview.en.md)

## Sources

- [Forms binding](https://learn.microsoft.com/aspnet/core/blazor/forms/binding?view=aspnetcore-11.0)
- [Validation](https://learn.microsoft.com/aspnet/core/blazor/forms/validation?view=aspnetcore-11.0)
- [What's new in ASP.NET Core in .NET 11](https://learn.microsoft.com/aspnet/core/release-notes/aspnetcore-11)
