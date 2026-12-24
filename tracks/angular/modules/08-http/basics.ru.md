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
updated: 2026-12-24
---

# 08 · HTTP: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

В [модуле 07](../07-routing/basics.ru.md) страницам понадобились данные. В браузере их получают запросами к серверу: список заказов, создание заказа. К концу модуля читатель умеет:

- отправлять запросы через `HttpClient`, задавать параметры и заголовки;
- превращать ошибки сервера и сети в состояние для интерфейса;
- добавлять заголовок ко всем запросам перехватчиком и проверять запросы без сервера.

## Модель: заказ по почте

`HttpClient` — почтальон: метод `get` или `post` не отправляет письмо, а выписывает **бланк** — наблюдаемый поток (Observable, см. [RxJS](../../../rxjs/modules/01-observables-and-subscriptions/basics.ru.md)). Письмо уходит, когда на бланк подписались; каждая подписка — новое письмо; отписка до ответа отменяет запрос. **Перехватчик** (interceptor) — сортировочный пункт на пути каждого письма: он может добавить штамп (заголовок) или подменить ответ. Ответ приходит либо с данными, либо с ошибкой: код 4xx/5xx или статус 0, если сервера нет.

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

## Сценарий: клиент API заказов

Сервис `OrdersApi` читает заказы с параметром, превращает ошибки в состояние на сигналах и создаёт заказ запросом POST. Перехватчик `auth` добавляет заголовок ко всем запросам. Сервер играет `HttpTestingController`: он проверяет запросы и отвечает на них.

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

### Разбор

- Пункт 1: запрос ушёл как `GET /api/orders?minTotal=50` с заголовком `Authorization`, который добавил перехватчик; ответ `flush` положил заказ в сигнал.
- Пункт 2: ответ 500 попал в `catchError`; сервис записал в `error` текст, а список очистил: компонент увидит состояние, а не исключение.
- Пункт 3: сбой сети даёт `status` 0, поэтому сообщение другое: статус 0 означает, что ответа от сервера не было.
- Пункт 4: `post` создаёт «холодный» поток: пока нет `subscribe`, запрос не отправлен (`expectNone`); после подписки он ушёл с телом `{"total":120}`.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| запросы к API приложения | `HttpClient` в сервисе | запросы прямо в компонентах |
| один заголовок или обработка ошибок для всех запросов | перехватчик | копия в каждом сервисе |
| данные для страницы с состоянием «загрузка/ошибка» | сигналы и `httpResource` (см. [расширенную теорию](advanced.ru.md)) | ручные флаги в каждом компоненте |
| поток обновлений в реальном времени | WebSocket, Server-Sent Events | периодический опрос |
| запрос в обычном `async`-коде | `fetch` | `HttpClient` без необходимости в перехватчиках |

Сравнение с аналогами: `fetch` в [JavaScript](../../../javascript/overview.ru.md) возвращает `Promise` и не отменяется подпиской; `HttpClient` возвращает Observable, поддерживает отмену, перехватчики и тестовый бэкенд. В [React](../../../react/modules/06-effects/basics.ru.md) запросы чаще делают в эффектах или библиотеках запросов, в Angular — в сервисах.

## Попробуйте сами

1. Что произойдёт, если вызвать `api.create(120)` и не подписаться на результат?
2. Почему в пункте 3 `status` равен 0?
3. Как отменить запрос, пока ответ не пришёл?

<details>
<summary>Ответы</summary>

1. Запрос не уйдёт: Observable холодный, и без подписки отправки нет (пункт 4: `expectNone` до `subscribe`).
2. Ответа от сервера не было вообще (сеть недоступна, соединение оборвано), поэтому HTTP-статуса нет, и `HttpErrorResponse` содержит `status` 0.
3. Отписаться от подписки: запрос отменится (в примере «Каждая подписка — запрос» `cancelled` равен `true`).

</details>

## Итоги

- `HttpClient` возвращает Observable: запрос уходит при подписке, каждая подписка — отдельный запрос.
- Параметры собирают `HttpParams`, заголовки — `HttpHeaders`; оба объекта неизменяемы.
- Ошибка приходит как `HttpErrorResponse`; статус 0 — нет ответа от сервера.
- Тип в `get<T>()` обещание компилятору, а не проверка данных.
- Перехватчик добавляет поведение ко всем запросам; в тестах сервер заменяет `HttpTestingController`.

**Дальше:** данные приходят не только от сервера: пользователь вводит их в формы. Как строить формы, проверять ввод и показывать ошибки — в [модуле 09](../09-forms/basics.ru.md).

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
