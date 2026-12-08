---
title: "18 · Security: advanced"
lang: en
track: angular
kind: module
doc: advanced
slug: 18-security
part: 3
tags: [angular, security, xss, csrf]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 18 · Security: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Bypassing protection, and HTTP.

## Trusted values

```ts
import { Component, computed, inject, input, inputBinding } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { DomSanitizer, SafeResourceUrl } from '@angular/platform-browser';
import { html } from './harness';

@Component({
  selector: 'app-video',
  template: `@if (url(); as safe) { <iframe [src]="safe" title="video"></iframe> } @else { <p>bad id</p> }`,
})
class Video {
  private readonly sanitizer = inject(DomSanitizer);
  readonly id = input.required<string>();

  // The user controls only the id, and it is checked before trusting.
  protected readonly url = computed<SafeResourceUrl | null>(() =>
    /^[\w-]{1,20}$/.test(this.id())
      ? this.sanitizer.bypassSecurityTrustResourceUrl(`https://videos.test/embed/${this.id()}`)
      : null,
  );
}

for (const id of ['abc-123', '../evil?x=']) {
  const fixture = TestBed.createComponent(Video, { bindings: [inputBinding('id', () => id)] });
  await fixture.whenStable();
  console.log(html(fixture));
}
```

```text
<iframe title="video" src="https://videos.test/embed/abc-123"></iframe>
<p>bad id</p>
```

## Direct DOM work

```ts
import { Component, ElementRef, inject, SecurityContext } from '@angular/core';
import { DomSanitizer } from '@angular/platform-browser';
import { render } from './harness';

const dirty = '<img src="x" onerror="alert(1)">';

@Component({ selector: 'app-raw', template: `` })
class Raw {
  private readonly host = inject<ElementRef<HTMLElement>>(ElementRef).nativeElement;
  private readonly sanitizer = inject(DomSanitizer);

  unsafe(): string {
    this.host.innerHTML = dirty; // Angular never sees this
    return this.host.innerHTML;
  }

  sanitized(): string {
    this.host.innerHTML = this.sanitizer.sanitize(SecurityContext.HTML, dirty) ?? '';
    return this.host.innerHTML;
  }
}

const raw = (await render(Raw)).componentInstance;
console.log('direct:   ', raw.unsafe());
console.log('sanitized:', raw.sanitized());
```

```text
direct:    <img src="x" onerror="alert(1)">
sanitized: <img src="x">
WARNING: sanitizing HTML stripped some content, see https://angular.dev/best-practices/security#preventing-cross-site-scripting-xss
```

## Event attributes

```ts
import { Component } from '@angular/core';

@Component({ selector: 'app-bad', template: `<button [attr.onclick]="code">x</button>` })
export class Bad {
  code = 'alert(1)';
}
```

```text
main.ts:3:54 - error NG5002: Binding to event attribute 'onclick' is disallowed for security reasons, please use (click)=...

3 @Component({ selector: 'app-bad', template: `<button [attr.onclick]="code">x</button>` })
                                                       ~~~~~~~~~~~~~~~~~~~~~
```

## CSRF

```ts
import { HttpClient, provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';

document.cookie = 'XSRF-TOKEN=abc123'; // normally set by the server

TestBed.configureTestingModule({ providers: [provideHttpClient(), provideHttpClientTesting()] });
const http = TestBed.inject(HttpClient);
const backend = TestBed.inject(HttpTestingController);

const show = (method: string, url: string) => {
  http.request(method, url).subscribe();
  const { request } = backend.expectOne(url);
  console.log(method.padEnd(4), url.padEnd(26), request.headers.get('X-XSRF-TOKEN'));
};

show('POST', '/api/orders');
show('GET', '/api/orders');
show('POST', 'https://other.test/orders');
```

```text
POST /api/orders                abc123
GET  /api/orders                null
POST https://other.test/orders  null
```

`HttpClient` copies the `XSRF-TOKEN` cookie into the `X-XSRF-TOKEN` header for mutating same-origin requests. The server must set the cookie and verify the header. `withXsrfConfiguration` changes the names.

## XSSI

```ts
import { HttpClient, provideHttpClient } from '@angular/common/http';
import { TestBed } from '@angular/core/testing';
import { firstValueFrom } from 'rxjs';

const body = ')]}\',\n{"balance": 10}'; // not valid JavaScript on its own
globalThis.fetch = async () => new Response(body, { headers: { 'content-type': 'application/json' } });

TestBed.configureTestingModule({ providers: [provideHttpClient()] });
console.log(await firstValueFrom(TestBed.inject(HttpClient).get('http://api.test/balance')));
```

```text
{ balance: 10 }
```

If the server prefixes JSON with `)]}',`, it cannot be executed through a `script` tag, and `HttpClient` strips the prefix.

## Related materials

- [Expert theory](expert.en.md)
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
