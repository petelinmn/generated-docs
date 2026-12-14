---
title: "Blazor: security — expert"
lang: en
track: blazor
kind: module
doc: expert
slug: 18-security
part: 3
tags: [blazor, security, xss, csrf, content-security-policy, authorization]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: security — expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/)

## Under the hood

Razor writes a string as a text node, so the browser does not parse it as HTML; `MarkupString` and `AddMarkupContent` create markup. In Interactive Server the browser sends the numbers of event handlers: the server runs only handlers that exist, but it does not take for granted that the button was available, so restrictions are checked inside the handler.

## Response headers

**Code:** [`Ex05_SecurityHeaders.cs`](code/Examples/Ex05_SecurityHeaders.cs)

```csharp
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace Examples;

public static class Ex05_SecurityHeaders
{
    public static IApplicationBuilder UseSecurityHeaders(this IApplicationBuilder app) =>
        app.Use((context, next) =>
        {
            var headers = context.Response.Headers;
            headers.XContentTypeOptions = "nosniff";
            headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
            // Directives that do not restrict scripts, so the framework keeps working.
            headers.Append("Content-Security-Policy", "base-uri 'self'; object-src 'none'");
            return next(context);
        });
}
```

```csharp
app.UseSecurityHeaders();
```

A Blazor Web App with the interactive server mode already sends `Content-Security-Policy: frame-ancestors 'self'`, so the response has two CSP headers, and the browser applies both.

## Content Security Policy

A Content Security Policy (CSP) forbids loading and running outside content. The reference point from the documentation for server applications:

```text
base-uri 'self'; default-src 'self'; img-src data: https:; object-src 'none';
script-src 'self' 'wasm-unsafe-eval'; style-src https:; connect-src 'self' http: ws: wss:;
upgrade-insecure-requests;
```

- The `ImportMap` component renders an inline script: it needs a nonce or a hash in `script-src`.
- WebAssembly requires `'wasm-unsafe-eval'`.
- Start with `Content-Security-Policy-Report-Only` and look at the violations.
- `frame-ancestors` does not work in `<meta>`; in Blazor it is changed with the `ContentSecurityFrameAncestorsPolicy` option.

## Reference table

| Threat | Protection in Blazor |
|---|---|
| XSS | Razor encoding, no `MarkupString`, CSP |
| Dangerous schemes in links | an allow list of schemes |
| Open redirect | only local return addresses |
| CSRF | built-in form protection |
| Overposting | a separate input model |
| Bypassing permissions | a check in the service or handler |
| Resource exhaustion | limits on size and rate, virtualization |
| Clickjacking | `frame-ancestors` |
| Leaking details | `DetailedErrors` turned off |

## Gotchas

### Gotcha: a check only in markup

`@if (isAdmin)` hides a button, but the service method must check permissions itself: it can be called from elsewhere.

### Gotcha: `[JSInvokable]` is a public entry point

Any script on the page can call such a method with any arguments.

### Gotcha: a circuit remembers old permissions

A revoked role stays in effect until the state is revalidated ([authentication](../12-authentication/expert.en.md)).

### Gotcha: CSP breaks an application silently

A blocked script is visible only in the browser console. Test the policy in a real browser.

## Trade-offs and alternatives

- **A strict CSP** is safer but requires keeping track of hashes and nonces.
- **Cleaning HTML with a library** allows accepting formatted text; Markdown with HTML disabled is simpler.
- **A WAF and rate limiting** at the edge add to, but do not replace, checks in code.

## Interview questions

**1. How does Blazor protect from XSS?**

<details><summary>Answer</summary>

It prints strings as text; `MarkupString` turns this protection off.

</details>

**2. Does encoding protect from `javascript:` in `href`?**

<details><summary>Answer</summary>

No, the scheme must be checked.

</details>

**3. What is an open redirect?**

<details><summary>Answer</summary>

A redirect to an address from input that may lead to another site.

</details>

**4. What is overposting?**

<details><summary>Answer</summary>

Filling with a forged request fields that were not meant for input.

</details>

**5. Where do you check permissions?**

<details><summary>Answer</summary>

Where data is changed or read, on the server.

</details>

**6. Why is `[JSInvokable]` dangerous?**

<details><summary>Answer</summary>

Any script of the page can call it.

</details>

**7. Why a CSP if the code is written correctly?**

<details><summary>Answer</summary>

It is a second line of defence against a mistake or a third-party script.

</details>

**8. What does `ImportMap` require under a strict CSP?**

<details><summary>Answer</summary>

A nonce or a hash in `script-src`.

</details>

**9. Is a server check needed with WebAssembly?**

<details><summary>Answer</summary>

It is mandatory: client code is fully under the user's control.

</details>

**10. What is the danger of a huge value in a form or a JavaScript call?**

<details><summary>Answer</summary>

Exhaustion of memory and CPU; set limits.

</details>

## Related materials

- Next: 19 · Deployment, in the [roadmap](../../overview.en.md)
- [Authentication and authorization](../12-authentication/expert.en.md)

## Sources

- [Content Security Policy](https://learn.microsoft.com/aspnet/core/blazor/security/content-security-policy?view=aspnetcore-11.0)
- [Threat mitigation](https://learn.microsoft.com/aspnet/core/blazor/security/interactive-server-side-rendering?view=aspnetcore-11.0)
