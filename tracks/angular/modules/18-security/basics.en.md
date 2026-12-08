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
updated: 2026-12-08
---

# 18 · Security: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

What Angular does on its own.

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
