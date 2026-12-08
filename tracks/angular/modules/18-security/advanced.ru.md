---
title: "18 · Безопасность: продвинутая теория"
lang: ru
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

# 18 · Безопасность: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Доверенные значения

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

## Прямая работа с DOM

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

## Атрибуты событий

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

`HttpClient` копирует cookie `XSRF-TOKEN` в заголовок `X-XSRF-TOKEN` для изменяющих запросов того же происхождения. Сервер обязан выставить cookie и сверить заголовок. Имена меняет `withXsrfConfiguration`.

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

Если сервер добавляет перед JSON префикс `)]}',`, его нельзя выполнить через тег `script`, а `HttpClient` префикс отрезает.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [02 · Шаблоны](../../modules/02-templates/overview.ru.md)
- [08 · HTTP](../../modules/08-http/overview.ru.md)
- [16 · SSR и гидратация](../../modules/16-ssr-and-hydration/overview.ru.md)
- [Безопасность в JavaScript](../../../javascript/modules/20-security/overview.ru.md)

## Источники

- [Security](https://angular.dev/best-practices/security)
- [DomSanitizer](https://angular.dev/api/platform-browser/DomSanitizer)
- [CSP_NONCE](https://angular.dev/api/core/CSP_NONCE)
- [Content Security Policy](https://developer.mozilla.org/en-US/docs/Web/HTTP/Guides/CSP)
- [Cross-site scripting](https://developer.mozilla.org/en-US/docs/Web/Security/Attacks/XSS)
