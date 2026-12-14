---
title: "18 · Security"
lang: en
track: angular
kind: module
doc: overview
slug: 18-security
part: 3
levels: [1, 2, 3, 4]
tags: [angular, security, xss, csrf]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 18 · Security

🌐 [Русский](overview.ru.md) · **English**

> The main browser threat is running someone else's code (XSS). Angular escapes and sanitizes template values by default; danger starts where this protection is bypassed.

## In short

The examples are defensive and ran on Angular 22.3.2 in jsdom: it does not execute injected scripts, so what is checked is what remains in the DOM.

## Key ideas

- `{{ }}` shows text, not markup.
- `[innerHTML]` and `[href]` are sanitized.
- `bypassSecurityTrust…` switches protection off: only for checked values.
- Direct DOM work is unprotected.
- The server checks permissions, not the client.

## Minimal example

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

## When to use and when not

| Task | Safe path |
|---|---|
| show user text | `{{ }}` |
| show user HTML | `[innerHTML]`, keeping sanitization |
| embed a video or frame | a checked id, a fixed address |
| use a third-party DOM library | do not pass it unchecked strings |
| protect an action | check on the server |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | XSS and sanitization |
| [2. Advanced theory](advanced.en.md) | trusted values, CSRF, CSP |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn angular 18-security level 5` |
| 6. Tests | not created yet — `/learn angular 18-security level 6` |

## Related materials

- [02 · Templates](../../modules/02-templates/overview.en.md)
- [08 · HTTP](../../modules/08-http/overview.en.md)
- [16 · SSR and hydration](../../modules/16-ssr-and-hydration/overview.en.md)
- [Security in JavaScript](../../../javascript/modules/20-security/overview.en.md)
- Application security: [Cross-site scripting](../../../application-security/modules/03-xss/overview.en.md), [Cross-site requests](../../../application-security/modules/04-cross-site-requests/overview.en.md)
