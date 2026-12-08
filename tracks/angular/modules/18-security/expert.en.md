---
title: "18 · Security: expert"
lang: en
track: angular
kind: module
doc: expert
slug: 18-security
part: 3
tags: [angular, security, xss, csrf]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 18 · Security: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). CSP, Trusted Types and the server.

## Content Security Policy

```ts
import { Component, CSP_NONCE } from '@angular/core';
import { TestBed } from '@angular/core/testing';

@Component({ selector: 'app-box', styles: `p { color: red }`, template: `<p>x</p>` })
class Box {}

// In an application the value comes from the server and differs per response.
TestBed.configureTestingModule({ providers: [{ provide: CSP_NONCE, useValue: 'r4nd0m' }] });
await TestBed.createComponent(Box).whenStable();
console.log(document.querySelector('style')!.getAttribute('nonce'));
```

```text
r4nd0m
```

A minimal policy for a new application:

```text
default-src 'self'; style-src 'self' 'nonce-<nonce>'; script-src 'self' 'nonce-<nonce>';
```

| How to pass the nonce | When |
|---|---|
| the `ngCspNonce` attribute on the root element | the server generates `index.html` |
| the `CSP_NONCE` token | `index.html` is cached |
| `security.autoCsp` in `angular.json` | the CLI adds script hashes to a `meta`; not for SSR |

The nonce must be new and unpredictable in every response.

> ⚠️ Check: The policy, `ngCspNonce` and `autoCsp` come from the documentation; they were not checked in a browser enforcing CSP.

## Trusted Types

```text
Content-Security-Policy: trusted-types angular; require-trusted-types-for 'script';
```

| Policy | Needed |
|---|---|
| `angular` | always |
| `angular#bundler` | lazy chunks |
| `angular#unsafe-bypass` | if `bypassSecurityTrust…` is used |
| `angular#unsafe-jit` | the JIT compiler |
| `angular#unsafe-upgrade` | a hybrid with AngularJS |

> ⚠️ Check: Trusted Types were not checked here: jsdom does not enforce them.

## Reference and the server

| Context | Example | What Angular does |
|---|---|---|
| HTML | `[innerHTML]` | sanitizes |
| Style | styles | checks the value |
| URL | `[href]` | sanitizes |
| Resource URL | `iframe [src]` | requires a trusted value |

| SSR server side | What to configure |
|---|---|
| allowed hosts | `NG_ALLOWED_HOSTS` or `security.allowedHosts` |
| proxy headers | not trusted until `trustProxyHeaders` is set |
| HTTP transfer cache | do not widen to private data without need |

> ⚠️ Check: The style row and proxy configuration come from the documentation; they were not run here.

## Pitfalls

- `bypassSecurityTrustHtml` on a user string is a ready-made XSS.
- Trust a value where it is built, not in a general "safe" pipe.
- `nativeElement.innerHTML` and `Renderer2.setProperty` are not the same as a template binding.
- A template assembled on the server from a user string executes as Angular code.
- Any value in client code, including a "secret" key, is visible to the user.
- A token in `localStorage` is readable by any script on the page.
- CSRF protection does nothing if the server does not check the header.
- Dependency vulnerabilities are closed by updates.

> ⚠️ Check: These points are rules from the security guide and general properties of web applications; there are no separate runs for them.

## Interview questions

<details><summary>1. What does `{{ }}` do with tags?</summary>

Shows them as text.

→ [basics](basics.en.md#escaping-and-sanitizing)

</details>

<details><summary>2. What happens to `javascript:` in `[href]`?</summary>

It gets an `unsafe:` prefix.

→ [basics](basics.en.md#links)

</details>

<details><summary>3. Why is a string not enough for `iframe [src]`?</summary>

It is a resource URL.

→ [basics](basics.en.md#resource-urls)

</details>

<details><summary>4. Does a guard protect data?</summary>

No.

→ [basics](basics.en.md#permissions-are-not-checked-in-the-browser)

</details>

<details><summary>5. When is `bypassSecurityTrust…` acceptable?</summary>

After validating the value.

→ [advanced](advanced.en.md#trusted-values)

</details>

<details><summary>6. Does Angular sanitize a direct `innerHTML` write?</summary>

No.

→ [advanced](advanced.en.md#direct-dom-work)

</details>

<details><summary>7. Which header does CSRF protection send?</summary>

`X-XSRF-TOKEN`.

→ [advanced](advanced.en.md#csrf)

</details>

<details><summary>8. Why the `)]}',` prefix?</summary>

Against XSSI.

→ [advanced](advanced.en.md#xssi)

</details>

<details><summary>9. What must a nonce be?</summary>

New and unpredictable per response.

→ [expert](expert.en.md#content-security-policy)

</details>

<details><summary>10. Which Trusted Types policy is always needed?</summary>

`angular`.

→ [expert](expert.en.md#trusted-types)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [02 · Templates](../../modules/02-templates/overview.en.md)
- [08 · HTTP](../../modules/08-http/overview.en.md)
- [16 · SSR and hydration](../../modules/16-ssr-and-hydration/overview.en.md)
- [Security in JavaScript](../../../javascript/modules/20-security/overview.en.md)

## Sources

- [Security](https://angular.dev/best-practices/security)
- [DomSanitizer](https://angular.dev/api/platform-browser/DomSanitizer)
- [CSP_NONCE](https://angular.dev/api/core/CSP_NONCE)
- [Content Security Policy](https://developer.mozilla.org/en-US/docs/Web/HTTP/Guides/CSP)
- [Cross-site scripting](https://developer.mozilla.org/en-US/docs/Web/Security/Attacks/XSS)
