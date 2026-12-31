---
title: "Cross-site scripting (XSS)"
lang: en
track: application-security
kind: module
doc: overview
slug: 03-xss
part: 1
levels: [1, 2, 3, 4]
tags: [security, application-security, xss, content-security-policy, output-encoding, trusted-types]
versions: ".NET 11, Python 3.14, Edge 159"
status: draft
updated: 2026-12-14
---

# Cross-site scripting (XSS)

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

XSS is injection into the browser: someone else's data becomes markup or code on your page, and the script runs with the user's rights. The main defence is to encode output for the specific context and not to turn strings into HTML without cleaning. CSP and Trusted Types add a second layer.

## Key ideas

- A script on a page can do everything the page can do on the user's behalf.
- There is reflected, stored and DOM XSS.
- HTML, attributes, JavaScript, CSS and URLs have their own encoding rules.
- Template engines encode automatically until this is switched off.
- Encoding does not make a `javascript:` link safe: the scheme must be checked.
- If a user needs markup, use a sanitizer.
- A CSP with a nonce limits the damage of a missed mistake.

## Minimal example

```python
import html

p = "<script>alert(1)</script>"
print(html.escape(p))
```

```text
&lt;script&gt;alert(1)&lt;/script&gt;
```

## When to use and when not

- ✅ `textContent` and automatic template encoding by default.
- ✅ A sanitizer where markup is allowed.
- ❌ `innerHTML`, `Html.Raw`, `MarkupString` with user data.
- ❌ CSP instead of fixing the mistake.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | kinds of XSS, encoding, DOM |
| [2. Advanced](advanced.en.md) | contexts, links, JSON in a script, sanitization, CSP |
| [3. Expert](expert.en.md) | Trusted Types, reference, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn application-security 03-xss level 5` |
| 6. Tests | not generated yet — `/learn application-security 03-xss level 6` |

## Related materials

- Prerequisites: [02 · Injection](../02-injection/overview.en.md)
- In the browser: [JavaScript security](../../../javascript/modules/20-security/overview.en.md), [Angular](../../../angular/modules/18-security/overview.en.md), [Blazor](../../../blazor/modules/18-security/overview.en.md)
- ASP.NET Core: [Razor Pages](../../../aspnet-core/modules/20-razor-pages/overview.en.md)
- C#: [strings and text in .NET](../../../csharp/modules/02a-strings-and-text/overview.en.md)
- [10 · Security (Django)](../../../django/modules/10-security/overview.en.md)
