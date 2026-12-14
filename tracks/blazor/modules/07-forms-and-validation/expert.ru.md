---
title: "Blazor: формы — экспертная теория"
lang: ru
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

# Blazor: формы — экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/)

## Под капотом

`EditForm` передаёт `EditContext` каскадным значением. Поля на основе `InputBase<T>` регистрируют по `FieldIdentifier` (объект модели и имя свойства) изменения и берут оттуда CSS-классы. Валидаторы подписываются на события контекста и складывают ошибки каждый в своё хранилище.

## Свой элемент ввода

**Код:** [`Ex05_InputHex.razor`](code/Examples/Ex05_InputHex.razor), [`Ex05_Color.razor`](code/Examples/Ex05_Color.razor)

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

`InputBase<T>` даёт `CurrentValue`, `CurrentValueAsString`, `CssClass`, уведомления контекста и ошибки разбора. Нужно описать только преобразование в строку и обратно. При вводе `zz` модель остаётся прежней, а у поля появляется `Color must be a hex number`.

## Статические формы

**Код:** [`Ex06_Feedback.razor`](code/Examples/Ex06_Feedback.razor), [`Ex06_App.razor`](code/Examples/Ex06_App.razor), [`Ex06_Host.cs`](code/Examples/Ex06_Host.cs)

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

- `FormName` обязателен: по скрытому полю `_handler` сервер понимает, какую форму отправили.
- `[SupplyParameterFromForm]` заполняет модель из запроса.
- `Enhance` отправляет форму запросом и накладывает ответ на страницу без перезагрузки.
- С .NET 11 защита от CSRF включена автоматически и проверяет происхождение запроса: POST с `Sec-Fetch-Site: cross-site` получает 400. `app.UseAntiforgery()` больше не обязателен.
- Правила `DataAnnotationsValidator` передаются в браузер (`<blazor-client-validation-data>`), и ошибка видна без отправки. Сервер всё равно проверяет сам.

## Справочник

| Компонент или тип | Назначение |
|---|---|
| `EditForm` (`Model`, `EditContext`, `OnSubmit`, `OnValidSubmit`, `OnInvalidSubmit`, `FormName`, `Enhance`) | форма |
| `InputText`, `InputTextArea`, `InputNumber<T>`, `InputDate<T>`, `InputCheckbox`, `InputSelect<T>`, `InputRadioGroup<T>`, `InputFile` | поля |
| `DataAnnotationsValidator` | проверка атрибутов |
| `ValidationSummary`, `ValidationMessage<T>` | вывод ошибок |
| `EditContext` | `Validate`, `ValidateAsync`, `IsModified`, `OnFieldChanged`, `NotifyValidationStateChanged` |
| `ValidationMessageStore` | свои ошибки |
| `InputBase<T>` | основа своих полей |

## Подвохи

### Подвох: вложенные объекты не проверяются

Классический `DataAnnotationsValidator` смотрит только свойства верхнего уровня. Для вложенных объектов и коллекций есть проверка .NET 10+ (`AddValidation()` и `[ValidatableType]`), типы для которой объявляют в `.cs`-файлах.

### Подвох: синхронный путь асинхронного атрибута

`AsyncValidationAttribute` обязан что-то делать и в `IsValid`. Если молча вернуть успех, вызов `Validate()` пропустит неверное значение — поэтому пример бросает исключение.

### Подвох: статическая форма теряет модель

Если создавать модель безусловно в `OnInitialized`, она затрёт то, что пришло из запроса. Нужно `??=`.

## Компромиссы и альтернативы

- **DataAnnotations или FluentValidation.** Атрибуты просты и встроены; сложные правила удобнее в коде валидатора.
- **Интерактивная или статическая форма.** Статическая не требует соединения и WebAssembly, но каждое действие — запрос.

## Вопросы с собеседований

**1. Чем `EditForm` лучше `<form>`?**

<details><summary>Ответ</summary>

Даёт `EditContext`, проверку, состояние полей и работу и интерактивно, и статически.

</details>

**2. Что хранит `EditContext`?**

<details><summary>Ответ</summary>

Модель, изменённые поля, сообщения проверки и события.

</details>

**3. Как добавить ошибку сервера к полю?**

<details><summary>Ответ</summary>

`ValidationMessageStore.Add` и `NotifyValidationStateChanged`.

</details>

**4. Как сделать свой элемент ввода?**

<details><summary>Ответ</summary>

Наследовать `InputBase<T>` и реализовать разбор строки.

</details>

**5. Зачем `FormName`?**

<details><summary>Ответ</summary>

Чтобы при статической отправке найти нужную форму.

</details>

**6. Что делает `Enhance`?**

<details><summary>Ответ</summary>

Отправляет форму без полной перезагрузки страницы.

</details>

**7. Достаточно ли клиентской проверки?**

<details><summary>Ответ</summary>

Нет: запрос можно отправить в обход интерфейса.

</details>

**8. Что изменилось в проверке в .NET 11?**

<details><summary>Ответ</summary>

Асинхронные проверки в формах и клиентская проверка для статических форм.

</details>

**9. Чем `OnSubmit` отличается от `OnValidSubmit`?**

<details><summary>Ответ</summary>

`OnSubmit` вызывается всегда, проверку запускаете сами.

</details>

**10. Как защищаются формы от CSRF?**

<details><summary>Ответ</summary>

В .NET 11 автоматически проверяется происхождение запроса.

</details>

## Связанные материалы

- Дальше: 08 · Режимы отрисовки — в [дорожной карте](../../overview.ru.md)
- [JWT-аутентификация](../../../csharp/recipes/jwt-auth/overview.ru.md)

## Источники

- [Forms binding](https://learn.microsoft.com/aspnet/core/blazor/forms/binding?view=aspnetcore-11.0)
- [Validation](https://learn.microsoft.com/aspnet/core/blazor/forms/validation?view=aspnetcore-11.0)
- [What's new in ASP.NET Core in .NET 11](https://learn.microsoft.com/aspnet/core/release-notes/aspnetcore-11)
