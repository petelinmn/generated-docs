---
title: "Blazor: security"
lang: en
track: blazor
kind: module
doc: overview
slug: 18-security
part: 3
levels: [1, 2, 3, 4, 5]
tags: [blazor, security, xss, csrf, content-security-policy, authorization]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: security

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Everything that comes from the browser is untrusted: form values, URL parameters, calls from JavaScript. Blazor encodes the text it prints and protects forms from CSRF, but permissions, data validation and safe links remain the application's job.

## Key ideas

- `@value` prints text and escapes HTML; `MarkupString` does not.
- An address taken from user data is checked against a list of allowed schemes.
- Permissions are checked where the action runs.
- Only allowed fields are copied from a form.
- Headers (CSP and others) limit the damage if there is a mistake after all.

## Minimal example

```razor
<p>@comment</p>                        @* safe: encoded *@
<p>@((MarkupString)comment)</p>        @* XSS if comment comes from a user *@
```

`comment` here is a string from a user.

## When to use it, and when not

- ✅ The checks of this module are needed in any application with users.
- ✅ CSP, starting in report-only mode.
- ❌ `MarkupString` for what a user typed.
- ❌ Treating a hidden button as a ban.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | XSS and the trust model |
| [2. Advanced](advanced.en.md) | links, permissions, overposting, CSRF |
| [3. Expert](expert.en.md) | CSP, headers, Interactive Server threats |
| [4. Quiz](quiz.en.md) and [exercises](exercises.en.md) | 10 questions and 3 tasks |
| [5. Runnable examples](code/Examples/) | components and [solutions](code/Solutions/) |
| 6. Tests | `/learn blazor 18 level 6` |

## Related materials

- Prerequisites: [07 · Forms](../07-forms-and-validation/overview.en.md), [12 · Authentication](../12-authentication/overview.en.md)
- Next: [19 · Deployment](../19-deployment/overview.en.md)
- [Password storage](../../../cryptography/modules/04-password-storage/overview.en.md)
- [Recipe: sign-in with ASP.NET Core Identity](../../recipes/identity-auth/overview.en.md)
- Application security: [Cross-site scripting](../../../application-security/modules/03-xss/overview.en.md), [Cross-site requests](../../../application-security/modules/04-cross-site-requests/overview.en.md)
