---
title: "Blazor: безопасность — продвинутая теория"
lang: ru
track: blazor
kind: module
doc: advanced
slug: 18-security
part: 3
tags: [blazor, security, xss, csrf, content-security-policy, authorization]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: безопасность — продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/)

## Ссылки из пользовательских данных

Кодирование не спасает от опасной схемы: `javascript:alert(1)` — это обычный текст, и Blazor поместит его в `href` как есть. Нужен список разрешённого:

**Код:** [`Ex02_SafeUrl.cs`](code/Examples/Ex02_SafeUrl.cs), [`Ex02_Link.razor`](code/Examples/Ex02_Link.razor)

```csharp
namespace Examples;

public static class Ex02_SafeUrl
{
    // An allow list: everything that is not http(s) is rejected, including javascript: and data:.
    public static string? ForLink(string? input) =>
        Uri.TryCreate(input, UriKind.Absolute, out var uri)
        && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)
            ? uri.AbsoluteUri
            : null;
}
```

```razor
<a id="unsafe" href="@Address">as entered</a>

@if (Ex02_SafeUrl.ForLink(Address) is { } url)
{
    <a id="safe" href="@url" rel="noopener noreferrer">checked</a>
}

@code {
    [Parameter] public string Address { get; set; } = "";
}
```

| Введено | Ссылка «checked» |
|---|---|
| `https://example.com/a b` | `https://example.com/a%20b` |
| `javascript:alert(1)` | нет |
| `data:text/html,x` | нет |

То же относится к `NavigationManager.NavigateTo`: адрес возврата из параметра URL проверяют, чтобы не получить открытое перенаправление (open redirect), см. [упражнение 1](exercises.ru.md).

## Права рядом с данными

Интерфейс может скрыть кнопку, но решение принимает тот код, который меняет данные:

**Код:** [`Ex03_Documents.cs`](code/Examples/Ex03_Documents.cs)

```csharp
using System.Security.Claims;

namespace Examples;

public sealed record Ex03_Document(int Id, string Owner, string Title);

public sealed class Ex03_DocumentService
{
    private readonly List<Ex03_Document> documents = [new(1, "alice", "Report"), new(2, "bob", "Notes")];

    public IReadOnlyList<Ex03_Document> All => documents;

    public bool Delete(int id, ClaimsPrincipal user)
    {
        var document = documents.Find(d => d.Id == id);
        if (document is null || document.Owner != user.Identity?.Name)
        {
            return false;
        }
        return documents.Remove(document);
    }
}
```

Даже если пользователь `alice` вызовет удаление чужого документа, метод вернёт `false`.

## Лишние поля (overposting)

Нельзя связывать форму с сущностью целиком: подделанный запрос может заполнить поле, которого нет на экране.

**Код:** [`Ex04_Account.cs`](code/Examples/Ex04_Account.cs), [`Ex04_Profile.razor`](code/Examples/Ex04_Profile.razor)

```csharp
using System.ComponentModel.DataAnnotations;

namespace Examples;

public sealed class Ex04_Account
{
    public string Name { get; set; } = "";
    public bool IsAdmin { get; set; }
}

public sealed class Ex04_ProfileInput
{
    [Required, StringLength(50)]
    public string Name { get; set; } = "";
}
```

```razor
<EditForm Model="input" OnValidSubmit="Save">
    <DataAnnotationsValidator />
    <InputText id="name" @bind-Value="input.Name" />
    <button type="submit">save</button>
    <ValidationSummary />
</EditForm>

@code {
    [Parameter, EditorRequired] public Ex04_Account Account { get; set; } = default!;

    private readonly Ex04_ProfileInput input = new();

    protected override void OnInitialized() => input.Name = Account.Name;

    // Only the fields listed here are copied; IsAdmin cannot come from the form.
    private void Save() => Account.Name = input.Name;
}
```

## CSRF

Подделка межсайтовых запросов (cross-site request forgery) — отправка запроса от имени пользователя с чужого сайта. Для форм Blazor Web App есть встроенная защита; в .NET 11 она проверяет происхождение запроса и без явного `UseAntiforgery`: POST с `Sec-Fetch-Site: cross-site` получает 400 (см. [формы](../07-forms-and-validation/expert.ru.md)). Свои минимальные API с cookie защищайте так же осознанно.

## Лучшие практики

- Проверяйте данные на сервере, даже если проверили в браузере.
- Ограничивайте длину строк и размер загружаемых файлов.
- Ограничивайте частоту дорогих действий ([упражнение 2](exercises.ru.md)).

## Частые ошибки

- `href` из базы без проверки схемы.
- `NavigateTo(returnUrl)` без проверки.
- Привязка формы к сущности базы.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [Формы и валидация](../07-forms-and-validation/overview.ru.md)

## Источники

- [Threat mitigation](https://learn.microsoft.com/aspnet/core/blazor/security/interactive-server-side-rendering?view=aspnetcore-11.0)
- [Prevent open redirect attacks](https://learn.microsoft.com/aspnet/core/security/preventing-open-redirects?view=aspnetcore-11.0)
- [Antiforgery](https://learn.microsoft.com/aspnet/core/security/anti-request-forgery?view=aspnetcore-11.0)
