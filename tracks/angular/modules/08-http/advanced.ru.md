---
title: "08 · HTTP: продвинутая теория"
lang: ru
track: angular
kind: module
doc: advanced
slug: 08-http
part: 2
tags: [angular, http, interceptors]
versions: "Angular 22.3; TypeScript 6.0; RxJS 7.8"
status: draft
updated: 2026-12-08
---

# 08 · HTTP: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Interceptor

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

Токен добавляется только к своему API: отправить его на чужой адрес — утечка.

## Порядок и подмена ответа

```ts
import { HttpClient, HttpInterceptorFn, HttpResponse, provideHttpClient, withInterceptors } from '@angular/common/http';
import { TestBed } from '@angular/core/testing';
import { map, of } from 'rxjs';

const wrap =
  (name: string): HttpInterceptorFn =>
  (request, next) => {
    console.log('request', name);
    return next(request).pipe(
      map((event) => {
        if (event instanceof HttpResponse) console.log('response', name);
        return event;
      }),
    );
  };

// An interceptor may answer by itself and never call next.
const stub: HttpInterceptorFn = () => of(new HttpResponse({ body: { stubbed: true } }));

TestBed.configureTestingModule({ providers: [provideHttpClient(withInterceptors([wrap('A'), wrap('B'), stub]))] });
TestBed.inject(HttpClient)
  .get('/anything')
  .subscribe((body) => console.log(JSON.stringify(body)));
```

```text
request A
request B
response B
response A
{"stubbed":true}
```

## Контекст запроса

```ts
import { HttpClient, HttpContext, HttpContextToken, HttpInterceptorFn, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';

const SILENT = new HttpContextToken(() => false);

const logging: HttpInterceptorFn = (request, next) => {
  if (!request.context.get(SILENT)) console.log('log', request.url);
  return next(request);
};

TestBed.configureTestingModule({
  providers: [provideHttpClient(withInterceptors([logging])), provideHttpClientTesting()],
});
const http = TestBed.inject(HttpClient);

http.get('/api/orders').subscribe();
http.get('/api/ping', { context: new HttpContext().set(SILENT, true) }).subscribe();
TestBed.inject(HttpTestingController).match(() => true);
```

```text
log /api/orders
```

## Тип ответа и статус

```ts
import { HttpClient, provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';

TestBed.configureTestingModule({ providers: [provideHttpClient(), provideHttpClientTesting()] });
const backend = TestBed.inject(HttpTestingController);
const http = TestBed.inject(HttpClient);

http.get('/api/report', { responseType: 'text' }).subscribe((body) => console.log(typeof body, body));
backend.expectOne('/api/report').flush('a;b');

http
  .post('/api/orders', {}, { observe: 'response' })
  .subscribe((r) => console.log(r.status, r.headers.get('Location')));
backend.expectOne('/api/orders').flush(null, { status: 201, statusText: 'Created', headers: { Location: '/api/orders/9' } });
```

```text
string a;b
201 /api/orders/9
```

## Повтор и запасное значение

```ts
import { HttpClient, HttpErrorResponse, provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { catchError, of, retry, throwError, timer } from 'rxjs';

TestBed.configureTestingModule({ providers: [provideHttpClient(), provideHttpClientTesting()] });
const backend = TestBed.inject(HttpTestingController);

TestBed.inject(HttpClient)
  .get<string[]>('/api/items')
  .pipe(
    retry({
      count: 2,
      delay: (e: HttpErrorResponse) => (e.status >= 500 ? timer(1) : throwError(() => e)),
    }),
    catchError(() => of<string[]>([])),
  )
  .subscribe((items) => console.log('items:', items.length));

for (let attempt = 1; attempt <= 3; attempt++) {
  const request = backend.expectOne('/api/items');
  console.log('attempt', attempt);
  request.flush(null, { status: 503, statusText: 'Unavailable' });
  await new Promise((resolve) => setTimeout(resolve, 10));
}
```

```text
attempt 1
attempt 2
attempt 3
items: 0
```

Повторяйте только идемпотентные запросы.

## Забытый запрос в тесте

```ts
import { HttpClient, provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';

TestBed.configureTestingModule({ providers: [provideHttpClient(), provideHttpClientTesting()] });
const backend = TestBed.inject(HttpTestingController);

TestBed.inject(HttpClient).get('/api/forgotten').subscribe();

try {
  backend.verify();
} catch (e) {
  console.log((e as Error).message);
}
```

```text
Expected no open requests, found 1: GET /api/forgotten
```

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [07 · Маршрутизация](../../modules/07-routing/overview.ru.md)
- [RxJS: обработка ошибок](../../../rxjs/modules/08-error-handling/overview.ru.md)
- [Проектирование API](../../../system-design/modules/05-api-design/overview.ru.md)

## Источники

- [Setup](https://angular.dev/guide/http/setup)
- [Making requests](https://angular.dev/guide/http/making-requests)
- [Interceptors](https://angular.dev/guide/http/interceptors)
- [httpResource](https://angular.dev/guide/http/http-resource)
- [Testing](https://angular.dev/guide/http/testing)
- [Security](https://angular.dev/best-practices/security)
