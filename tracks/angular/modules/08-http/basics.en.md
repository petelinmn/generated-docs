---
title: "08 · HTTP: basics"
lang: en
track: angular
kind: module
doc: basics
slug: 08-http
part: 2
tags: [angular, http, interceptors]
versions: "Angular 22.3; TypeScript 6.0; RxJS 7.8"
status: draft
updated: 2026-12-24
---

# 08 · HTTP: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

In [module 07](../07-routing/basics.en.md) pages needed data. In the browser it is obtained with requests to a server: a list of orders, creating an order. By the end of the module the reader can:

- send requests through `HttpClient` and set parameters and headers;
- turn server and network errors into state for the interface;
- add a header to all requests with an interceptor and check requests without a server.

## The model: ordering by mail

`HttpClient` is a postman: the method `get` or `post` does not send a letter but writes out a **form**, an observable stream (Observable, see [RxJS](../../../rxjs/modules/01-observables-and-subscriptions/basics.en.md)). The letter goes when someone subscribes to the form; each subscription is a new letter; unsubscribing before the answer cancels the request. An **interceptor** is a sorting point on the way of each letter: it can add a stamp (a header) or replace the response. The answer comes with data or with an error: a 4xx/5xx code or status 0 if there is no server.

```mermaid
sequenceDiagram
  participant C as Component
  participant S as OrdersApi
  participant I as Interceptor
  participant B as Backend
  C->>S: load(50)
  S->>I: GET /api/orders?minTotal=50
  I->>B: + Authorization header
  B-->>S: 200 [orders] or 500 / status 0
  S-->>C: signals orders / error
```

## A first request

```ts
import { HttpClient, provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { inject, Service } from '@angular/core';
import { TestBed } from '@angular/core/testing';

type User = { id: number; name: string };

@Service()
class Users {
  private readonly http = inject(HttpClient);
  get = (id: number) => this.http.get<User>(`/api/users/${id}`);
}

TestBed.configureTestingModule({ providers: [provideHttpClient(), provideHttpClientTesting()] });
const backend = TestBed.inject(HttpTestingController); // plays the server

const user$ = TestBed.inject(Users).get(1);
backend.expectNone('/api/users/1');
console.log('nothing sent yet');

user$.subscribe((user) => console.log('got', user.name));
const request = backend.expectOne('/api/users/1');
console.log(request.request.method, request.request.url);
request.flush({ id: 1, name: 'Ann' });
backend.verify();
```

```text
nothing sent yet
GET /api/users/1
got Ann
```

## Every subscription is a request

```ts
import { HttpClient, provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';

TestBed.configureTestingModule({ providers: [provideHttpClient(), provideHttpClientTesting()] });
const backend = TestBed.inject(HttpTestingController);
const http = TestBed.inject(HttpClient);

const post$ = http.post('/api/orders', { item: 'tea' });
post$.subscribe();
post$.subscribe(); // a second subscription is a second request
console.log(backend.match('/api/orders').length);

const subscription = http.get('/api/slow').subscribe();
const slow = backend.expectOne('/api/slow');
subscription.unsubscribe();
console.log('cancelled:', slow.cancelled);
```

```text
2
cancelled: true
```

A write request must be subscribed to as well, or it is never sent.

## Parameters and headers

```ts
import { HttpClient, HttpHeaders, HttpParams, provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';

TestBed.configureTestingModule({ providers: [provideHttpClient(), provideHttpClientTesting()] });
const backend = TestBed.inject(HttpTestingController);
const http = TestBed.inject(HttpClient);

const base = new HttpParams().set('q', 'green tea');
const paged = base.set('page', 2); // returns a new object
console.log(base.toString(), '|', paged.toString());

http.get('/api/search', { params: paged, headers: new HttpHeaders({ 'X-Client': 'web' }) }).subscribe();
const { request } = backend.expectOne((r) => r.url === '/api/search');
console.log(request.urlWithParams);
console.log(request.headers.get('X-Client'));
```

```text
q=green%20tea | q=green%20tea&page=2
/api/search?q=green%20tea&page=2
web
```

## Errors

```ts
import { HttpClient, HttpErrorResponse, provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';

TestBed.configureTestingModule({ providers: [provideHttpClient(), provideHttpClientTesting()] });
const backend = TestBed.inject(HttpTestingController);
const http = TestBed.inject(HttpClient);

const print = {
  error: (e: HttpErrorResponse) => console.log(e.status, e.statusText, JSON.stringify(e.status ? e.error : e.error.type)),
};

http.get('/a').subscribe(print);
backend.expectOne('/a').flush({ message: 'no such user' }, { status: 404, statusText: 'Not Found' });

http.get('/b').subscribe(print);
backend.expectOne('/b').error(new ProgressEvent('error')); // the network failed
```

```text
404 Not Found {"message":"no such user"}
0 Unknown Error "error"
```

## Types are not checked

```ts
import { HttpClient, provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';

type User = { name: string };

TestBed.configureTestingModule({ providers: [provideHttpClient(), provideHttpClientTesting()] });

// The type argument is a promise to the compiler, not a runtime check.
TestBed.inject(HttpClient)
  .get<User>('/api/me')
  .subscribe((user) => console.log(typeof user.name, user.name));
TestBed.inject(HttpTestingController).expectOne('/api/me').flush({ fullName: 'Ann' });
```

```text
undefined undefined
```

A server response of a different shape raises no error on arrival. If that matters, validate the data with a schema.

## Setup

```ts
import { HttpClient } from '@angular/common/http';
import { TestBed } from '@angular/core/testing';

// Since Angular 21 no provider is needed for the basic client.
console.log(TestBed.inject(HttpClient).constructor.name);
```

```text
HttpClient
```

`provideHttpClient(...)` is needed to add interceptors and other features. The default backend is `fetch`.

## A scenario: an orders API client

The `OrdersApi` service reads orders with a parameter, turns errors into state on signals and creates an order with a POST request. The `auth` interceptor adds a header to every request. The server is played by `HttpTestingController`: it checks the requests and answers them.

```ts
import { HttpClient, HttpErrorResponse, HttpInterceptorFn, HttpParams, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { inject, Service, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { catchError, of } from 'rxjs';

type Order = { id: number; total: number };

// An interceptor adds a header to every request
const auth: HttpInterceptorFn = (req, next) => next(req.clone({ setHeaders: { Authorization: 'Bearer demo-token' } }));

@Service()
class OrdersApi {
  private readonly http = inject(HttpClient);
  readonly orders = signal<Order[]>([]);
  readonly error = signal<string | null>(null);

  load(minTotal: number): void {
    this.error.set(null);
    this.http
      .get<Order[]>('/api/orders', { params: new HttpParams().set('minTotal', minTotal) })
      .pipe(
        catchError((e: HttpErrorResponse) => {
          this.error.set(e.status === 0 ? 'network is down' : `server said ${e.status}`);
          return of([] as Order[]);
        }),
      )
      .subscribe((orders) => this.orders.set(orders));
  }

  create(total: number) {
    return this.http.post<Order>('/api/orders', { total });
  }
}

TestBed.configureTestingModule({
  providers: [provideHttpClient(withInterceptors([auth])), provideHttpClientTesting()],
});
const backend = TestBed.inject(HttpTestingController);
const api = TestBed.inject(OrdersApi);

// 1. A successful read
api.load(50);
const read = backend.expectOne((r) => r.url === '/api/orders');
console.log('1.', read.request.method, read.request.urlWithParams, '|', read.request.headers.get('Authorization'));
read.flush([{ id: 1, total: 80 }]);
console.log('   orders:', JSON.stringify(api.orders()), 'error:', api.error());

// 2. A server error is turned into state
api.load(50);
backend.expectOne((r) => r.url === '/api/orders').flush('boom', { status: 500, statusText: 'Server Error' });
console.log('2. orders:', JSON.stringify(api.orders()), 'error:', api.error());

// 3. A network failure
api.load(50);
backend.expectOne((r) => r.url === '/api/orders').error(new ProgressEvent('error'));
console.log('3. error:', api.error());

// 4. A write is sent only when subscribed
const created = api.create(120);
backend.expectNone('/api/orders');
created.subscribe((order) => console.log('4. created order', order.id));
const post = backend.expectOne('/api/orders');
console.log('   ', post.request.method, JSON.stringify(post.request.body));
post.flush({ id: 2, total: 120 });
backend.verify();

```

```text
1. GET /api/orders?minTotal=50 | Bearer demo-token
   orders: [{"id":1,"total":80}] error: null
2. orders: [] error: server said 500
3. error: network is down
    POST {"total":120}
4. created order 2
```

### Walkthrough

- Point 1: the request went as `GET /api/orders?minTotal=50` with the `Authorization` header added by the interceptor; the `flush` answer put the order into the signal.
- Point 2: the 500 response reached `catchError`; the service wrote a message into `error` and cleared the list: the component sees state, not an exception.
- Point 3: a network failure gives `status` 0 so the message differs: status 0 means there was no response from the server.
- Point 4: `post` creates a “cold” stream: until there is a `subscribe` the request is not sent (`expectNone`); after subscribing it went out with the body `{"total":120}`.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| requests to the application's API | `HttpClient` in a service | requests right in components |
| one header or error handling for all requests | an interceptor | a copy in every service |
| data for a page with a “loading/error” state | signals and `httpResource` (see the [advanced theory](advanced.en.md)) | manual flags in every component |
| a stream of real-time updates | WebSocket, Server-Sent Events | periodic polling |
| a request in plain `async` code | `fetch` | `HttpClient` without need for interceptors |

Comparison with analogues: `fetch` in [JavaScript](../../../javascript/overview.en.md) returns a `Promise` and is not cancelled by a subscription; `HttpClient` returns an Observable and supports cancellation, interceptors and a test backend. In [React](../../../react/modules/06-effects/basics.en.md) requests are more often made in effects or query libraries, in Angular in services.

## Try it yourself

1. What happens if `api.create(120)` is called and the result is not subscribed to?
2. Why is `status` 0 in point 3?
3. How can a request be cancelled before the answer arrives?

<details>
<summary>Answers</summary>

1. The request is not sent: the Observable is cold and without a subscription nothing is sent (point 4: `expectNone` before `subscribe`).
2. There was no response from the server at all (the network is unavailable, the connection broke) so there is no HTTP status and `HttpErrorResponse` holds `status` 0.
3. Unsubscribe: the request is cancelled (in the example “Every subscription is a request” `cancelled` is `true`).

</details>

## Summary

- `HttpClient` returns an Observable: the request goes on subscribing and each subscription is a separate request.
- Parameters are built with `HttpParams` and headers with `HttpHeaders`; both objects are immutable.
- An error arrives as an `HttpErrorResponse`; status 0 means no response from the server.
- The type in `get<T>()` is a promise to the compiler, not a data check.
- An interceptor adds behaviour to all requests; in tests the server is replaced by `HttpTestingController`.

**Next:** data comes not only from the server: the user enters it in forms. How to build forms, validate input and show errors is in [module 09](../09-forms/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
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
