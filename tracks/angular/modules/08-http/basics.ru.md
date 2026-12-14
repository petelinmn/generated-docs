---
title: "08 · HTTP: базовая теория"
lang: ru
track: angular
kind: module
doc: basics
slug: 08-http
part: 2
tags: [angular, http, interceptors]
versions: "Angular 22.3; TypeScript 6.0; RxJS 7.8"
status: draft
updated: 2026-12-08
---

# 08 · HTTP: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Запросы, параметры и ошибки.

## Первый запрос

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

## Каждая подписка — запрос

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

Запрос на запись тоже нужно подписать, иначе он не уйдёт.

## Параметры и заголовки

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

## Ошибки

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

## Тип не проверяется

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

Ответ сервера, пришедший в другой форме, не вызовет ошибки на месте. Если это важно, проверяйте данные схемой.

## Настройка

```ts
import { HttpClient } from '@angular/common/http';
import { TestBed } from '@angular/core/testing';

// Since Angular 21 no provider is needed for the basic client.
console.log(TestBed.inject(HttpClient).constructor.name);
```

```text
HttpClient
```

`provideHttpClient(...)` нужен, чтобы подключить interceptors и другие возможности. По умолчанию используется `fetch`.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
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
