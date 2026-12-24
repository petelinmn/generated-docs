---
title: "18 · Security: basics"
lang: en
track: angular
kind: module
doc: basics
slug: 18-security
part: 3
tags: [angular, security, xss, csrf]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-24
---

# 18 · Security: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

In [module 16](../16-ssr-and-hydration/basics.en.md) the page was built on the server and in [module 08](../08-http/basics.en.md) data came from the network: both are external input. By the end of the module the reader can:

- explain how Angular protects templates from code injection (XSS);
- print HTML, addresses and links safely and understand when the protection is turned off;
- remember that browser checks do not replace server checks.

## The model: a checkpoint

**Cross-site scripting** (XSS) is an attack in which an attacker adds their own code to a page, for example through a review, and this code runs in another user's browser: it can steal a session. Angular treats any value in a template as untrusted and puts a checkpoint at the entrance: text is **escaped** (`<` becomes `&lt;`) and markup and addresses are **sanitized**: the safe is kept and the dangerous (`onerror` handlers, the `javascript:` scheme, `script` tags) is removed. The only exception is made by the developer who explicitly trusts a value (`bypassSecurityTrust…`).

```mermaid
flowchart LR
  I["untrusted input"] --> T{"template binding"}
  T -->|"{{ }}"| E["escaped as text"]
  T -->|"[innerHTML], [href]"| S["sanitized: unsafe parts removed"]
  T -->|"bypassSecurityTrust..."| R["raw: your responsibility"]
```

## Escaping and sanitizing

```ts
import { Component, signal } from '@angular/core';
import { render, html } from './harness';

@Component({ selector: 'app-comment', template: `<p>{{ text() }}</p><div [innerHTML]="text()"></div>` })
class Comment {
  readonly text = signal('<b>hi</b><img src="x" onerror="alert(1)"><script>alert(2)</script>');
}

console.log(html(await render(Comment)));
```

```text
<p>&lt;b&gt;hi&lt;/b&gt;&lt;img src="x" onerror="alert(1)"&gt;&lt;script&gt;alert(2)&lt;/script&gt;</p><div><b>hi</b><img src="x"></div>
WARNING: sanitizing HTML stripped some content, see https://angular.dev/best-practices/security#preventing-cross-site-scripting-xss
```

The paragraph shows the whole string as text. The `div` kept safe tags, while `onerror` and `script` were removed.

## Links

```ts
import { Component, signal } from '@angular/core';
import { render, html } from './harness';

@Component({ selector: 'app-link', template: `<a [href]="url()">profile</a>` })
class Link {
  readonly url = signal('javascript:alert(document.cookie)');
}

console.log(html(await render(Link)));
```

```text
<a href="unsafe:javascript:alert(document.cookie)">profile</a>
WARNING: sanitizing unsafe URL value javascript:alert(document.cookie) (see https://angular.dev/best-practices/security#preventing-cross-site-scripting-xss)
```

## Resource URLs

```ts
import { Component, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';

@Component({ selector: 'app-video', template: `<iframe [src]="url()"></iframe>` })
class Video {
  readonly url = signal('https://videos.test/embed/1');
}

console.error = () => {};
try {
  const fixture = TestBed.createComponent(Video);
  await fixture.whenStable();
} catch (e) {
  console.log((e as Error).message.split(' (see')[0]);
}
```

```text
NG0904: unsafe value used in a resource URL context
```

An address that loads code cannot be sanitized, so a plain string is rejected.

## Permissions are not checked in the browser

A route guard and a hidden button only control the interface: the user has access to the code and the requests. The server must check every action and every data response.

> ⚠️ Check: This is an architectural rule; no example demonstrates it.

## A scenario: a customer review

A review is text from an external user, that is untrusted input. It is printed in three ways: by interpolation, through `[innerHTML]` and as a link. `bypassSecurityTrustHtml` (turning the protection off) and an own allow-list of schemes for the address are also shown.

```ts
import { Component, SecurityContext, inject, signal } from '@angular/core';
import { DomSanitizer } from '@angular/platform-browser';
import { render, html } from './harness';

// An allow-list for a link taken from user input: only these schemes are acceptable
const safeUrl = (value: string): string => (/^https?:\/\//i.test(value) ? value : '#');

@Component({
  selector: 'app-review',
  template: `
    <p class="text">{{ text() }}</p>
    <div class="html" [innerHTML]="text()"></div>
    <div class="trusted" [innerHTML]="trusted"></div>
    <a [href]="safe(site())">site</a>
    <a [href]="site()">site (raw)</a>
  `,
})
class Review {
  private readonly sanitizer = inject(DomSanitizer);
  // A review written by a customer: untrusted input
  readonly text = signal('Great tea! <img src="x" onerror="alert(1)"><b>5/5</b>');
  readonly site = signal('javascript:alert(document.cookie)');
  // Bypassing the sanitizer: only for markup that YOU created
  protected readonly trusted = this.sanitizer.bypassSecurityTrustHtml('<img src="x" onerror="alert(1)">');

  protected safe = safeUrl;
  clean(): string | null {
    return this.sanitizer.sanitize(SecurityContext.HTML, this.text());
  }
}

const fixture = await render(Review);
const root = fixture.nativeElement as HTMLElement;
const part = (selector: string) => root.querySelector(selector)!.innerHTML;

console.log('text   :', part('.text'));
console.log('html   :', part('.html'));
console.log('trusted:', part('.trusted'));
console.log('links  :', [...root.querySelectorAll('a')].map((a) => a.getAttribute('href')).join(' | '));
console.log('sanitize():', fixture.componentInstance.clean());

```

```text
text   : Great tea! &lt;img src="x" onerror="alert(1)"&gt;&lt;b&gt;5/5&lt;/b&gt;
html   : Great tea! <img src="x"><b>5/5</b>
trusted: <img src="x" onerror="alert(1)">
links  : # | unsafe:javascript:alert(document.cookie)
sanitize(): Great tea! <img src="x"><b>5/5</b>
WARNING: sanitizing HTML stripped some content, see https://angular.dev/best-practices/security#preventing-cross-site-scripting-xss
WARNING: sanitizing unsafe URL value javascript:alert(document.cookie) (see https://angular.dev/best-practices/security#preventing-cross-site-scripting-xss)
WARNING: sanitizing HTML stripped some content, see https://angular.dev/best-practices/security#preventing-cross-site-scripting-xss
```

### Walkthrough

- Interpolation `{{ }}` escaped the markup: `<img ...>` and `<b>` are printed as text (`&lt;img`) and cannot run.
- `[innerHTML]` let safe tags through (`<b>`) but Angular removed `onerror`: the event handler in the markup was filtered and the `WARNING` reports that the content changed.
- `bypassSecurityTrustHtml` turned the check off: the `onerror` attribute stayed. That is an XSS hole if untrusted input gets into such markup; only a string created by the application itself can be trusted.
- The first link passed through the own check and became `#` while the second, `[href]` with the raw value, got the prefix `unsafe:`: Angular marked the `javascript:` scheme as dangerous and it will not run.
- `sanitize()` returns the same cleaned string as `[innerHTML]`.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| print user text | `{{ }}` | `[innerHTML]` |
| print markup written by users (an editor, Markdown) | `[innerHTML]` with Angular sanitizing | `bypassSecurityTrustHtml` |
| a link from user input | an allow-list of schemes (`http`, `https`) | a direct `[href]` binding |
| embedding an external resource (`iframe`, script `src`) | a value from a trusted source + `bypassSecurityTrustResourceUrl` for verified addresses | a value from the user |
| hiding a button or a route for a role | an interface check + a server check | a browser-only check |

Comparison with analogues: In [React](../../../react/overview.en.md) strings in JSX are escaped too and dangerous output is called `dangerouslySetInnerHTML`; in Angular sanitizing is built into the binding and works by itself. A general review of threats is in [JavaScript security](../../../javascript/modules/20-security/basics.en.md) and [application security](../../../application-security/overview.en.md). Template protection does not concern the server: permission, input and request checks are done on the server.

## Try it yourself

1. What does `[innerHTML]` print if the review contains `<script>alert(2)</script>`?
2. Why must `bypassSecurityTrustHtml` not be applied to a value from a review?
3. How is a hidden “Delete” button different from a permission check on the server?

<details>
<summary>Answers</summary>

1. Angular removes the `script` tag entirely (see the section “Escaping and sanitizing”); the code does not run and the console shows a sanitizing warning.
2. The method turns sanitizing off: if the value came from a user any of its scripts or handlers will run in the reader's browser.
3. The button and a route guard control only the interface: a request can be sent directly. Permissions are checked by the server on every action.

</details>

## Summary

- Any value in a template is untrusted: `{{ }}` escapes, `[innerHTML]` and `[href]` sanitize.
- `javascript:` in an address gets the prefix `unsafe:` and an invalid resource address gives the error `NG0904`.
- `bypassSecurityTrust…` turns the protection off; the value must be created by the application and not by the user.
- Own checks (a scheme allow-list) complement Angular's protection.
- Permissions and data checks are done by the server: interface checks are not protection.

**Next:** the application is protected at the template level. How to organise code so that a large application stays understandable is in [module 19](../19-architecture/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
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
