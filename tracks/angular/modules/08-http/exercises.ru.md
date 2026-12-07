---
title: "Упражнения: 08 · HTTP"
lang: ru
track: angular
kind: module
doc: exercises
slug: 08-http
part: 2
tags: [angular, http, interceptors]
versions: "Angular 22.3; TypeScript 6.0; RxJS 7.8"
status: draft
updated: 2026-12-07
---

# Упражнения: 08 · HTTP

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены компиляцией `ngc` и запуском в jsdom.

## 1. Сервис задач

**Задача:** методы `list` и `add`; проверьте метод и тело запроса.

**Ожидаемый результат:** `GET`, `POST {"title":"tea"}`.

<details><summary>Подсказка</summary>

`HttpTestingController`.

</details>

<details><summary>Решение</summary>

```ts
import { HttpClient, provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { inject, Service } from '@angular/core';
import { TestBed } from '@angular/core/testing';

@Service()
class Tasks {
  private readonly http = inject(HttpClient);
  list = () => this.http.get<string[]>('/api/tasks');
  add = (title: string) => this.http.post('/api/tasks', { title });
}

TestBed.configureTestingModule({ providers: [provideHttpClient(), provideHttpClientTesting()] });
const backend = TestBed.inject(HttpTestingController);
const tasks = TestBed.inject(Tasks);

tasks.list().subscribe();
console.log(backend.expectOne('/api/tasks').request.method);

tasks.add('tea').subscribe();
const { request } = backend.expectOne('/api/tasks');
console.log(request.method, JSON.stringify(request.body));
```

```text
GET
POST {"title":"tea"}
```

</details>

## 2. Общая обработка 401

**Задача:** interceptor сообщает о разлогине и пробрасывает ошибку дальше.

**Ожидаемый результат:** `sign out`, затем `caller sees 401`.

<details><summary>Подсказка</summary>

`catchError` и `throwError`.

</details>

<details><summary>Решение</summary>

```ts
import { HttpClient, HttpErrorResponse, HttpInterceptorFn, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { catchError, throwError } from 'rxjs';

const unauthorized: HttpInterceptorFn = (request, next) =>
  next(request).pipe(
    catchError((error: HttpErrorResponse) => {
      if (error.status === 401) console.log('sign out');
      return throwError(() => error);
    }),
  );

TestBed.configureTestingModule({
  providers: [provideHttpClient(withInterceptors([unauthorized])), provideHttpClientTesting()],
});

TestBed.inject(HttpClient)
  .get('/api/me')
  .subscribe({ error: (e: HttpErrorResponse) => console.log('caller sees', e.status) });
TestBed.inject(HttpTestingController).expectOne('/api/me').flush(null, { status: 401, statusText: 'Unauthorized' });
```

```text
sign out
caller sees 401
```

</details>

## 3. Кэш в interceptor

**Задача:** повторный `GET` отдавайте из памяти.

**Ожидаемый результат:** Один запрос к серверу и два ответа.

<details><summary>Подсказка</summary>

`Map`, `tap` и `of`.

</details>

<details><summary>Решение</summary>

```ts
import { HttpClient, HttpInterceptorFn, HttpResponse, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { of, tap } from 'rxjs';

const cache = new Map<string, HttpResponse<unknown>>();

const caching: HttpInterceptorFn = (request, next) => {
  if (request.method !== 'GET') return next(request);
  const hit = cache.get(request.urlWithParams);
  if (hit) return of(hit.clone());
  return next(request).pipe(
    tap((event) => {
      if (event instanceof HttpResponse) cache.set(request.urlWithParams, event);
    }),
  );
};

TestBed.configureTestingModule({
  providers: [provideHttpClient(withInterceptors([caching])), provideHttpClientTesting()],
});
const http = TestBed.inject(HttpClient);
const backend = TestBed.inject(HttpTestingController);

http.get('/api/rates').subscribe((r) => console.log(JSON.stringify(r)));
backend.expectOne('/api/rates').flush({ eur: 1 });
http.get('/api/rates').subscribe((r) => console.log(JSON.stringify(r)));
backend.expectNone('/api/rates');
backend.verify();
```

```text
{"eur":1}
{"eur":1}
```

</details>
