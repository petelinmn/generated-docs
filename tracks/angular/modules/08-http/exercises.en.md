---
title: "Exercises: 08 · HTTP"
lang: en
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

# Exercises: 08 · HTTP

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were compiled with `ngc` and run in jsdom.

## 1. A task service

**Task:** `list` and `add` methods; check the method and body.

**Expected result:** `GET`, `POST {"title":"tea"}`.

<details><summary>Hint</summary>

`HttpTestingController`.

</details>

<details><summary>Solution</summary>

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

## 2. Central 401 handling

**Task:** an interceptor reports a sign-out and rethrows.

**Expected result:** `sign out`, then `caller sees 401`.

<details><summary>Hint</summary>

`catchError` and `throwError`.

</details>

<details><summary>Solution</summary>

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

## 3. A caching interceptor

**Task:** serve a repeated `GET` from memory.

**Expected result:** One server request and two answers.

<details><summary>Hint</summary>

A `Map`, `tap` and `of`.

</details>

<details><summary>Solution</summary>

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
