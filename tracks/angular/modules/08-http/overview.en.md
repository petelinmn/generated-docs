---
title: "08 · HTTP"
lang: en
track: angular
kind: module
doc: overview
slug: 08-http
part: 2
levels: [1, 2, 3, 4]
tags: [angular, http, interceptors]
versions: "Angular 22.3; TypeScript 6.0; RxJS 7.8"
status: draft
updated: 2026-12-08
---

# 08 · HTTP

🌐 [Русский](overview.ru.md) · **English**

> `HttpClient` returns an `Observable`: the request is sent on subscription and cancelled by unsubscribing. Interceptors handle every request in one place and `httpResource` ties loading to signals.

## In short

No network is used: `HttpTestingController` supplies the responses. The examples ran on Angular 22.3.2.

## Key ideas

- No subscription, no request; two subscriptions, two requests.
- The response type is not checked at run time.
- Errors are `HttpErrorResponse`; a network failure has status 0.
- An interceptor clones the request instead of mutating it.
- `httpResource` is for reading, not for writing.

## Minimal example

```ts
import { HttpClient, HttpInterceptorFn, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { inject, InjectionToken } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { tap } from 'rxjs';

const TOKEN = new InjectionToken<string>('token', { factory: () => 'secret-from-session' });

const auth: HttpInterceptorFn = (request, next) => {
  // Requests are immutable: clone to change.
  const token = inject(TOKEN);
  const own = request.url.startsWith('/api/');
  return next(own ? request.clone({ setHeaders: { Authorization: `Bearer ${token}` } }) : request);
};

const logging: HttpInterceptorFn = (request, next) => {
  console.log('->', request.url, request.headers.has('Authorization') ? 'with token' : 'no token');
  return next(request).pipe(tap({ complete: () => console.log('<-', request.url) }));
};

TestBed.configureTestingModule({
  providers: [provideHttpClient(withInterceptors([auth, logging])), provideHttpClientTesting()],
});
const backend = TestBed.inject(HttpTestingController);
const http = TestBed.inject(HttpClient);

http.get('/api/me').subscribe();
backend.expectOne('/api/me').flush({});

http.get('https://other.example/data').subscribe();
backend.expectOne('https://other.example/data').flush({});
```

```text
-> /api/me with token
<- /api/me
-> https://other.example/data no token
<- https://other.example/data
```

## When to use and when not

| Task | Tool |
|---|---|
| Reading data driven by signals | `httpResource` |
| Creating, updating, deleting | `HttpClient` |
| Tokens, logging, common errors | an interceptor |
| Combining, retries, cancellation | `HttpClient` with RxJS |
| Testing without a network | `HttpTestingController` |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | HttpClient, requests and errors |
| [2. Advanced theory](advanced.en.md) | interceptors, httpResource, testing |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn angular 08-http level 5` |
| 6. Tests | not created yet — `/learn angular 08-http level 6` |

## Related materials

- [07 · Routing](../../modules/07-routing/overview.en.md)
- [RxJS: error handling](../../../rxjs/modules/08-error-handling/overview.en.md)
- [API design](../../../system-design/modules/05-api-design/overview.en.md)
- [Angular forms](../09-forms/overview.en.md)
- [RxJS in Angular](../10-rxjs-in-angular/overview.en.md)
- [Angular testing](../13-testing/overview.en.md)
- [Angular SSR and hydration](../16-ssr-and-hydration/overview.en.md)
- [Angular security](../18-security/overview.en.md)
