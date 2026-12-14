---
title: "Привязка и валидация: экспертная теория"
lang: ru
track: aspnet-core
kind: module
doc: expert
slug: 06-binding-and-validation
part: 1
tags: [aspnet-core, model-binding, validation, problem-details]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Привязка и валидация: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

`AddValidation()` регистрирует фильтр конечной точки. Генератор исходного кода при компиляции находит типы параметров и строит описания их свойств с атрибутами; фильтр обходит граф объектов после привязки. MVC использует свою подсистему: `ModelState` и провайдеры метаданных.

```mermaid
flowchart LR
    B[Binding] --> A[Property attributes] --> T[Type attributes] --> I[IValidatableObject] --> H[Handler]
```

## Справочник

| Что | Как |
|---|---|
| включить | `AddValidation()` |
| отключить для конечной точки | `.DisableValidation()` |
| пропустить тип или член | `[SkipValidation]` |
| включить тип вне сигнатур | `[ValidatableType]` |
| локализация | `AddLocalization()` перед `AddValidation()` |

В .NET 11 добавлены асинхронная валидация, локализация сообщений (`ValidationOptions.LocalizerProvider`), а `ValidatableType` и `SkipValidation` перестали быть экспериментальными.

## Подвохи

### Порядок этапов

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
using System.ComponentModel.DataAnnotations;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddValidation();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapPost("/p", (Period p) => "ok");

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
var r = await http.PostAsJsonAsync("/p", new { from = 5, to = 1, note = "" });
Console.WriteLine(await r.Content.ReadAsStringAsync());
await app.StopAsync();

public record Period(int From, int To, [Required] string Note) : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (From > To) yield return new ValidationResult("From must not exceed To", [nameof(From)]);
    }
}
```

```text
{"title":"One or more validation errors occurred.","status":400,"errors":{"Note":["The Note field is required."]}}
```

Пока есть ошибки свойств, `Validate` не вызывается: клиент увидит вторую ошибку только после исправления первой.

### Отсутствующее значение

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
using System.ComponentModel.DataAnnotations;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddValidation();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapPost("/pay", (Payment p) => $"amount={p.Amount} email={p.Email ?? "null"}");

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
var r = await http.PostAsJsonAsync("/pay", new { });
Console.WriteLine($"{(int)r.StatusCode} {await r.Content.ReadAsStringAsync()}");
await app.StopAsync();

public record Payment([Range(0, 100)] int Amount, [EmailAddress] string? Email);
```

```text
200 amount=0 email=null
```

Отсутствующее число стало нулём и прошло диапазон, а `[EmailAddress]` пропускает `null`. Обязательность задают отдельно.

## Компромиссы и альтернативы

- DataAnnotations кратки, но сложные условные правила в них неудобны.
- [FluentValidation](../../../csharp/libraries/fluentvalidation/overview.ru.md) выразительнее и тестируется отдельно.
- Инварианты домена должны защищать сами доменные типы, а не только граница HTTP.

## Вопросы с собеседований

**1. Привязка и валидация — в чём разница?**

<details><summary>Ответ</summary>

Привязка создаёт объект из запроса, валидация проверяет его значения.

</details>

**2. Как включить валидацию в Minimal API?**

<details><summary>Ответ</summary>

`builder.Services.AddValidation()`.

</details>

**3. Что такое ProblemDetails?**

<details><summary>Ответ</summary>

Стандартный JSON-формат описания ошибки (RFC 9457).

</details>

**4. Как проверить связь двух полей?**

<details><summary>Ответ</summary>

`IValidatableObject` или атрибут на типе.

</details>

**5. Почему `[Required]` на `int` не работает?**

<details><summary>Ответ</summary>

Отсутствие превращается в `0`.

</details>

**6. Что такое mass assignment?**

<details><summary>Ответ</summary>

Клиент задаёт поля, которые менять не должен, потому что они есть в модели привязки.

</details>

**7. Достаточно ли проверки уникальности в валидаторе?**

<details><summary>Ответ</summary>

Нет: нужна гарантия в базе.

</details>

**8. Какой код ответа при ошибке валидации?**

<details><summary>Ответ</summary>

`400`; некоторые API выбирают `422`, главное — единообразие.

</details>

**9. Зачем валидировать на сервере, если есть клиент?**

<details><summary>Ответ</summary>

Клиент можно обойти.

</details>

**10. Что нового в .NET 11?**

<details><summary>Ответ</summary>

Асинхронные проверки и локализация сообщений.

</details>

## Шпаргалка

| Задача | Решение |
|---|---|
| поле обязательно | `[Required]`, для чисел `int?` |
| связь полей | `IValidatableObject` |
| проверка с I/O | `AsyncValidationAttribute` |
| свой ответ об ошибке | `TypedResults.ValidationProblem` |

## Связанные материалы

- [Валидация ввода и инъекции](../../../application-security/modules/02-injection/overview.ru.md)

## Источники

- [ASP.NET Core: Model validation](https://learn.microsoft.com/en-us/aspnet/core/mvc/models/validation?view=aspnetcore-11.0)
- [RFC 9457: Problem Details for HTTP APIs](https://www.rfc-editor.org/rfc/rfc9457)
