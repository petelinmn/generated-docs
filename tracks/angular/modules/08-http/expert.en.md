---
title: "08 · HTTP: expert"
lang: en
track: angular
kind: module
doc: expert
slug: 08-http
part: 2
tags: [angular, http, interceptors]
versions: "Angular 22.3; TypeScript 6.0; RxJS 7.8"
status: draft
updated: 2026-12-08
---

# 08 · HTTP: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). httpResource, protection and reference.

## httpResource

```ts
import { httpResource, provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ApplicationRef, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';

type User = { name: string };

TestBed.configureTestingModule({ providers: [provideHttpClient(), provideHttpClientTesting()] });
const backend = TestBed.inject(HttpTestingController);
const settle = () => TestBed.inject(ApplicationRef).whenStable();

const id = signal(1);
const user = TestBed.runInInjectionContext(() => httpResource<User>(() => `/api/users/${id()}`));

TestBed.tick(); // the request starts without any subscription
console.log(user.status(), user.isLoading(), user.value());
backend.expectOne('/api/users/1').flush({ name: 'Ann' });
await settle();
console.log(user.status(), user.value()?.name);

id.set(2);
TestBed.tick();
console.log(user.status(), user.value());
backend.expectOne('/api/users/2').flush('gone', { status: 410, statusText: 'Gone' });
await settle();
console.log(user.status(), user.hasValue(), (user.error() as { status?: number }).status);
```

```text
loading true undefined
resolved Ann
loading undefined
error false 410
```

## A resource in a component

```ts
import { httpResource, provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { Component, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { html } from './harness';

@Component({
  selector: 'app-search',
  template: `
    @if (results.isLoading()) {
      <p>Loading…</p>
    } @else if (results.error()) {
      <p>Failed</p>
    } @else if (results.hasValue()) {
      <p>{{ results.value().length }} results</p>
    }
  `,
})
class Search {
  readonly query = signal('');
  // Returning undefined means: do not send anything.
  protected readonly results = httpResource<string[]>(() =>
    this.query() ? { url: '/api/search', params: { q: this.query() } } : undefined,
  );
}

TestBed.configureTestingModule({ providers: [provideHttpClient(), provideHttpClientTesting()] });
const backend = TestBed.inject(HttpTestingController);
const fixture = TestBed.createComponent(Search);
TestBed.tick();
console.log(`[${html(fixture)}]`);

fixture.componentInstance.query.set('te');
TestBed.tick();
const first = backend.expectOne('/api/search?q=te');
console.log(html(fixture));

fixture.componentInstance.query.set('tea');
TestBed.tick();
console.log('first cancelled:', first.cancelled);
backend.expectOne('/api/search?q=tea').flush(['green', 'black']);
await fixture.whenStable();
console.log(html(fixture));
```

```text
[]
<p>Loading…</p>
first cancelled: true
<p>2 results</p>
```

Changing the parameter cancelled the pending request, like `switchMap`.

## XSRF

XSRF protection is on by default: the client reads the `XSRF-TOKEN` cookie and adds the `X-XSRF-TOKEN` header to mutating same-origin requests (not to `GET` or `HEAD`). This is only half of the protection: the server must set the cookie and verify the header. Names are changed with `withXsrfConfiguration`.

> ⚠️ Check: The XSRF behaviour comes from the documentation; it was not run here.

## Reference

| `provideHttpClient` feature | Purpose |
|---|---|
| `withInterceptors([...])` | functional interceptors |
| `withInterceptorsFromDi()` | class-based interceptors from DI |
| `withXhr()` | `XMLHttpRequest` instead of `fetch` |
| `withXsrfConfiguration`, `withNoXsrfProtection` | XSRF |
| `withRequestsMadeViaParent()` | pass requests to the parent client |

| Request option | Values |
|---|---|
| `observe` | `body` (default), `response`, `events` |
| `responseType` | `json` (default), `text`, `blob`, `arraybuffer` |
| `params`, `headers` | immutable objects or literals |
| `context` | `HttpContext` |
| `timeout` | milliseconds |

| `httpResource` signal | Meaning |
|---|---|
| `value`, `hasValue` | the data |
| `status`, `isLoading`, `error` | the state |
| `reload()` | request again |

`fetch` cannot report upload progress: that needs `withXhr()`, which the documentation marks as deprecated for server rendering.

> ⚠️ Check: `withInterceptorsFromDi`, `withXhr`, `withRequestsMadeViaParent`, `events`, `blob`, `timeout` and `reload` come from the documentation; they were not run here.

## Pitfalls

- Calling a method without `subscribe` sends nothing.
- An `async` pipe plus a manual subscription to one `Observable` make two requests.
- `params.set(...)` without keeping the result changes nothing.
- `get<User>` does not guarantee a `User` arrived.
- Reading a resource's `value()` in the error state throws: check `hasValue()`.
- `provideHttpClientTesting()` goes after `provideHttpClient()`.
- An interceptor runs again on every retry: it must be idempotent.

> ⚠️ Check: Reading `value()` on error, provider order and interceptor reruns were not run here.

## Interview questions

<details><summary>1. When is an `HttpClient` request sent?</summary>

On subscription.

→ [basics](basics.en.md#a-first-request)

</details>

<details><summary>2. What does unsubscribing do?</summary>

Aborts the request.

→ [basics](basics.en.md#every-subscription-is-a-request)

</details>

<details><summary>3. What status does a network failure have?</summary>

0\.

→ [basics](basics.en.md#errors)

</details>

<details><summary>4. Does `get<T>` validate the shape?</summary>

No.

→ [basics](basics.en.md#types-are-not-checked)

</details>

<details><summary>5. How to change a request in an interceptor?</summary>

`clone`.

→ [advanced](advanced.en.md#an-interceptor)

</details>

<details><summary>6. In what order does the response travel?</summary>

Reversed.

→ [advanced](advanced.en.md#order-and-short-circuiting)

</details>

<details><summary>7. How to pass a flag to an interceptor?</summary>

`HttpContextToken`.

→ [advanced](advanced.en.md#request-context)

</details>

<details><summary>8. Does `httpResource` need a subscription?</summary>

No.

→ [expert](expert.en.md#httpresource)

</details>

<details><summary>9. How to send nothing?</summary>

Return `undefined`.

→ [expert](expert.en.md#a-resource-in-a-component)

</details>

<details><summary>10. Is the client enough against XSRF?</summary>

No, the server is needed.

→ [expert](expert.en.md#xsrf)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [07 · Routing](../../modules/07-routing/overview.en.md)
- [RxJS: error handling](../../../rxjs/modules/08-error-handling/overview.en.md)
- [API design](../../../system-design/modules/05-api-design/overview.en.md)

## Sources

- [Setup](https://angular.dev/guide/http/setup)
- [Making requests](https://angular.dev/guide/http/making-requests)
- [Interceptors](https://angular.dev/guide/http/interceptors)
- [httpResource](https://angular.dev/guide/http/http-resource)
- [Testing](https://angular.dev/guide/http/testing)
- [Security](https://angular.dev/best-practices/security)
