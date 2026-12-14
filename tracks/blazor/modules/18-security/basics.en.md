---
title: "Blazor: security — basics"
lang: en
track: blazor
kind: module
doc: basics
slug: 18-security
part: 3
tags: [blazor, security, xss, csrf, content-security-policy, authorization]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: security — basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/)

> Prerequisites: [components](../02-components-and-razor/basics.en.md), [authentication](../12-authentication/basics.en.md).

## Why it matters

An attacker does not have to use your interface: they change the URL, send their own requests and call methods from the console. Protection must work regardless of what is drawn on screen.

## The trust model

| Where the data comes from | Trust it? |
|---|---|
| form fields, URL parameters, client cookies | no |
| JavaScript calls into .NET | no |
| code and state in WebAssembly | no |
| code and memory on the server | yes |

## XSS and encoding

Cross-site scripting (XSS) is someone else's script running on your page. By default Razor prints a string as text:

**Code:** [`Ex01_Encoding.razor`](code/Examples/Ex01_Encoding.razor)

```razor
<p id="encoded">@Comment</p>
<p id="raw">@((MarkupString)Comment)</p>

@code {
    [Parameter] public string Comment { get; set; } = "";
}
```

For the comment `<img src=x onerror=alert(1)>` the first paragraph shows these characters, while the second creates a real `img` element whose handler runs in the browser.

Apply `MarkupString` only to markup composed by the application itself, or after cleaning it with a proven library.

## Secrets

- There are no secrets in WebAssembly code or in `wwwroot`, and there cannot be.
- On the server keep them in environment variables, user secrets (for development) or a secret store.
- Do not print exception details to the user.

## Beginner mistakes

- `MarkupString` for user text.
- Checking permissions only in markup.
- An API key in client settings.

## Related materials

- [Advanced](advanced.en.md)
- [Password storage](../../../cryptography/modules/04-password-storage/overview.en.md)

## Sources

- [Threat mitigation for interactive server-side rendering](https://learn.microsoft.com/aspnet/core/blazor/security/interactive-server-side-rendering?view=aspnetcore-11.0)
- [Cross-site scripting in ASP.NET Core](https://learn.microsoft.com/aspnet/core/security/cross-site-scripting?view=aspnetcore-11.0)
