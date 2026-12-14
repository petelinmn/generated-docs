---
title: "Blazor: security — advanced"
lang: en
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

# Blazor: security — advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/)

## Links from user data

Encoding does not save from a dangerous scheme: `javascript:alert(1)` is ordinary text, and Blazor will put it into `href` as is. An allow list is needed:

**Code:** [`Ex02_SafeUrl.cs`](code/Examples/Ex02_SafeUrl.cs), [`Ex02_Link.razor`](code/Examples/Ex02_Link.razor)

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

| Entered | The "checked" link |
|---|---|
| `https://example.com/a b` | `https://example.com/a%20b` |
| `javascript:alert(1)` | none |
| `data:text/html,x` | none |

The same applies to `NavigationManager.NavigateTo`: a return address from a URL parameter is checked so as not to get an open redirect, see [exercise 1](exercises.en.md).

## Permissions next to the data

The interface may hide a button, but the decision is made by the code that changes the data:

**Code:** [`Ex03_Documents.cs`](code/Examples/Ex03_Documents.cs)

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

Even if the user `alice` calls deletion of someone else's document, the method returns `false`.

## Extra fields (overposting)

Do not bind a form to a whole entity: a forged request can fill a field that is not on screen.

**Code:** [`Ex04_Account.cs`](code/Examples/Ex04_Account.cs), [`Ex04_Profile.razor`](code/Examples/Ex04_Profile.razor)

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

Cross-site request forgery is sending a request on the user's behalf from another site. Forms of a Blazor Web App have built-in protection; in .NET 11 it checks the origin of the request even without an explicit `UseAntiforgery`: a POST with `Sec-Fetch-Site: cross-site` gets 400 (see [forms](../07-forms-and-validation/expert.en.md)). Protect your own minimal APIs with cookies just as deliberately.

## Best practices

- Validate data on the server, even if it was validated in the browser.
- Limit string lengths and uploaded file sizes.
- Limit the rate of expensive actions ([exercise 2](exercises.en.md)).

## Common mistakes

- An `href` from the database without checking the scheme.
- `NavigateTo(returnUrl)` without a check.
- A form bound to a database entity.

## Related materials

- [Expert](expert.en.md)
- [Forms and validation](../07-forms-and-validation/overview.en.md)

## Sources

- [Threat mitigation](https://learn.microsoft.com/aspnet/core/blazor/security/interactive-server-side-rendering?view=aspnetcore-11.0)
- [Prevent open redirect attacks](https://learn.microsoft.com/aspnet/core/security/preventing-open-redirects?view=aspnetcore-11.0)
- [Antiforgery](https://learn.microsoft.com/aspnet/core/security/anti-request-forgery?view=aspnetcore-11.0)
